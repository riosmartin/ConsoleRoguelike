# Plan – Turns instead of energy

**Status: finished.** Every step in [§4](#4-implementation-order) is implemented, tested and reviewed, including a run of the real game; the result is described in [Architecture.md](../../Architecture.md) (§2.2, §2.3, §4.3, §4.4, §6.3, §11.1). Every decision is in [§6](#6-decisions).

Paths are relative to `src/`. See [Architecture.md](../../Architecture.md) for the existing systems.

## 1. Summary

Energy is the `CharacterResource.Sp` resource. Every character refills it at the start of its turn, actions subtract their SP cost, and the engine passes the turn when it reaches 0 or less. SP can go negative, which is how a long action like resurrecting carries over into later turns.

The new rule:

| Today | After the change |
|---|---|
| Action with an SP cost greater than 0 | **Consumes the turn.** The action is performed and the character's turn ends right away. |
| Action with no SP entry, or with an SP cost of 0 | **Doesn't consume the turn.** The character can keep acting. |
| SP runs out, so the character passes | Gone. Only a turn-consuming action or `PassAction` ends the turn. |
| SP shown as a resource and in costs (yellow lightning, glyph 274) | The SP resource is removed everywhere. The same glyph and colour now mark "consumes the turn", before the other resources an action costs. |

Other resources (HP, food, mana) keep working as they do now through `GetActionCosts`, `HasEnoughResources` and `PerformAction`.

## 2. Classifying the actions

| Action | SP cost today | After |
|---|---|---|
| `WalkAction` | `GetWalkCost()`: 50, or 25 for `Bunny` | Consumes the turn |
| `MeleeAttackAction` | `GetMeleeAttacksCost()`: the weapons' cost after attack speed, 25 unarmed, or the animal's `meleeSpCost` | Consumes the turn |
| `ThrowItemAction` | `Item.GetThrowSpCost()`, which still throws `NotImplementedException` | Consumes the turn |
| `EquipItemAction` / `UnequipItemAction` | 50 / 25 | Consumes the turn |
| `DropItemsAction` / `LootItemsFromTileAction` | 20 / 25 | Consumes the turn |
| `StealItemsAction` | 20 | Consumes the turn |
| `ResurrectAction` | 500 (5 turns for a 100-SP performer) | Consumes the turn, only that one (D2) |
| `CastSelf/Tile/ItemTargetAbilityAction` | The ability's SP: 1 or 2 in all four abilities | Consume the turn |
| `UseItemOnSelf/Tile/ItemAction` | The item's SP: 25 for food and berries, 35 for potions, 2 for the Spark wand | Consume the turn |
| `ExecuteConversationChoiceAction`, `ReadSignpostAction` | 0 | Don't consume the turn |
| `BuyItemsAction`, `SellItemsAction`, `Deposit/WithdrawItemsAction`, `Deposit/WithdrawGoldAction`, `RestAction`, `PassAction` | None | Don't consume the turn (`PassAction` still ends it, as now) |
| `AnnounceAction` (town crier) | None, but it calls `Pass` itself | Consumes the turn, without the manual `Pass` (D9) |

## 3. Proposed design

### 3.1 GameRules

1. **`CharacterAction`** gets `bool ConsumesTurn { get; }`. Each action returns `true` or `false` according to §2. **`ActiveAbility`** gets `bool ConsumesTurn { get; }` too (`true` in the four abilities), and the `Cast…AbilityAction`s return `Ability.ConsumesTurn` (D6). **`UsableOnSelfItem`, `UsableOnTileItem` and `UsableOnItemItem`** get it as well, and the `UseItemOnSelf/Tile/ItemAction`s return `Item.ConsumesTurn` (D11).
2. **`BaseCharacter.PerformAction`** pays the costs, performs the action, then calls `Pass` if `action.ConsumesTurn`. An invalid action is never performed, so it never ends the turn: the player is asked again, as now.
3. **`GameEngine.Next`** loses the `Sp <= 0` check. The loop already stops when the turn state is no longer `PlayingTurn`. A character killed by its own action and a map change keep working as now. After travelling, the traveller's turn ends on the next call instead of continuing with its leftover SP.
4. **`BaseCharacter`**: no `maxSp` constructor parameter, no SP resource, no SP exclusion in `HasEnoughResources` and `PerformAction`, no SP refill in `StartTurn` (the method stays for start-of-turn effects). `BaseWalkCost`, `GetWalkCost`, `GetMeleeAttacksCost` and `GetRangedAttacksCost` are removed, also from `Character`, `BaseHumanoid` and `BaseAnimal`. `GetRangedAttacksCost` isn't called anywhere today.
5. The `maxSp` parameter is removed from the constructor chain: `BaseHumanoid`, `Creature`, `PlayerCharacter`, and in Demo `Hero`, `BaseNpc`, `BaseTrader` (`TraderMaxSp`), `BaseAnimal`, every NPC and animal, `StarterCharacters` and `WorldGenerator`.
6. **Combat**: `MeleeWeapon.GetMeleeSpCost` and `RangedWeapon.GetRangedSpCost` are removed. `WeaponAttack.SpCost` is removed too; the class isn't used anywhere.
7. **Items**: `Item.GetThrowSpCost` is removed from `Item`, `BaseItem` and `GoldPouch`. Usable items keep `UseCost`, which is now empty for every item but stays for other resources, like `AbilityCosts` does. Their `ConsumesTurn` (item 1) is `true` in every item today.
8. **`CharacterResource.Sp`** is removed from the enum. The SP entries and every `BaseSpCost`/`SpCost` constant are removed from the actions. `ResurrectAction` loses its comment about the SP debt.
9. **`AgilityLevelingHandler`** stops raising max SP, with nothing in exchange for now (D5).
10. **`CharacterStat.MeleeAS` / `RangedAS`** only exist to lower SP costs, so they are removed (D4).

### 3.2 Demo

1. The abilities lose their SP entry: `SparkAbility`, `RottingFeastAbility`, `MysticAugmentAbility`, `BerrycraftAbility`.
2. The weapons lose `baseSpCost` and `CombatSkillASFactor`: `BaseMeleeWeapon`, `BaseRangedWeapon`, every weapon base class (`BaseAxe`, `BaseBluntWeapon`, `BaseBow`, `BaseCrossbow`, `BaseDagger`, `BaseStaff`, `BaseSword`), and every weapon instance's constructor argument (about 40 files).
3. The usable items lose `spCost` and implement `ConsumesTurn` (`true`): `BaseUsableOnSelfItem`, `BaseUsableOnTileItem`, `BaseFood`, `BaseDish`, `BaseDrink`, `BaseFoodBasic`, `BaseFoodIngredient`, `BaseBerry`, `BaseManaPotion`, `BaseMagicWand` (which reads the ability's SP today), `PurpleBerry`, and every food instance.
4. The animals lose `meleeSpCost` (`BaseAnimal`, `Wolf`, `GiantRat`, `Bunny`), and `Bunny` loses its `WalkCost` override.
5. `ReadSignpostAction` loses its 0-SP cost. `AnnounceAction` declares `ConsumesTurn = true` and stops calling `Pass` (D9).

### 3.3 Application (presentation)

1. **Identities**: the `Sp` entry is removed from `Files/Identities/CharacterResources.json`. A new **`Files/Identities/Misc.json`** holds the identities that don't belong in any other file, starting with the turn (D8):
   - `MiscIdentity` (`Presentation/Identities/Misc/`): `Name` and `Description` read from their keys through `GameTexts`, `Symbol` and `Color` (D13), and `GetColoredSymbolString()`, like `CharacterResourceIdentity` and `CharacterAttributeIdentity`. The name and description aren't shown anywhere yet (D12).
   - `MiscIdentityProvider`, exposed as `GameIdentities.MiscIdentityProvider`, created like the other providers from the embedded JSON.
   - The JSON is keyed by a new Application enum, `MiscElement` (`Presentation/Identities/Misc/`), with a single `Turn` value for now (D11):
     ```json
     {
       "Turn": {
         "NameKey": "misc-Turn",
         "DescriptionKey": "misc-Turn.description",
         "Symbol": 274,
         "Color": [ 247, 255, 3 ]
       }
     }
     ```
   - `Misc.json` is added to the `EmbeddedResource` list of `ConsoleRoguelike.Application.csproj`, where each identity file is listed by name.
   - The texts go in a new `misc.ftl` in each language (D12), which the existing `*.ftl` wildcard already embeds. It's added to the table of files in `docs/Localization/Guide.md`.
2. **Costs in the details screens**: `ListDetailsWriterUtils.CreateResourceCostString` takes the resource costs and whether the action consumes the turn. It puts the turn glyph first, without a number, then the resources: `Pay ⚡+1●`, or only `Pay ⚡` (D7). The glyph isn't added anywhere costs aren't shown today. Callers:
   - `AbilityDetailsWriter`: the ability's costs and `ConsumesTurn`.
   - `UsableItemDetailsWriter`: the item's `UseCost` and `ConsumesTurn`.
   - `MeleeItemDetailsWriter`: keeps its cost line, now only `Pay ⚡`.
3. `InhabitantInfoScreen` (resource bars) and `CreationOverview` (resources and stats tables) iterate the enums, so the SP bar and the attack-speed rows go away without changes.
4. `Presentation/Descriptors/Generic/ResourcesDescriptor` isn't used anywhere and has nothing SP-specific in it. It stays as it is.
5. **Localization**, in `en` and `es`: remove `resource-Sp`, `stat-MeleeAS` and `stat-RangedAS`, rewrite the Agility description without the maximum SP, and add the turn's name and description. The Spanish name uses the glossary's **Turno**. The texts that only say "energy" in lore descriptions (recurve bow, Spark wand, Spark) aren't the resource and stay. **Glossary**: remove the rows for `Sp`, `Melee Attack speed` and `Ranged Attack speed`.

### 3.4 Multiplayer

1. The examples in the doc comments of `EntityChange` and `CapturedValues` use `"resources.Sp"`. They change to `"resources.Hp"`.
2. **`GameProtocol.Version`** goes from 2 to 3. Saves from version 2 have the SP resource and the attack-speed stats in them, so `SaveGameFolder.Load` refuses them as "another version" instead of failing while reading the world. The current saves are lost (D10).
3. **After a change of map**, `GameServer` plays the rest of the turn itself and sends it in an update of its own. The engine stops when the party changes map so the new map is presented first, and the step already consumed the traveller's turn, so no player could send the next action and the game would wait forever (D14).

### 3.5 Tests

| Project | Changes |
|---|---|
| GameRules.Tests | `GameEngineTests`: replace the automatic pass on SP and SP-debt tests with "a turn-consuming action ends the turn", "a free action keeps it" and "an invalid action doesn't end it". Update `WalkActionTests`, `MeleeAttackActionTests`, `ItemHandlingActionsTests`, `StealItemsActionTests`, `UseItemActionsTests`, `ResurrectActionTests`, `ExecuteConversationChoiceActionTests`, `BaseCharacterTests`, `AttributeLevelingHandlersTests`, `CharacterMutatorsTests`, `StateValuesTests` (use another resource), `MapTransitionsTests`, and the fixtures (`TestCreature`, `TestHumanoid`, `TestPlayer`, `TestWeapons`, `TestUsableItems`, `TestAbilities`). Add a test per action for `ConsumesTurn` (the cast and use actions following their ability or item), and one that resurrecting ends only the current turn. |
| Demo.Tests | `ConsumesTurn` of the abilities and usable items, and constructors and costs in `TestCharacters`, `AnimalsTests`, `BanditTests`, `CharactersTests`, `CityDefenseTests`, the item, weapon and ability tests, `ReadSignpostActionTests`, `WorldGeneratorTests`, `DemoContentStateTests`. |
| Application.Tests | `ListDetailsWriterUtilsTests` (the turn glyph first, alone or with other resources), `CharacterMutatorExtensionsTests`, `TargetingStatesTests`, `BuyScreenTests`, and the two `MapScreenTests` that lower the hero's SP so the NPCs act after one step: a single step now ends the turn anyway. A test that every `MiscElement` has an identity with its texts in every language. |
| Multiplayer.Tests | `GameServerGameTests`: the trades test checks that the turn isn't ended instead of the SP. The "turn given back after an SP debt of several rounds" test is removed: with no debts, the crowded-map test already covers giving the turn back. |

### 3.6 Documentation

- `Architecture.md`: the turn loop (§2.2, the sequence diagram and the `TurnState` transitions), the resources (§4), the "SP cost" column of the action table (replaced by "Consumes the turn"), the weapon formulas, the Agility handler, the hero's 100 SP in the world generator, the engine notes on SP debts, and the new `Misc.json` identities in the identities section (§5.2).
- `Testing.md`: the rows that mention SP costs and debts.
- `Localization/Guide.md`: the new `misc.ftl` in the table of files, and the glossary rows removed in §3.3.
- The completed plans are history and stay as they are.

## 4. Implementation order

1. **Done.** GameRules: `ConsumesTurn`, the engine and `PerformAction`, then removing SP from characters, actions, weapons and items. GameRules tests.
2. **Done.** Demo: constructors, abilities, weapons, items, animals. Demo tests.
3. **Done.** Application: the misc identities, the cost strings, localization and glossary. Application tests.
4. **Done.** Multiplayer: protocol version, comments, tests.
5. **Done.** Documentation.
6. **Done.** Check: `dotnet test src/ConsoleRoguelike.sln`, then a hidden-window run that walks, attacks and eats, with screenshots of the ability and item details to check the turn glyph.

## 5. Gameplay consequences

These follow directly from the rule. All of them are accepted (D1, D3, D5); balance will be adjusted later.

1. **Movement is one tile per turn for everyone.** Today a 100-SP hero walks 2 tiles per turn, a bunny 3, a wolf 2, and citizens and traders (50 SP) 1. Speed differences disappear, so a fleeing bunny can no longer outrun anyone, and the hero can no longer outrun a citizen or guard.
2. **Holding a movement key** waits for the whole round after every step. In multiplayer, players alternate one step each. In [MovementPerformance](../MovementPerformance.md) a step that ends the round measured 60–67 ms against 57–61 ms for one that doesn't, so the cost per step barely changes, but the NPCs act twice as often relative to the hero.
3. **Inventory handling becomes expensive**: equipping, unequipping, dropping and looting were 2–5 per turn and are now one per turn.
4. **Cheap attacks lose their advantage**: unarmed attacks were 4 per turn and fast weapons like daggers could attack several times. Now every attack is one per turn, so weapons only differ in damage, hit and crit.
5. Free actions (talking, trading, banking, resting, reading signposts) can still be repeated without limit in a turn, as now.

## 6. Decisions

| # | Topic | Decision |
|---|---|---|
| D1 | Walking | Consumes the turn. Characters move one tile per turn, following the normal movement rules. |
| D2 | Resurrection | Consumes only the current turn. No turns are skipped afterwards. |
| D3 | Speed differences between creatures | They disappear. That's fine for now. |
| D4 | Attack speed | `MeleeAS`, `RangedAS` and the combat skills' attack-speed factor are removed. |
| D5 | Agility | Loses max SP with nothing in exchange; it will be balanced later. |
| D6 | Declaring it | A `ConsumesTurn` property on `CharacterAction` and on `ActiveAbility` (and the usable items, D11). |
| D7 | Showing it | The turn glyph goes **before** the other resources, without a number: `Pay ⚡+1●`, or `Pay ⚡`. The melee weapon details keep their cost line. The glyph isn't added where costs aren't shown today. |
| D8 | Identity | A new `Misc.json` for identities that don't fit any existing file, with a `MiscIdentity` that has a glyph, a name and a description. The turn is its first entry. |
| D9 | `AnnounceAction` | Declares `ConsumesTurn = true` and stops calling `Pass` itself. |
| D10 | Saves | The protocol version goes up, and the current saves are lost. |
| D11 | Usable items and `Misc.json` keys | The usable items have `ConsumesTurn` too. `Misc.json` is keyed by a new `MiscElement` enum. |
| D12 | Turn texts | Its name and description go in a new `misc.ftl` in every language. They aren't shown anywhere yet. |
| D13 | Glyph of `MiscIdentity` | The symbol and its colour. |
| D14 | Turn after changing map | The server plays the rest of the turn after sending the arrival, instead of waiting for an action nobody can send. Map tests compare maps by id, so a failure is reported instead of crashing the test run. |
