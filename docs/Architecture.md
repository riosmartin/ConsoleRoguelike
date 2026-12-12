# ConsoleRoguelike – Architecture Reference

This document describes how the game is structured and how each system works. It is meant as the reference for writing the test suite: for every module it explains responsibilities, key types, how it connects to the others, and how testable it is today.

> All paths are relative to `src/`. Target framework is **.NET 6** for every project. The solution (`src/ConsoleRoguelike.sln`) currently contains no test project.

---

## 1. Solution overview

| Project | Kind | Role | References |
|---|---|---|---|
| **ConsoleRoguelike.Shared** | Class library | Tiny generic helpers (RNG, point math, enumerable helpers). No game knowledge. | SadConsole (for `Point`) |
| **ConsoleRoguelike.GameRules** | Class library | The **rules engine**: world, map, turn loop, characters, actions, combat, items, events. Mostly abstractions + generic implementations. No presentation. | Shared, SadConsole (`Point`), AStarLite |
| **ConsoleRoguelike.Demo** | Class library | The **content layer**: concrete characters, AI, items, abilities, enchantments, conversations, map loading, world generation. | GameRules, Shared |
| **ConsoleRoguelike.Application** | Executable | The **front-end**: SadConsole/MonoGame screens, input, presentation of events, identity (glyph/colour/text) data. | GameRules, Demo, Shared, SadConsole, MonoGame |

```mermaid
graph TD
    App[Application<br/>SadConsole front-end] --> Demo[Demo<br/>content]
    App --> Rules[GameRules<br/>engine]
    App --> Shared
    Demo --> Rules
    Demo --> Shared
    Rules --> Shared
```

Design principles visible across the codebase:

- **Rules and presentation are fully separated.** GameRules/Demo never render anything and contain no names, glyphs or colours. All of that lives in Application as *identities* (see §5.2).
- **Every state change produces an `Event`** that is collected in an `EventBag`. The Application replays these events to update the screen and log ("event presentation").
- **Actions are command objects** (`CharacterAction`) with a `Validate → GetActionCosts → Perform` lifecycle.
- **Every source file is named after the type it declares** (`DropItemsAction.cs` declares `DropItemsAction`), one type per file. The only exception is an enum with its extension methods, which share the enum's file (`Tile.cs` holds `Tile` and `TileExtensions`; same for `Material` and `Fabric`). Test fixture files follow the grouping rule in [Testing.md §3](Testing.md#3-conventions) instead.
- **Interfaces are named without the `I` prefix** (`Character`, `Item`, `Trader`, `Attackable`…). Abstract base classes are prefixed `Base` (`BaseCharacter`, `BaseItem`…).
- **Heavy use of reflection** to discover content types (`Activator.CreateInstance`, assembly scanning, type lookup by simple name).

---

## 2. Runtime flow

### 2.1 Startup

1. `Application/Program.cs` first starts the **log session**: `LogSystem.StartSession(LogSystem.FindLogsDirectory(AppContext.BaseDirectory))` (§3.1). Every log of the run is written to `<project root>/logs/<session ID>.log`.
2. It then configures SadConsole (screen size from `RootScreen.ScreenSize` = 160×45, font `Fonts\DefaultFont.font`).
3. `CreateStartingScreen`:
   - `new Demo.Worlds.WorldGenerator().Generate()` builds the `World` (§4.1).
   - Touches `GameIdentities.Instance` so every identity JSON is loaded eagerly.
   - Returns `new RootScreen(world, logSystem.Logger)`.
4. `RootScreen` creates the `GameEngine` (passing it the session logger), the `EventPresentationEngine`, `MainScreen` and all secondary screens, and wires their C# events.

### 2.2 Game loop (turn processing)

```mermaid
sequenceDiagram
    participant MS as MainScreen.Update
    participant GE as GameEngine
    participant C as Current Character
    participant EB as EventBag
    participant EPE as EventPresentationEngine
    MS->>EPE: IsPresenting?
    alt not presenting
        MS->>GE: Next(eventBag)
        loop up to 50 iterations
            GE->>C: StartTurn (if WaitingForTurn) – refills SP
            loop while PlayingTurn
                GE->>C: GetAction(world)
                Note over C: Hero returns queued action or null → Next() returns
                GE->>GE: HasEnoughResources? Validate?
                GE->>C: PerformAction → pays costs, action.Perform
                C->>EB: AddEvent(...)
            end
            GE->>C: EndTurn (food consumption of the player)
            GE->>GE: World.AdvanceTurn()
        end
        MS->>EPE: AddEvents(eventBag.Events)
    else presenting
        MS->>EPE: Update(delta)
    end
```

Key points:

- `GameEngine.Next` (`GameRules/Engine/GameEngine.cs`) loops at most 50 times. It **returns as soon as a character's `GetAction` returns `null`**. This is how the engine waits for player input: `PlayerCharacter.GetAction` returns the action stored by `SetNextAction` and clears it.
- **Game over**: when the hero dies, `World.RemoveCharacter` sets `World.IsHeroDead`. From then on `Next` plays nothing else, whoever's turn it is. An NPC that dies because of its own action simply gives way to the next character.
- **Changing map**: `Next` returns right after an action that changes `World.CurrentMap`, so the new map is presented before anyone else acts on it. The hero's turn continues on the next call.
- A character whose SP is ≤ 0 automatically `Pass`es (`TurnState.EndingTurn`).
- Invalid actions (insufficient resources or failed `Validate`) are not executed. They raise `GameEngine.OnInvalidActionResult`, which `RootScreen` forwards to the in-game log. What happens next depends on who acted:
  - **The player** keeps its turn. Its queued action has been consumed, so the engine waits for new input.
  - **An NPC** (any character that is not a `PlayerCharacter`) has its turn skipped (`Pass`), and a warning with the character, the action (type and properties) and the validation result is written to the session log file. Without this, an NPC that kept choosing the same invalid action would be asked forever and freeze the game.
- Player input never calls the engine directly. Screens/commands call `World.Hero.SetNextAction(action)` and the next `MainScreen.Update` processes it.

### 2.3 Turn state machine

`TurnState` (`GameRules/Characters/TurnState.cs`): `WaitingForTurn → (StartTurn) → PlayingTurn → (Pass / SP exhausted) → EndingTurn → (EndTurn) → WaitingForTurn`.

- `BaseCharacter.StartTurn` adds `Sp.MaxValue` to SP (capped at max).
- `PlayerCharacter.EndTurn` processes food: if Food is 0 the player loses 1 HP (it isn't an attack) and dies at 0, otherwise every 10th round (`World.CurrentRound % 10 == 0`) food drops by 1. NPCs don't consume food.
- `World.AdvanceTurn` moves the `TurnQueue` and increments `CurrentRound` when the queue wraps around. If the current character was removed during its turn (e.g. it died), the turn goes to the character that followed it.

---

## 3. ConsoleRoguelike.Shared

Generic helpers with no game knowledge: four static helpers (randomness, points, enumerables), plus the logging system (§3.1). The helpers are pure except for their hidden `Random` instances.

| Type | Members | Notes |
|---|---|---|
| `Rng` (static) | `Int(min,max)` (inclusive), `Int(min,max,rollCount)` (sum of `rollCount` inclusive rolls, total always within `[min,max]`), `Bool()`, `Float(min,max)`, `WeightedRandom<T>(Dictionary<T,int>)` | Static, unseedable `Random`. `WeightedRandom` rolls once and picks each element with probability `weight / totalWeight`; it throws `ArgumentException` for negative weights or a total ≤ 0. |
| `IEnumerableExtensions.Random<T>()` | Picks a random element via `OrderBy(random).First()` | Throws `InvalidOperationException` on empty sequences. |
| `ListExtensions.Random<T>(List<T>)` | Static (not an extension method) | Throws `ArgumentException` on null/empty. Unused, so excluded from testing (§10). |
| `PointExtensions` | `IsAdjacent(a,b)`, `Distance(a,b)` (Euclidean), `OrthogonalDirections` (4), `NeighborDirections` (8, clockwise from up) | Use the direction arrays instead of defining them in each class. SadConsole and SadRogue.Primitives also have a `PointExtensions` class, so GameRules and Demo declare an alias to this one in their `.csproj`. `IsAdjacent` is true only for the 4 orthogonal neighbours (`|dx| + |dy| == 1`). |

**Testability:** trivial to unit-test. Randomness can only be tested statistically or via range assertions, because nothing can be seeded.

### 3.1 Logging (`Shared/Logging/`)

| Type | Responsibility |
|---|---|
| `Logger` (interface) | `Log(LogLevel, message)`. `LoggerExtensions` adds `Info`, `Warning` and `Error`. |
| `LogLevel` | `Info`, `Warning`, `Error`. |
| `FileLogger` | Appends each message as a line `yyyy-MM-dd HH:mm:ss.fff [Level] message` to its file. It creates the folder if needed, never overwrites existing content, and is thread-safe. The clock can be injected for tests. |
| `NullLogger` | Discards everything. It is the default logger of `GameEngine` when none is given (tests, tools). |
| `LogSystem` | One logging session. `StartSession(logsDirectory)` creates the session ID, a `FileLogger` writing to `<logsDirectory>/<session ID>.log`, and logs `Session <ID> started`. `CreateSessionId(startTime)` returns `yyyyMMdd-HHmmss-xxxxxxxx` (start time plus 8 random hex characters), so log files are unique and sort chronologically. `FindLogsDirectory(startDirectory)` walks up from the given folder to the first one containing both `src` and `docs` (the project root) and returns its `logs` folder. Outside the repository it falls back to `<startDirectory>/logs`. |

Flow: the Application starts the session once at game start (§2.1) and passes `LogSystem.Logger` to `RootScreen`, which passes it to `GameEngine`. GameRules depends only on the `Logger` interface, never on files. The `logs/` folder is ignored by git.

---

## 4. ConsoleRoguelike.GameRules

### 4.1 World & engine

| Type | File | Responsibility |
|---|---|---|
| `GameEngine` | `Engine/GameEngine.cs` | Turn loop (§2.2). Event `OnInvalidActionResult(action, result)`. |
| `World` | `Worlds/World.cs` | Holds `Hero`, `CurrentMap`, `Properties`, `CurrentRound` and a private `TurnQueue`. `Initialize()` fills the queue with every `Character` inhabitant of the map. `UpdateVisibility()` computes what the hero sees and stores it in the current map; it runs in `Initialize()` and after every action performed by the `GameEngine`, so walking or equipping a vision item takes effect at once. It does nothing once the hero is dead. `CanSee(character, position)` tells whether any character sees a tile, with its own vision range; the tile-targeted actions use it (§4.4). `GetVisibleCharacters(character)` returns the other characters it sees, computing its field of view only once. `RemoveCharacter` removes from both queue and map. `ChangeMap(map, position)` takes the hero to another map, to the position or the nearest free one, and rebuilds the queue with the hero first, because it happens during the hero's turn. The previous map is kept as it is (items, characters, explored tiles), and its characters don't play until the hero comes back. It also ends the hostility between its characters (§4.3). `SetFactionHostility` / `IsFactionHostileTo` keep which factions are hostile to which, in every map and for the rest of the game. |
| `WorldProperties` | `Worlds/WorldProperties.cs` | Registries used by content generation: `CharacterAbilities`, `ItemEnchantments`, `ItemTypes` (list of concrete `Item` types), `HumanoidBlueprints` (by humanoid type). All ctor args are null-checked. |
| `TurnQueue` | `TurnQueue.cs` | Round-robin list with `Current`, `Advance()` (wraps; returns `true` when a new round starts), `AddCharacter`, `RemoveCharacter` (decrements `CurrentIndex` when removing someone before the current one; when removing the current one, the next `Advance` hands the turn to its follower instead of skipping it). |

### 4.2 Maps

| Type | Responsibility |
|---|---|
| `Tile` (enum) + `TileExtensions` (`IsWalkable()`, `BlocksVision()`) | Tile kinds. Each value is the tile's cell in the Ogmo tileset (`MapTiles.png`, 16 cells per row), so every group starts at an explicit value (`StoneWall = 16`, `WoodenDoor = 32`, `Tree = 48`, `Passage = 64`). A new tile also needs its cell in the tileset, both in the PNG and in the copy embedded in `ConsoleRoguelike.ogmo`. Non-walkable: `StoneWall`, `CavernWall`, `Tree`, `Boulder`, `GrassFloor`. Vision-blocking: `StoneWall`, `WoodenWall`, `CavernWall`, `Door`, `WoodenDoor`, `Tree`, `Boulder` (doors can be walked through but not seen through). |
| `TileMap` | `Tiles[x,y]`, `Inhabitants: Dictionary<Guid, MapObject<TileInhabitant>>`, `ItemContainers: Dictionary<Point, ItemContainer>`. Add/move/remove/query inhabitants; add/remove items (emits `ItemContainerAddedToMapEvent` / `ItemContainerRemovedFromMapEvent` when a container is created/emptied); bounds checks; random tile helpers; `FindPath`. |
| `TileMapPathfinder` | Wraps the **AStarLite** library. Builds a `WorldGrid` where walkable & unoccupied = 1, forces the destination to 1, no diagonals. `TileMap.FindPath` limits the search to a sub-area (`extraAreaSize` margin) and translates coordinates back. |
| `TileMapFieldOfView` | Symmetric shadowcasting, used through `TileMap.GetFieldOfView(origin, range)`. Returns the tiles in view, walls included, within `range + 0.5` tiles. Vision is blocked by `Tile.BlocksVision()` and by inhabitants with `BlocksVision`. Between two see-through tiles it is symmetric: if A sees B, B sees A. |
| `MapTransition` | Where a transition tile leads: a destination map and a walkable position in it. `TileMap.Transitions` holds them by position (`AddTransition`, `GetTransitionAt`), so a map can have any number, each to a different map, or to another tile of the same map (a teleport). The tile kind (`Passage`, `CavernEntrance`...) is only its look. `AddTransition` throws if the tile isn't walkable or already has a transition. |
| `MapBorder` (enum) + `MapBorderExtensions` (`GetDirection()`, `GetOpposite()`) | The four borders of a map. `TileMap.ConnectBorder(border, map)` connects a border with the opposite one of another map, in both ways; the shared side must have the same size. Then the player can walk out of the map there and arrives at the same place of the other side. `GetBorderTransition(position, border)` returns where, or null if the map can't be left there: no connected map, a corner, or a blocked tile at the other side. |
| `TileVisibility` (enum) | What the player knows of a tile: `Hidden`, `Explored` (seen before, not in sight now), `Visible`. Each `TileMap` keeps its own grid (`SetVisibleTiles`, `GetVisibility`; out of bounds is `Hidden`). `IsInhabitantKnown` / `GetKnownInhabitantAt` are the single rule for what the player may be shown: any inhabitant in a visible tile, and only non-characters (signposts, trade stands) in explored ones. |
| `TileInhabitant` (interface) | Anything occupying a tile: `Attackable + Entity` + `BlocksVision`, `AllowsItemBeneath`. Implemented by characters, `TradeStand`, Demo's `Signpost`. |
| `MapObject<T>` / `BaseMapObject<T>` | Position + object wrapper used inside `TileMap.Inhabitants`. |

Rules enforced by `TileMap`: adding an inhabitant to an occupied tile or adding the same inhabitant twice throws; adding items under an inhabitant with `AllowsItemBeneath == false` throws; `MoveInhabitant` silently ignores out-of-bounds positions.

### 4.3 Characters

```mermaid
classDiagram
    class Character {<<interface>>}
    class Humanoid {<<interface>>}
    Character <|-- Humanoid
    Trader <|-- Humanoid
    Equipper <|-- Humanoid
    Stealable <|-- Humanoid
    Character <|.. BaseCharacter
    BaseCharacter <|-- BaseHumanoid
    BaseCharacter <|-- Creature
    BaseHumanoid <|-- PlayerCharacter
    Humanoid <|.. BaseHumanoid
```

- **`Character`** (`Characters/Character.cs`): `Entity + Healable + TileInhabitant`. Exposes resources, attributes, skills, stats, buffs, attacks, the turn methods, `GetAction` and `Die`.
- **`BaseCharacter`**: the implementation of all numeric state:
  - **Resources** (`CharacterResource`: Hp, Sp, Food, Red/Blue/Green/BlackMana) as `ResourceI`. SP allows negatives; mana pools start at 0/0, food at 100/100.
  - **Attributes** (`CharacterAttribute`: Strength, Dexterity, Agility, Vitality, Intelligence), ints starting at 0. `AlterAttribute` calls the matching **`AttributeLevelingHandler`** (`Characters/Attributes/LevelingHandlers/`), which converts the delta into stat/resource changes (e.g. Agility → max SP, Dodge, TrapAvoiding; Vitality → max HP, ¼ to Poison/Disease/Bleeding resistance).
  - **Skills** (`CharacterSkill`, 22 values): a *base* part (`ResourceF` 0–100, fractional to allow gradual training) plus an integer *bonus* part (from equipment). `GetSkill` = base + bonus rounded toward zero. When the integer level of a skill changes, the matching **`SkillLevelingHandler`** (`Characters/Skills/LevelingHandlers/`, one per skill) applies stat changes. Magic skills raise their spellpower stat and mana pool; many weapon/armor handlers are intentionally empty.
  - **Stats** (`CharacterStat`, 35 floats): derived values altered by handlers and mutators. They start at 0, except `VisionRange`, which starts at 6 tiles (`BaseVisionRange`). `Character.VisionRange` is that stat rounded down, with a minimum of 1. Items change it with a `StatMutator`, and each Perception level adds 1% of the base range.
  - **Combat**: `ReceiveAttack` reduces damage by resistance (`damage / (1 + resistance/100)`, True damage ignores it), reduces HP, and calls `Die` at 0 HP. Ignored if HP already 0. **Hit/crit/dodge chances are not rolled yet**: every attack hits.
  - **Factions** (`Characters/Factions/CharacterFaction`: Player, Wilderness, Criminal, Citizen, Hunter, Prey): a character can belong to several (`AddFaction`, `RemoveFaction`, `HasFaction`). The concrete characters add theirs in their constructor.
  - **Hostility**: who a character considers an enemy because of what it did, whatever their factions (`IsHostileTo`). It starts in `ReceiveAttack`, so every kind of attack causes it, even without damage:
    - *Between characters*: the victim, if it survives, becomes hostile to its attacker (`CharacterBecameHostileEvent`). It ends when the player leaves the map (`OnPlayerLeftMap`). The victim also remembers its `LastAttacker` until it is forgotten, which the AI uses to switch targets (§5.3).
    - *Between factions*: if a `Player` attacks a `Citizen`, the `Citizen` faction becomes hostile to the `Player` faction (`FactionBecameHostileEvent`). `World` keeps it and it never ends. `Guard` overrides `IsHostileTo` to follow it, so every guard of every map turns against the player.
    - Self-inflicted attacks (Spark on its own tile) change no hostility for anyone.
  - `Die` → `OnBeforeDying` (abstract) → `world.RemoveCharacter` → `CharacterDiedEvent`.
  - `HasEnoughResources` / `PerformAction` **ignore SP** when checking costs (SP may go negative; the character then passes).
- **`BaseHumanoid`**: inventory (`ItemContainer`), gold, equipment slots (`BodyPart`: Head, Chest, MainHand, OffHand, Legs, Feet, Hands, Left/RightFinger, Neck).
  - Resistances = stat + sum of equipped `Armor.GetResistance`.
  - Equip/unequip calls the item's `OnEquipped`/`OnUnequipped` (which applies/reverts its `CharacterMutator`s). Equipping into an occupied slot unequips first. Equipped items **stay in the inventory**.
  - Melee attacks come from `MeleeWeapon`s in Main/OffHand, or a 1-damage unarmed attack (SP cost 25). Ranged attacks come from `RangedWeapon`s.
  - `AddItem(GoldPouch)` converts the pouch into gold.
  - On death all inventory items are dropped on the tile (`CharacterDroppedItemsEvent`, only if there were any).
  - `Bartering` = Persuasion skill; `StealthDetection` = StealthDetection stat.
- **`PlayerCharacter`**: the only character that needs to eat (§2.3). `SetNextAction` / `GetAction` single-slot queue (§2.2). Its `Die` adds a `PlayerCharacterDiedEvent` after the usual `CharacterDiedEvent`.
- **`Creature`**: non-humanoid, no conversation, 0 resistances.
- **Mutators** (`Characters/Mutators/`): `CharacterMutator.Mutate/Unmutate` reversible modifiers: `AttributeMutator`, `BonusSkillMutator`, `StatMutator`, `CurrentResourceValueMutator`, `MaxResourceValueMutator`. Constructors reject a value of 0.
- **Blueprints** (`Characters/Blueprints/`): `HumanoidBlueprint` creates a humanoid via `Activator.CreateInstance(type, id, name)`, runs its starting-item `BlueprintExecutor`s, and auto-equips equipment into the first free compatible slot. `CreatureBlueprint` uses `(id)`.
- **Abilities** (`Characters/Abilities/`): marker `Ability`; `CharacterAbility` (ParentSkill, MinimumSkillRequired); `ActiveAbility` (Cooldown, AbilityCosts) specialised into `SelfTargetAbility`, `TileTargetAbility` (Range), `ItemTargetAbility`. Each has `ValidateCasting` + `Cast`. `AbilityScaling` gives the standard scaling `1 + INT/20 + skill/50`. `CharacterAbilities` (`Characters/Skills/`) is the registry by type.
- **Conversations** (`Characters/Conversations/`): `Conversation(HomePage)`, `ConversationPage(Choices)`, `ConversationChoice.Execute(Dialog, World, EventBag)`, `Dialog` (interlocutor + current page; `SetPage` emits `ConversationPageChangedEvent`).
- **Buffs**: `BaseCharacter` stores at most one `Buff` per type (`AddBuff` throws on duplicates, plus `RemoveBuff`, `ReplaceBuff`, `HasBuff`). `Buff` itself is still an empty class, and buffs have no effect yet.
- **Reactors** (`CharacterTurnStartedReactor`, `CharacterTurnEndedReactor`) are placeholders and not yet wired in.

### 4.4 Actions

All in `Characters/Actions/`. Each implements `CharacterAction`:

```csharp
Dictionary<CharacterResource,int> GetActionCosts(Character performer);
ActionResult Validate(Character performer, World world);
void Perform(Character performer, World world, EventBag eventBag);
```

Validation returns an `ActionResult` record (`Characters/Actions/Results/`). `SuccessfulActionResult` means OK. The others describe the failure: `InvalidPerformerResult`, `InvalidTargetResult`, `OutOfRangeResult`, `OutOfLineOfSightResult`, `InvalidMovementResult`, `ItemNotFoundResult`, `ItemContainerNotFoundResult`, `InsufficientGoldResult`, `NoItemEquippedResult`, `UnableToEquipItemResult`, `NotEnoughResourcesResult`, `ResourceAlreadyFullResult`, `NotEnoughConditionResult`, `InvalidItemResult`, `HealthAlreadyFullResult`, `InvalidActionResult(message)`.

| Action | SP cost | Validation | Effect / events |
|---|---|---|---|
| `WalkAction(direction)` | `GetWalkCost()` (50 by default) | \|dx\|,\|dy\| ≤ 1; in bounds (or the player leaving through a connected border); walkable; unoccupied | Moves inhabitant; `CharacterWalkedEvent`. If the player steps on a transition, `World.ChangeMap` and `CharacterChangedMapEvent`; if it leads to the same map, the player is only moved there (`CharacterTeleportedEvent`), so neither the turn order nor the map screen is reloaded. Walking out of the map through a connected border only emits `CharacterChangedMapEvent`. NPCs walk over transitions as normal floor |
| `PassAction` | – | always OK | `performer.Pass` |
| `MeleeAttackAction(target)` | `GetMeleeAttacksCost()` | `IsAdjacent`; target is `Attackable` | One `ReceiveAttack` per weapon; inserts `MeleeAttackEvent` *before* the damage events; applies `OnHitEffect`s on hit |
| `ThrowItemAction(item, tile)` *(not implemented yet, excluded from testing, §10)* | `item.GetThrowSpCost()` | Humanoid; within `GetThrowDistance` | Precision roll (`new Random()`), may land on random adjacent tile; attacks inhabitant; item placed on map; `ItemThrowEvent` |
| `DropItemsAction(items)` | 20 | Humanoid owns all items | Items moved to the map; `CharacterDroppedItemsEvent` |
| `LootItemsFromTileAction(items, pos)` | 25 | Humanoid; ≥1 item; container exists and contains items | Items moved to the humanoid; `CharacterLootedItemsFromTileEvent` |
| `EquipItemAction(item, slot)` | 50 | Humanoid; `CanEquip` (always true for now) | `EquipItem` → `CharacterEquippedItemEvent` |
| `UnequipItemAction(slot)` | 25 | Humanoid; slot not empty | `CharacterUnequippedItemEvent` |
| `BuyItemsAction(items, seller)` | 20 | Trader; seller has items; enough gold | Price = `value × (2 − bartering/200)`; `CharacterBoughtItemsEvent` |
| `SellItemsAction(items, buyer)` | 25 | Trader; seller has items; buyer has gold | Price = `value × (0.5 + bartering/400)`; `CharacterSoldItemsEvent` |
| `StealItemsAction(items, target)` | 20 | Humanoid; target is TileInhabitant; distance ≤ 1; target has items | Chance per item = `clamp(50 + (Stealing − (detection + (weight−0.1)·10))·2.5, 0, 100)/100`, multiplied across items; roll with `new Random()`; `CharacterStoleItemsEvent` / `CharacterFailedToStealItemsEvent` |
| `UseItemOnSelf/OnTile/OnItemAction` | `item.UseCost` | Humanoid + item's `ValidateUse`. On tile: the performer must also see the tile (`World.CanSee`), checked before the item | `item.Use` then `item.AfterUsed` |
| `CastSelf/Tile/ItemTargetAbilityAction` | `ability.AbilityCosts` | ability's `ValidateCasting`. Tile: the performer must also see the tile (`World.CanSee`), checked before the ability | `ability.Cast` |
| `ExecuteConversationChoiceAction(dialog, choice)` | 0 | performer is `PlayerCharacter` | `choice.Execute`; `ConversationChoiceExecutedEvent` |

`BuyItemsAction.CalculateBuyPrice`, `SellItemsAction.CalculateSellPrice`, `StealItemsAction.GetItemStealChance/GetStealChance` are `public static` and are reused by the UI. They are ideal pure-function test targets.

### 4.5 Combat

`Combat/`: `Attack` (attacker, `AttackType`, `DamageType`, damage, hit/crit chance, on-hit effects), `AttackResult` (`Hit`/`Dodged`/`Blocked`/`Negated`/`Ignored` + damage dealt), `Attackable`, `Healable`, `Healing`/`HealingResult`, `Armor`, `MeleeWeapon`, `RangedWeapon`, `Resistance`, `OnHitEffect.Apply(owner, target, world, eventBag)`.

### 4.6 Items

| Type | Responsibility |
|---|---|
| `Item` (interface) / `BaseItem` | Id, `BaseValue`, `Value` = `base × (1 + condition/200 + quality/200)`, `Condition`/`Quality` (`ResourceI` 0–100 subclasses `ItemCondition`/`ItemQuality`), Weight, `ItemCategory`, `ItemRarity`, single `ItemEnchantment`, `ItemMutator`s, throw formulas. |
| `GoldPouch` | Special item converted into gold when added to a humanoid. Most members throw `NotImplementedException`. |
| `ItemContainer` | List wrapper used for inventories, tile piles and trade-stand wares (no stacking). |
| `ItemCarrier` | Gold + item ownership contract (base of `Trader`, `Stealable`). |
| `UsableOnSelfItem` / `UsableOnTileItem` / `UsableOnItemItem` | Usable item contracts: `UseCost`, cooldowns, `ValidateUse`, `Use`, `AfterUsed`. |
| `BaseEquipment` (`Characters/Equipments/`) | `BaseItem` + `Equipment`: allowed `BodyParts` + list of `CharacterMutator`s applied on equip and reverted on unequip. |
| Enchantments (`Items/Enchantments/`) | `ItemEnchantment` (ValueModifier, Rarity, `CanBeAppliedTo`, `Apply`), registry `ItemEnchantments.Get(predicate)`. `BaseItem.SetEnchantment` throws `ItemAlreadyEnchantedException` / `InvalidEnchantmentException`, and sets rarity from the enchantment. |
| Blueprints (`Items/Blueprints/`) | `ItemBlueprint.Build(world)`. `GenericItemBlueprint(type, cond range, quality range, enchantment rarity table)`: resolves abstract types to a random concrete type from `WorldProperties.ItemTypes`, creates via `Activator.CreateInstance(type, Guid, ItemCondition, ItemQuality)`, then rolls an enchantment rarity. If the roll is not `Common`, it applies `ItemEnchantments.GetRandomApplicableEnchantment(item, rarity)`, which falls back to lower rarities when nothing of the rolled rarity fits the item and throws `NoApplicableEnchantmentException` if nothing fits at all. `GoldPouchBlueprint(min,max)`. `BlueprintExecutor(blueprint, chance%, min, max)` rolls whether and how many items to build. |
| `ItemMutator` / `ValueMutator` | Reversible item modifications (base value). |

### 4.7 Trading & stealing contracts

- `Trader : ItemCarrier, Stealable` + `Bartering`.
- `Stealable : TileInhabitant, ItemCarrier` + `StealthDetection`.
- `TradeStand` (`Trades/TradeStand.cs`): abstract map object that holds wares and delegates gold, bartering and detection to its `Trader` owner (`Owner`). It has its own HP. When destroyed it removes itself and drops its wares. It is immune to Phantasmal damage (`int.MaxValue` resistance).

### 4.8 Events

`Events/`: `Event` is an empty base `record`. `EventBag` is an ordered list (`AddEvent`, `InsertEvent(evt, index)`, `HasEvents`). About 30 concrete event records, one per kind of change (walked, died, resource/attribute/skill/stat changed, gold changed, equipped/unequipped, bought/sold/stole/failed to steal/looted/dropped, item container added/removed, item thrown, melee attack, character/faction became hostile, conversation page changed/choice executed). Constructors null-check reference arguments.

**Events are the main observable output of GameRules.** Most tests should assert on the `EventBag` contents in addition to state.

---

## 5. ConsoleRoguelike.Demo

Demo provides concrete subclasses of the GameRules abstractions. Most Demo types are discovered **by reflection**, so new content does not need registering.

### 5.1 What Demo implements

| Folder | Types | Extends (GameRules) |
|---|---|---|
| `Characters/` | `Hero` (player; factions `Player` and `Citizen`), `BaseNpc` (abstract humanoid with an AI, §5.3) → `Bandit` (`Criminal`), `Guard`, `Citizen` and `Blacksmith` (`Citizen`), `BaseAnimal` (abstract nameless creature with an AI, a melee attack and raw meat to drop) → `Wolf` (`Wilderness`, `Hunter`), `GiantRat` (`Wilderness`), `Bunny` (`Wilderness`, `Prey`; walks for half the cost and can't attack) | `PlayerCharacter`, `BaseHumanoid`, `Creature` |
| `Characters/Actions/` | `ReadSignpostAction` (0 SP → `CharacterReadSignpostEvent`) | `CharacterAction` |
| `Characters/Blueprints/` | `BanditBlueprint`, `BlacksmithBlueprint`, `CitizenBlueprint`, `GuardBlueprint` (static weighted item tables) | `HumanoidBlueprint` |
| `Characters/Conversations/` | Blacksmith conversation (Home page: Trade / Story / Bye; Story page: Go home) and guard conversation (Home page: Leave), shared by every guard. Choices: `ByeConversationChoice` and its variant `LeaveConversationChoice` (both close the dialog), `TradeConversationChoice` (empty `Execute`, handled by UI), `ChangePageConversationChoice`, `GoToHomeConversationChoice` | `Conversation`, `ConversationPage`, `ConversationChoice` |
| `Combat/OnHitEffects/` | `DealDamageOnHitEffect(damageType, damage)` + event | `OnHitEffect` |
| `Inhabitants/Signposts/` | `Signpost` (non-attackable, `SignpostMessage` enum) | `TileInhabitant` |
| `Items/` | Category bases: `BaseFood`, `BaseBerry`, `BasePotion`, `BaseManaPotion`, `BaseMagicWand`, `BaseUsableOnSelfItem`, `BaseUsableOnTileItem`. Weapons: `BaseMeleeWeapon` → `BaseSword/Axe/BluntWeapon/Dagger/Staff`, `BaseRangedWeapon` → `BaseBow/Crossbow`. Armor: `BaseHeavyArmor` (Material), `BaseLightArmor` (Fabric), `BaseJewelry`. ~70 concrete instances under `Items/Instances/`. `ItemGenerator` for hard-coded starting gear. | `BaseItem`, `BaseEquipment`, usable/weapon/armor interfaces |
| `Items/Materials`, `Items/Fabrics` | `Material` {Wood, Iron, Steel}, `Fabric` {Cloth, Leather, Hardleather}, multipliers 0.5/1/1.5, `MadeOfMaterial`/`MadeOfFabric` | Demo-only |
| `Items/Blueprints/` | `MaterialItemBlueprint`, `FabricItemBlueprint`: like `GenericItemBlueprint` plus a weighted material/fabric roll; ctor `(Guid, cond, qual, material)`. They use the same enchantment fallback. `BanditBlueprint` and `CitizenBlueprint` each define their own material/fabric weight tables | `ItemBlueprint` |
| `Items/Enchantments/` | `BaseItemEnchantment` → Arcanist (on-hit magic damage), Gilded (value only), Warding (+magic/phantasmal res, armor only), Archmage (+spellpower, armor only), Scouting (+1 vision range, any equipment) | `ItemEnchantment` |
| `Skills/Abilities/` | `SparkAbility` (Red, tile target, range 3, magical attack), `RottingFeastAbility` (Black, item target: food → heal + `RottenMatter`), `MysticAugmentAbility` (Blue, item target: +quality to potions/wands), `BerrycraftAbility` (Green, self: random berry) + one event each | `CharacterAbility` + target interface |
| `Trading/` | `WeaponRack` | `TradeStand` |
| `Worlds/` | `WorldGenerator`, `MapLoader` + Ogmo DTOs; `MapGenerator` and its procedural implementations, `OverworldGenerator`, `TransitionPlacer` and `MapExit` (§5.4), `MapPopulator` (§5.2); `OldMapGenerator` is unused | – |

**Typical item definition.** A concrete class passes fixed stats to its category base:

```csharp
public class LongSword : BaseSword {
    public LongSword(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, material, 1.6f /*weight*/, 94 /*value*/, _bodyParts, 70 /*sp*/, 41 /*dmg*/) {}
}
```

`BaseMeleeWeapon` holds the formulas: hit = MeleeHit + skill; crit = MeleeCrit + 0.25·skill; SP cost = base / ((MeleeAS + skill)/100); damage = adjusted base × material multiplier.

### 5.2 World generation (`Worlds/WorldGenerator.cs`)

1. Creates the hero (`Hero "Potamia"`, 100 HP / 100 SP) with hard-coded skills, gear (`ItemGenerator`) and 500 gold. It starts with the short sword equipped.
2. Builds `WorldProperties` by **scanning all loaded assemblies** for concrete `CharacterAbility`, `ItemEnchantment`, `Item` and `HumanoidBlueprint` types. Each is instantiated with a parameterless constructor (items are only collected as types).
3. `MapLoader.LoadMap("ConsoleRoguelike.Demo.Files.Ogmo.Levels.Lindernix.json", world)`:
   - Reads the **embedded resource** and deserialises it with Newtonsoft into `OgmoLevel`.
   - Layer `"Tiles"`: `data2D[row][col]` → `(Tile)index` (−1 → 0).
   - Layer `"TileInhabitants"`: entities `"Humanoid"` (built via `WorldProperties.HumanoidBlueprints`), `"TradeStand"` (owner looked up by id), `"Signpost"`. Type names are resolved by simple name within the assembly whose name contains `"Demo"`. Positions are pixel coordinates / (8,16).
4. Adds the castle, whose entrance is in the road at the north of the central fountain (121,29).
5. `OverworldGenerator.Surround(lindernix)` places Lindernix at the centre of a 3×3 grid of maps, all 128×64 and connected by their borders. The other 8 are random forests, each with the entrance to its own cavern. The outside of the grid is closed.
6. Places the hero at (5,32).
7. `MapPopulator` places the NPCs: 10 guards in Lindernix and 10 in the castle; 4–6 wolves, 4–6 bunnies and 1–2 bandits in each forest; 7–12 giant rats and 2–3 wolves in each cavern. Each one goes to a random tile of the largest connected area, at 10 tiles or more from where the player can arrive (transitions, connected borders, its starting position). Bunnies are also placed at 12 tiles or more from any wolf. Guards and bandits get a random first name.
8. `SetMap`, `Initialize`.

### 5.3 AI

`Characters/AI/`. An NPC owns a `CharacterAI`: a list of `AIBehavior`s, from the most to the least important. The first one that returns an action decides, and if none does, the NPC passes. `BaseNpc` connects it with the humanoids, and `BaseAnimal` with the animals. `CharacterAI.OnPlayerLeftMap` tells the behaviors when the player leaves the map.

| Type | What it does |
|---|---|
| `DetectionRule` | A kind of character to react to (a condition), and how close it has to be in a straight line. Without a distance, it is enough to see it. |
| `CharacterDetector` | Combines several rules. `Detect` returns the matching characters in sight, plus any the NPC is hostile to, starting from the nearest one. |
| `AttackBehavior` | Chooses the nearest detected target that it can reach, follows it and attacks it when adjacent. It **keeps its target** even if another one comes closer, and only switches to whoever attacks it. If it loses sight of the target, it goes to where it last saw it and gives up if it isn't in sight from there. If the way is blocked it waits, and chooses again after 3 actions. With `canMove: false` it only attacks whoever is adjacent. |
| `FleeBehavior` | Runs from the detected characters: of the tiles within 8 steps, it heads for the one that takes them the longest to reach. It stays if there is nowhere better. |
| `RoamBehavior` | Walks to a random tile 8–15 steps away, then to another one. It never stops at a door or a transition. |
| `WanderBehavior` | Stays still most of the time, and sometimes takes a random step. |
| `WalkingDistances` | The walking distance from one or several tiles to the ones around them. Used to flee and roam, where the destination isn't known beforehand. `AttackBehavior` uses `TileMap.FindPath` instead. |

| NPC | Behaviors | Reacts to |
|---|---|---|
| `Bandit` | attack, roam | Any `Citizen` in sight that isn't also a `Criminal`, the hero included |
| `Guard` | attack, roam | Any `Criminal` in sight, and the factions that the `Citizen` faction is hostile to |
| `Blacksmith` | attack without moving | Only who attacked it |
| `Citizen` | flee | Only who attacked it |
| `Wolf` | attack, roam | Any `Prey` in sight, and anyone that isn't from the `Wilderness` within 5 tiles |
| `GiantRat` | attack, wander | Anyone that isn't from the `Wilderness` within 2 tiles |
| `Bunny` | flee, wander | Anyone that isn't a `Prey` within 5 tiles |

`RoamBehavior` and `WanderBehavior` receive their `Random`, so the tests can fix the seed. The other behaviors are deterministic.

### 5.4 Procedural maps (`Worlds/MapGenerators/`)

`BaseMapGenerator` implements `MapGenerator` (`TileMap Generate()`). Generators receive the size and a `Random`, so the same seed always produces the same map, and throw if the size is too small. Every generated map is closed by its border (except the open borders of a forest), has all its walkable tiles connected, and has no inhabitants, items or transitions.

| Generator | How it works | Result |
|---|---|---|
| `CavernMapGenerator` | Scattered nodes connected by a minimum spanning tree plus some loops, carved by wandering tunnels. Then, where tunnels merged into blocks of 4×4 or more, a tile is filled if nothing gets disconnected or left 1 tile wide. | Passages almost always 2–3 tiles wide |
| `CastleMapGenerator` | Recursive splits with alternating direction, where every split line is a hallway. The areas left are rooms with 1 or 2 doors to a hallway, and pillars in the large ones. Retries layouts with few rooms. | About 26 rooms in 100×50 (at least 15 in practice) |
| `ForestMapGenerator` | The given borders are left open (walkable except their corners) to connect them with other maps. Two layers of `ValueNoise` set the chance of a tree in each tile, plus boulder clusters. Unreachable pockets are filled with trees. | Clearings and thickets, about 21% of the map blocked |

`TransitionPlacer.PlaceExit()` chooses where to put each exit of a generated map and returns a `MapExit` (the exit and the tile next to it where the player arrives). The player can't walk past a transition without taking it, so exits are only placed next to a wall where they don't cut the way between other tiles, never on a door nor on the borders of the map, and as far as possible (in walking distance) from the previous ones. `PlaceRandomExit(minimumBorderDistance)` chooses any valid place instead. `MapExit.ConnectWith` creates the transitions between two exits.

---

## 6. ConsoleRoguelike.Application

### 6.1 Composition & navigation

- **`Screens/RootScreen.cs`**: composition root and screen router. Owns `GameEngine`, `EventPresentationEngine`, `MainScreen` and every top-level screen (Inventory, Loot, Stealing, Buy, Sell, Skills, item-target screens). Subscribes to their C# events and translates them into `Hero.SetNextAction(...)` or screen switches (`SetActiveScreen`, `OpenInventory`, `OpenBuyScreen(trader)`…).
- **`Screens/Main/MainScreen.cs`**: contains `MapScreen`, `InhabitantInfoScreen` (name, resources and factions of a character, with the food only for the player, and whether it is hostile to the hero) and `LogScreen`. Runs the game loop (§2.2) and holds the current **`MainScreenState`** (State pattern):
  - `DefaultState`: key bindings on the hero's turn. WASD → `WalkCommand`, Space → `PassCommand`, G → `PickUpItemsCommand`, I → inventory, Q → skills, L → `LookAtState`, T → `StealingState`, F → `AttackState`, +/- zoom, Esc exits.
  - `LookAtState`, `StealingState`, `AttackState` (attack whoever is next to the hero, the only way to start a melee fight with a peaceful character), `TileTargetAbilityState`, `TileTargetItemState`: cursor-based tile selection.
  - `DialogState`: wraps a GameRules `Dialog` + `DialogScreen`; choices → `ExecuteConversationChoiceAction`; Bye/Trade choices are handled after execution.
- **`MapScreen`** keeps its **own mirror** of inhabitant positions and item containers. It is updated only by presenters, so the view lags the model until events are presented. Camera/zoom logic lives here. The camera follows the hero and stays inside the map borders, plus one cell at the borders connected with other maps, where an arrow (`MapBorderIdentityProvider`) marks each seen tile from which the player can walk out. On an axis where the map is smaller than the viewport, the map is centred and the cells around it stay empty.
- **Fog of war** (`MapScreen`): hidden tiles are empty. Explored tiles use the identity's `GetExploredGlyph()`: the same glyph and colour at 50% alpha over an opaque black cell (over a transparent one SadConsole applies the alpha several times and the glyph is almost black). Characters and item piles are drawn only in visible tiles, and signposts and trade stands also in explored ones. The visibility is read from the `TileMap`, not mirrored. `SetMap`, called by `CharacterChangedMapEventPresenter`, reloads the whole mirror from the new map. The targeting states only show known inhabitants when hovering, and deaths and melee attacks out of sight are not presented.

### 6.2 Commands (`Commands/`)

`Command.Execute(World, RootScreen)`:

- `WalkCommand(delta)` decides by what occupies the target tile. Signpost → `ReadSignpostAction`; TradeStand → open buy screen, or only a message in the log if its owner is hostile to the hero; character hostile to the hero → `MeleeAttackAction`; character with conversation → `DialogState`; character that shares a faction with the hero → nothing, only a message in the log; other `Attackable` → attack; empty → `WalkAction`.
- `PassCommand` → `PassAction`.
- `PickUpItemsCommand` → one item: `LootItemsFromTileAction`; several: open `LootScreen`.

Other screens queue actions directly (drop/equip/use/buy/sell/steal/loot/cast).

### 6.3 Identities (`Presentation/Identities/`)

An **identity** is the presentation data for a rules concept: name, description, glyph symbol (index in `Fonts/DefaultFont.png`), colours, text templates.

- **`GameIdentities.Instance`**: static singleton that loads 20 embedded JSON files from `Files/Identities/` into `*IdentityProvider`s.
  - **Enum-keyed** files: Tiles, MapBorders, Skills, Stats, CharacterResources, Attributes, Factions, ItemCategories, DamageTypes, Resistances, Materials, Fabrics, SignpostMessages. Several providers verify that every enum value has an entry.
  - **Type-keyed** files: Items, Abilities, OnHitEffects, ItemEnchantments, TileInhabitants, ConversationPages, ConversationChoices. JSON keys are *simple class names* resolved by reflection in the Demo assembly.
- Custom converters: `ColorJsonConverter` (`[r,g,b]` → `Color`) and `DescriptorJsonConverter` (`{Type, Template}` → descriptor instance by class name).
- Providers index dictionaries directly, so a missing identity throws `KeyNotFoundException` at runtime.

> When adding a tile, item, ability, etc. its identity JSON entry must be added too (see `CLAUDE.md`). An identity-completeness test is a high-value, cheap test (§8).

### 6.4 Descriptors (`Presentation/Descriptors/`)

Template renderers that turn JSON text into SadConsole colour markup. `Descriptor.GetDescription(character, element)` validates the element type (`InvalidDescriptorElementException`), calls `BuildDescription`, then replaces the common tokens `{hp}`, `{food}`, `{redMana}`… using `GameIdentities`. Concrete descriptors exist for abilities (Spark, MysticAugment, RottingFeast, Berrycraft), items (Food, Berry, ManaPotion, Wand, ItemName), on-hit effects and conversations, plus a generic passthrough.

### 6.5 Event presentation (`EventPresentation/`)

- **`EventPresentationEngine`**: queue of `Event`s. Presenters are discovered by **scanning all loaded assemblies** for `IEventPresenter` implementations. An event is matched to `EventPresenter<T>` by comparing `typeof(T).Name` with the event's **simple type name** (no inheritance fallback; events without a presenter are skipped). The presenter is created via `Activator.CreateInstance(type, evt)`, then `Start(rootScreen)` → `Update` until `Ended` → `Dispose`.
- **Presenters** (`Presenters/`, ~25): one per event. Attacks are reported before their consequences (death, hostility). Most write a log line built from identities or update the `MapScreen` mirror (walk, death, item containers, melee animation).
- **Coreographies / Audiovisuals**: a sequencing framework (`SerialCoreography`, `ParallelCoreography`, `WaitAudiovisual`, `CustomInstantAudiovisual`). Nothing uses it yet, so it is excluded from testing (§10).

### 6.6 Secondary screens

All derive from `MarginContainer` (bordered `ScreenSurface`).

- **`Screens/Lists/`**: generic two-level list framework `ListScreen<Parent, Child>` (expand/collapse, single and multi-selection, scrolling), columns (`ListColumn`), footers, details panel (`ListDetailsScreen` + `*DetailsWriter`s).
- **Inventories**: `InventoryScreen` (drop, equip/unequip, use), `InventoryListScreen` (items grouped into `ItemStack`s by type), columns, item detail writers, item-target screens.
- **Trading**: `BuyScreen`/`SellScreen` with price columns from `Buy/SellItemsAction.Calculate*Price`.
- **Stealing**: `StealingScreen`, `StealChanceColumn` (uses `StealItemsAction` chance functions).
- **Looting**: `LootScreen` over a tile's `ItemContainer`.
- **Skills**: `SkillsScreen` groups abilities by skill; casting raises events routed by `RootScreen`.
- **Conversations**: `DialogScreen`, `CharacterPortraitScreen`.
- **Game over**: `GameOverScreen`, opened by `PlayerCharacterDiedEventPresenter`. It tells the player that they have died. The button or Enter restarts, Esc exits. Restarting goes through `RootScreen.OnRestartSignal` to `Program`, which generates a new world and a new `RootScreen`, so nothing from the previous game is kept.
- **`Screens/Utils/`**: `ItemSelectionUtils` (flatten selection), `ItemPresentationUtils` (condition/quality colours, steal-chance string), `CharacterMutatorExtensions` (mutator text/colour), `ListDetailsWriterUtils` (control factories).

### 6.7 Utilities

- `Utils/`: `ColorExtensions` (`InvertColor`, `GetColorString`, `GetItemRarityColor`), `StringParsing` (`SetColor`, `Parse`), `StringAlignment` (Center/Left/Right), `StringSplit` (word wrap), `MathExtensions.Modulo`, a duplicate `IEnumerableExtensions`.
- `Shared/`: `Parent<T>` (list-framework interface) and `ColoredLabel` control. This folder is not related to the Shared project.

---

## 7. Cross-cutting concerns that affect testing

### 7.1 Randomness (no seams)

| Source | Used by |
|---|---|
| `Shared.Rng` (static) | `BlueprintExecutor`, `GenericItemBlueprint`, `GoldPouchBlueprint`, `MaterialItemBlueprint`, `FabricItemBlueprint`, `BaseJewelry` ctor, `BaseAnimal.OnBeforeDying` |
| `IEnumerableExtensions.Random()` (static) | `TileMap.GetRandomAdjacentTile`, blueprints (random concrete type / enchantment) |
| `new Random()` inline | `TileMap.GetRandomTilePosition`, `StealItemsAction.Perform`, `ThrowItemAction.Perform`, the AI of the NPCs, `BerrycraftAbility`, `ItemGenerator`, `OldMapGenerator` |

Until an injectable RNG is introduced, random behaviour can only be tested with range or statistical assertions, or with edge cases where the outcome is forced (e.g. a 0% or 100% steal chance).

### 7.2 Reflection & assembly scanning

- `WorldGenerator` scans **all loaded assemblies** for content types. Test fakes implementing `Item`, `CharacterAbility`, `ItemEnchantment` or `HumanoidBlueprint` will be picked up and must have the expected constructors. Duplicate `HumanoidType` keys throw.
- `MapLoader` and `GameIdentities` find the Demo assembly with `GetAssemblies().Single(a => a.GetName().Name == "ConsoleRoguelike.Demo")`, and `DescriptorJsonConverter` finds the Application assembly with `== "ConsoleRoguelike.Application"`. The match is exact, so test assemblies such as `ConsoleRoguelike.Demo.Tests` do not interfere. These lookups only see assemblies **already loaded** in the AppDomain. In the game Demo is always loaded first by `WorldGenerator`. In tests, the Demo assembly must be loaded before touching `GameIdentities` or `MapLoader`: `ConsoleRoguelike.Application.Tests` does it once with a `[ModuleInitializer]` (`Fixtures/DemoAssemblyLoader.cs`).
- `EventPresentationEngine` registers presenters from all loaded assemblies, test assemblies included.
- Blueprints require concrete item constructors of the exact shape `(Guid, ItemCondition, ItemQuality[, Material|Fabric])`.

### 7.3 Global/static state

`GameIdentities.Instance`, `RootScreen.ScreenSize`, `StringParsing`'s parser, static RNGs, static blueprint tables and static conversation choice lists in Demo, `Game.Instance` (used by `DefaultState` and `ListScreen`), and `BaseCharacter`'s static leveling handler dictionaries (stateless, safe).

### 7.4 SadConsole coupling

Everything in GameRules/Demo uses SadConsole only for the `Point` value type, so it is safe to test headless. In Application, every `ScreenSurface`/`ControlsConsole`/control-based class (all screens, states, detail writers, footers, presenters) most likely requires a running `Game.Instance` and loaded font. Treat these as integration/UI tests, or extract logic out of them.

---

## 8. Testability map & suggested test strategy

### 8.1 Tiers

| Tier | What | Dependencies | Examples |
|---|---|---|---|
| **1 – Pure unit** | Static/pure functions and simple value types | none | `ResourceI`/`ResourceF`, `PointExtensions`, `TurnQueue`, `Tile.IsWalkable`/`BlocksVision`, `AbilityScaling`, `Calculate*Price`, `Get*StealChance`, `BaseItem` value/throw formulas, mutators, leveling handlers, `ItemContainer`, `EventBag`, event/result record ctors, material/fabric multipliers, `StringAlignment`, `StringSplit`, `ColorExtensions`, `ItemPresentationUtils`, `ItemSelectionUtils`, identity providers built from in-memory dictionaries |
| **2 – Domain component** | Characters, items, actions, abilities, conversations against a small hand-built `World` | GameRules (+ Demo content) | `BaseCharacter` resources/attributes/skills/damage/death; `BaseHumanoid` equipment & inventory; every action's `Validate` and `Perform` (state + emitted events); Demo weapons/armor/consumables/enchantments/abilities; `Dialog` navigation; `Bandit.GetAction` |
| **3 – Engine integration** | `GameEngine.Next` turn loop, `TileMap` + pathfinding, `World` turn order | GameRules | Multi-character rounds, SP exhaustion, food starvation, invalid-action notification, death removing from queue |
| **4 – Content/data integrity** | Reflection-based loading, embedded resources | Demo, Application assemblies | `MapLoader` loads Lindernix; `WorldGenerator.Generate()` succeeds; every concrete `Item`/`CharacterAbility`/`ItemEnchantment`/`OnHitEffect`/`TileInhabitant`/conversation type and every enum value has an identity in `GameIdentities`; every `Event` type has a presenter; every concrete item has the constructor blueprints require |
| **5 – UI** | Screens, states, presenters, list framework | Headless SadConsole host (test-only `GameHost`, see [Testing.md §3](Testing.md#headless-sadconsole-ui-tests)) | The real `RootScreen` driven with simulated key presses and clicks: navigation, key bindings, commands, presenters, lists, trading/looting/stealing/skills screens |

### 8.2 Test infrastructure

The test projects, conventions, commands and progress are documented in [Testing.md](Testing.md). In short:

- **xUnit** test projects named after the module they test (`ConsoleRoguelike.Shared.Tests`, `ConsoleRoguelike.GameRules.Tests`, `ConsoleRoguelike.Demo.Tests`, `ConsoleRoguelike.Application.Tests`), under `tests/`, targeting `net6.0`, and included in `src/ConsoleRoguelike.sln`.
- Coverage with coverlet through `tests/coverlet.runsettings`, which ignores the code listed in §10.
- Hand-written test doubles in each project's `Fixtures/` folder, including a `TestWorldBuilder` (small walkable map, inhabitants, item types and enchantments), scriptable characters, equipment/weapon/armor doubles and usable item/ability doubles. The full list is in [Testing.md §3](Testing.md#3-conventions).
- GameRules has no access modifiers that block testing (everything public); `InternalsVisibleTo` is not needed.

---


## 9. Known defects & behaviour decisions

The defects found during analysis have all been reviewed. Each one is now **fixed**, **confirmed as intended** (tests should pin the current behaviour), or **excluded** from testing (see §10). Items found later, while writing the tests, are in §9.3 (fixed) and §9.4 (open). The numbering below is kept for reference.

### 9.1 Fixed

| # | Area | Fix |
|---|---|---|
| 1 | `BaseCharacter` buffs | `_buffs` is initialised in the constructor. `AddBuff` throws on a duplicate buff type and otherwise stores the buff, keyed by its type. `RemoveBuff`, `ReplaceBuff` and `HasBuff` work on that dictionary. |
| 3 | `StatMutator.Unmutate` | Subtracts its value, so equipping then unequipping restores the original stat. |
| 5 | `BaseItem` | The constructor assigns the `rarity` argument (default `Common`). `AlterCondition` / `AlterQuality` invoke `OnConditionAltered` / `OnQualityAltered` with a null guard, so nothing happens when nobody is subscribed. |
| 7 | `TileMap.GetArea` | The scan area includes its last row and column (`right − left + 1`), so `FindPath` works when the origin or destination is on the map border. |
| 8 | `PointExtensions.IsAdjacent` | True only for the 4 orthogonal neighbours (`|dx| + |dy| == 1`). Diagonals and distant points such as (2,−1) are not adjacent. This matches the NPCs' attack range and the non-diagonal pathfinder. |
| 9 | `Rng.WeightedRandom` | Rolls once in `[0, totalWeight)` with the shared static `Random` and returns the first element whose cumulative weight exceeds the roll. Each element is chosen with probability `weight / totalWeight`, and zero-weight elements are never chosen. Throws `ArgumentException` for negative weights or a total weight ≤ 0. |
| 9 | `Rng.Int(min, max, rollCount)` | Returns the sum of `rollCount` inclusive rolls whose combined bounds are exactly `[min, max]`. The division remainders are spread across the rolls, and floor division handles negative bounds. Throws `ArgumentException` if `rollCount ≤ 0` or `min > max`. |
| 11 | `BaseCharacter.AlterBaseSkill` | The new value is read *after* clamping. The integer-level comparison, the `SkillLevelingHandler` call and `CharacterBaseSkillLevelChangedEvent` all use the clamped value. `CharacterSkillChangedEvent` still carries the requested `delta`. |
| 12 | `BaseBow` / `BaseCrossbow` | Ranged damage and range are passed to `BaseRangedWeapon` in the right order. |
| 13 | `BaseRangedWeapon` | `GetRangedSpCost` uses float arithmetic and guards a zero ratio, the same way `BaseMeleeWeapon.GetMeleeSpCost` does; the result is converted to `int` only at the end. `GetRangedAttack` builds an `AttackType.Ranged` attack. |
| 14 | `BasePotion` | Uses the `id` passed to the constructor, and `AfterUsed` adds an `EmptyFlask` to the user's inventory. |
| 15 | Armor & enchantment value | `BaseHeavyArmor`, `BaseLightArmor` and `BaseItemEnchantment` apply `BaseValue × (multiplier − 1)`, like `BaseJewelry`. Better materials/fabrics and enchantments increase value; Wood/Cloth decrease it. |
| 16 | Enchantment rolls | `ItemEnchantments.GetRandomApplicableEnchantment(item, maxRarity)` searches from `maxRarity` downwards, stopping above `Common`, for an enchantment that can be applied to the item. It throws `NoApplicableEnchantmentException` if there is none. `GenericItemBlueprint`, `MaterialItemBlueprint` and `FabricItemBlueprint` use it. |
| 17 | `CitizenBlueprint` | The weapon uses `MaterialItemBlueprint` and the vest uses `FabricItemBlueprint`, with weighted `_materialTable` / `_fabricTable` like `BanditBlueprint`. |
| 20 | `ListScreen` | `ExpandRow` inserts children in order. `CollapseRow` unselects every child, including the last. Expanding and collapsing share one `DisplaysChildRows` rule, so collapsing a parent whose children are not displayed (single child, `ExpandSingleItem` off) does not remove unrelated rows. |
| 23 | `StealingState` | Exits on `T` instead of `L`. |
| 25 | `DialogScreen` | The identity providers' `GetText` already applies the `ConversationDescriptor`, so `DialogScreen` parses that text directly instead of running the descriptor a second time. The displayed output is unchanged. |

### 9.2 Confirmed as intended (pin with tests, do not "fix")

| # | Behaviour |
|---|---|
| 2 | `BaseCharacter.ReceiveHealing` returns `HealingApplied = min(amount, maxHp − amount)`. |
| 4 | `CharacterAbilities.GetAbility` checks `abilityType.IsAssignableFrom(typeof(CharacterAbility))`. |
| 10 | `EquipItemAction.Validate` does not require the item to be in the performer's inventory, since a character may equip something it doesn't own yet. |
| 18 | `BaseStaff` uses `ItemCategory.WeaponBlunt`. `BaseMagicWand` loses 10 condition per use, and its `ConditionCost` (25) is not used. |
| 19 | NPCs attack only when their target is at distance exactly 1 (orthogonal neighbour). |
| 21 | `StealChanceColumn` colours with `ColorFromCondition((int)stealChance)`. |
| 22 | `MeleeAttackEventPresenter` ends inside `Start()`. |
| 25 | `FoodDescriptor` casts the character to `Humanoid` without checking. |

### 9.3 Fixed while writing the tests

These were found while writing the tests (Tiers 1–5) and have been fixed. Each fix has tests that fail against the old code. The existing tests of the surrounding behaviour pass both before and after, so nothing that already worked has changed.

| Area | Problem | Fix | Tests |
|---|---|---|---|
| `StealItemsAction.GetStealChance` | Used `0` as "nothing accumulated yet", so when a 0%-chance item came first, the next item's chance replaced it. | Returns `0` for an empty list. Otherwise it starts at `1` and multiplies every item's chance, so any impossible item makes the whole steal 0%. | `StealChanceTests` |
| `ResourceI` / `ResourceF.AlterMaxValue` | Lowering the max did not clamp the current value, so `CurrentValue > MaxValue` was possible (e.g. losing a max-HP bonus at full HP). | After changing the max, the current value is clamped to it. Raising the max and negative current values (`AllowNegative`) are unaffected. | `ResourceITests`, `ResourceFTests`, `CharacterMutatorsTests` |
| `StringSplit.SplitElegantly` (both overloads) | The separating space was counted even for a chunk's first word, so a first word of length ≥ `maxLength` produced an empty leading chunk (a blank line). | The space is only counted when the chunk already has words, and empty chunks are never emitted. A word longer than `maxLength` is still kept whole on its own line. | `StringSplitTests` |
| `TurnQueue` / `World` turn order | When the *current* character was removed (e.g. it died in `EndTurn`), its follower took its index, and the following `World.AdvanceTurn` skipped that follower. If the removed character was last, the new round was not counted and the first character was skipped instead. | `TurnQueue.RemoveCharacter` remembers that the current character was removed, and the next `Advance` gives the turn to the follower instead of moving past it (wrapping to the first character if the removed one was last). `Advance` now returns whether a new round started, and `World.AdvanceTurn` counts rounds from that. Removing a character that is not in the queue no longer changes the current index. | `TurnQueueTests`, `WorldTests`, `GameEngineTurnOrderTests` |
| `GameEngine.Next` | The loop inside a turn had no limit. An NPC whose action kept failing validation was asked again forever, so `Next` never returned and the game froze. | An invalid action from an NPC is still reported through `OnInvalidActionResult`, but the NPC's turn is then skipped and a warning with the action and the result is written to the session log (§3.1). The player's behaviour is unchanged: it keeps its turn and is asked for new input. | `GameEngineTests` |
| `TradeStand.ReceiveAttack` | A destroyed stand dropped its wares on the floor but also kept them in its stock, so the same items existed in two places. | Each item is removed from the stock as it is dropped, so a destroyed stand is left empty. | `TradeStandTests`, `WeaponRackTests` (Demo) |
| `Legguards`, `Pants`, `Coif` (Demo armor) | Legguards were worn on the Head (clashing with the Helmet), Pants on the Feet (clashing with Boots) and the Coif on the Feet. No item used the Legs slot. | Legguards and Pants are worn on `BodyPart.Legs`, the Coif on `BodyPart.Head`. A full heavy set (Helmet, Platemail, Gauntlets, Legguards, Greaves) or light set (Coif, Vest, Gloves, Pants, Boots) can now be worn at once. | `ArmorTests` (Demo) |
| `Items.json`: `EmptyFlask`, `InertWand` | Neither item had an identity, so the game crashed (`KeyNotFoundException`) when the inventory showed the empty flask left after drinking a potion, or a used-up wand. | Added both identities: "Empty Flask" and "Inert Wand", with descriptions. | `GameIdentitiesTests`, `ItemIdentityTests`, `IdentityTemplatesTests` |
| `ItemCategories.json`: `Misc` | No identity for `ItemCategory.Misc` (used by those two items), so their name with category symbol crashed too. | Added the `Misc` identity: name "Misc.", glyph 5, white (`[ 255, 255, 255 ]`). | `GameIdentitiesTests.MiscItemCategory_HasAnIdentity`, `ItemIdentityTests` |
| `Items.json`: `Coif`, `Helmet` | Both were named "Vest". | Named "Coif" and "Helmet". | `GameIdentitiesTests.ItemNames_AreUnique` |
| `ItemIdentity.GetFullName` / `GetFullNameWithSymbol` | The fabric was never added to the item name (a Leather Vest showed as "Vest"). | Items made of a fabric get the fabric's `ItemNameTemplate` applied, the same way as materials ("Leather Vest"). | `ItemIdentityTests` |
| `ArcanistEnchantment` (Demo) | It accepted ranged weapons but cast every item to `MeleeWeapon`, so enchanting a bow or crossbow threw `InvalidCastException`. | Its magical on-hit damage is added to melee and ranged weapons alike, and ranged attacks carry it. | `DemoContentTests` |
| `BaseBerry` (Demo) | A base class that was not `abstract`, so `WorldGenerator` registered it as a buildable item type. | Made `abstract`, like the other item base classes. | `DemoContentTests.BaseBerry_IsAbstractLikeTheOtherItemBases` |
| `ListScreen` mouse clicks (Application) | The click guards compared the visible row (`CellPosition.Y`) with the row count, ignoring the scroll offset, so clicking the last visible line of a scrolled-down list (e.g. the footer row) indexed past the rows and crashed the game. This affected the inventory, shop, loot and stealing lists. | Both handlers (`OnContentsMouseClicked`, `OnSelectorMouseClicked`) compute the real row index (`CellPosition.Y + _topVisibleRow`) first and only act when it is an existing row. Clicks on rows that exist behave as before. | `ListScreenTests` |
| `MarginContainer` constructor (Application) | `base(containedScreen.Width + 4, ...)` read the argument before the null check, so a null contained screen threw `NullReferenceException`. | The contained screen is validated inside the `base(...)` call (`GetContainedScreen`), so a null one throws `ArgumentNullException` (`containedScreen`). | `MarginContainerTests` |
| `MapScreen` (Application) | A map smaller than the viewport could not be shown: the camera clamp went negative and `DrawMap` read past the tile array, so building the main screen threw `IndexOutOfRangeException`. | Each axis on which the map is smaller than the camera is **centred** (negative camera origin), and the camera ignores the hero on that axis. `DrawMap` leaves the cells around the map empty, hovering them is reported like leaving the map (`Point.None`), and clicking them does nothing. On axes where the map is at least as large as the camera, the camera follows the hero and clamps to the borders exactly as before, so maps like Lindernix behave the same. | `MapScreenTests` |

### 9.4 Open items

Found while writing the tests and not fixed yet. The wooden tiles are **to be fixed later**. Each defect has a test that describes the correct behaviour and is marked `Skip` (see [Testing.md §3](Testing.md#3-conventions)).

| Area | Problem | Skipped test |
|---|---|---|
| `Tiles.json`: `WoodenWall`, `WoodenDoor` (Application) | These tiles have no identity, and `TileIdentityProvider` doesn't check that every `Tile` has one. Latent: Lindernix doesn't use them, but a map that does would crash when drawn. Fix by adding both identities (name, glyph and colour); optionally also make `TileIdentityProvider` check completeness like `SkillIdentityProvider` does. | `GameIdentitiesTests.WoodenTiles_HaveAnIdentity` |

Not defects, but worth knowing:
- Code that can't be tested headless because it reaches `SadConsole.Game.Instance` (the real MonoGame host): Esc-to-exit in `DefaultState`, and Shift+click multi-selection in `ListScreen` (`OnContentsMouseClicked` with `AllowMultiselect`). Their logic is tested through the public selection methods instead.
- Unused code found by the UI tests: `SkillsListScreen.CreateItemStacks` is never called, and `DialogScreen.OnCurrentPageChanged` is never subscribed.
- `CharacterPickedUpItemEvent`, `CharacterSkillXpChangedEvent` and `CharacterBaseSkillDeleveledEvent` (GameRules) are not raised anywhere yet. They are kept on purpose for upcoming features.
- Several events have no presenter on purpose: state changes (attributes, skills, stats, resources, gold) are read directly by the UI, `ConversationPageChangedEvent` is refreshed through the `ConversationChoiceExecutedEvent` presenter, and `ItemThrowEvent` belongs to the excluded throwing feature.

---

## 10. Excluded from testing

These parts of the codebase are **kept in the code but excluded from testing and from the coverage target**, at your request. Do not write tests for them, and configure the coverage tool to ignore them. For example, use coverlet's `ExcludeByFile` setting, or mark the types or members with `[ExcludeFromCodeCoverage]` and enable coverlet's `ExcludeByAttribute`.

| Reason | Excluded code | Location |
|---|---|---|
| **Distance-based ranged hit chance is not implemented yet** | `BaseRangedWeapon.GetHitChance(attacker, distance)`, which throws `NotImplementedException`. Nothing calls it: ranged attacks use `GetHitChance(attacker)`. It is marked `[ExcludeFromCodeCoverage]` because the rest of the file is tested. | `Demo/Items/Weapons/BaseRangedWeapon.cs` (that method only) |
| **Throwing is not implemented yet** (defect #6) | `ThrowItemAction`; `ItemThrowEvent`; the throw members of `Item`: `GetThrowDistance`, `GetThrowDamage`, `GetThrowPrecision`, `GetThrowSpCost` in `BaseItem` and `GoldPouch` | `GameRules/Characters/Actions/ThrowItemAction.cs`, `GameRules/Events/ItemThrowEvent.cs`, `GameRules/Items/BaseItem.cs`, `GameRules/Items/GoldPouch.cs` |
| **Item-on-item usage UI is work in progress** (defect #24) | `InventoryItemTargetScreen`, `UseItemOnItemFooter`, `InventoryItemTargetItemWriter`; `InventoryScreen.OnUseItemOnSelfSignal`, which is never raised | `Application/Screens/Inventories/ItemTarget/Items/` (whole folder), `Application/Screens/Inventories/InventoryScreen.cs` (that event only) |
| **Currently unused code** (defect #26) | `StringProvider` | `Application/Presentation/StringProvider.cs` |
| | `ResourcesDescriptor` | `Application/Presentation/Descriptors/Generic/ResourcesDescriptor.cs` |
| | `MathExtensions` | `Application/Utils/MathExtensions.cs` |
| | Application's `IEnumerableExtensions` (the Shared one is used and **is** tested) | `Application/Utils/IEnumerableExtensions.cs` |
| | `ListData` | `Application/Screens/Lists/ListData.cs` |
| | Coreography/Audiovisual framework: `Coreography`, `SerialCoreography`, `ParallelCoreography`, `IAudiovisual`, `WaitAudiovisual`, `CustomInstantAudiovisual` | `Application/EventPresentation/Coreographies/`, `Application/EventPresentation/Audiovisuals/` |
| | `TestMap.txt` (embedded resource, not code) | `Application/Files/TestMap.txt` |
| | `OldMapGenerator` | `Demo/Worlds/OldMapGenerator.cs` |
| | `ListExtensions` | `Shared/ListExtensions.cs` |

When an excluded part is finished or starts being used, remove it from this list and from the coverage exclusions.
