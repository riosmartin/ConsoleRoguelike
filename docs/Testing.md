# ConsoleRoguelike – Testing Guide

How the test suite is organised, how to run it, and how far it has progressed. The overall test strategy (the tiers, what is excluded and why) is described in [Architecture.md §8–§10](Architecture.md#8-testability-map--suggested-test-strategy).

---

## 1. Framework and projects

All tests use **xUnit** (`xunit` 2.9.3, `xunit.runner.visualstudio` 2.5.8, `Microsoft.NET.Test.Sdk` 17.8.0) and target **net6.0**, like the game. Coverage is collected with **coverlet** (`coverlet.collector` 6.0.2).

Each production module has one test project with the same name plus `.Tests`. The projects live in the `tests/` folder and are part of `src/ConsoleRoguelike.sln`, under the `tests` solution folder:

| Test project | Tests the module | Project references |
|---|---|---|
| `tests/ConsoleRoguelike.Shared.Tests` | `ConsoleRoguelike.Shared` | Shared |
| `tests/ConsoleRoguelike.GameRules.Tests` | `ConsoleRoguelike.GameRules` | GameRules (and Shared transitively) |
| `tests/ConsoleRoguelike.Demo.Tests` | `ConsoleRoguelike.Demo` | Demo (and GameRules, Shared transitively) |
| `tests/ConsoleRoguelike.Application.Tests` | `ConsoleRoguelike.Application` | Application (and Demo, GameRules, Shared transitively) |
| `tests/ConsoleRoguelike.Networking.Tests` | `ConsoleRoguelike.Networking` | Networking (and Shared transitively) |
| `tests/ConsoleRoguelike.Server.Tests` | `ConsoleRoguelike.Server` | The dedicated server (and everything it uses transitively) |
| `tests/ConsoleRoguelike.Multiplayer.Tests` | `ConsoleRoguelike.Multiplayer` | Multiplayer and Demo (the real content to serialize; GameRules, Shared transitively) |

Sharing the module name is possible because the code that looks up the Demo and Application assemblies by reflection (`GameIdentities`, `DescriptorJsonConverter`, `MapLoader`) matches the **exact** assembly name (`== "ConsoleRoguelike.Demo"`, `== "ConsoleRoguelike.Application"`) instead of a substring. A test assembly such as `ConsoleRoguelike.Demo.Tests` therefore no longer matches.

---

## 2. Running the tests

From the repository root:

```bash
# Every test project
dotnet test src/ConsoleRoguelike.sln

# A single project
dotnet test tests/ConsoleRoguelike.GameRules.Tests

# With coverage (Cobertura XML per test project, written under each project's TestResults folder).
# Build first, then run the tests without building.
dotnet build src/ConsoleRoguelike.sln
dotnet test src/ConsoleRoguelike.sln --no-build --collect:"XPlat Code Coverage" --settings tests/coverlet.runsettings

# If a module is missing from the merged numbers, collect that test project on its own
dotnet test tests/ConsoleRoguelike.Application.Tests --no-build --collect:"XPlat Code Coverage" --settings tests/coverlet.runsettings
```

`tests/coverlet.runsettings` limits coverage to the six production assemblies and excludes the files listed in [Architecture.md §10](Architecture.md#10-excluded-from-testing).

> Always build first and collect coverage with `--no-build`. When `dotnet test` builds and collects coverage in the same command, coverlet sometimes reports nothing for the module under test (it then shows a near-zero coverage) even though every test passes. Even with `--no-build`, the solution-wide run occasionally leaves one module out of its reports; collecting that test project on its own gives the right number.

> Tests that write files (the logging tests) use a `TemporaryDirectory` under the system temp folder and delete it afterwards, so running the tests never writes into the project's `logs/` folder.

> Building the solution while the game is running (e.g. from the VS Code debugger) fails with file-lock errors, because the running game holds the Application output DLLs. Stop the game first.

---

## 3. Conventions

- **Folder and namespace mirror the production code.** For example, the tests for `GameRules/Characters/Mutators/StatMutator.cs` are in `tests/ConsoleRoguelike.GameRules.Tests/Characters/Mutators/`, namespace `ConsoleRoguelike.GameRules.Tests.Characters.Mutators`.
- **One test class per production class**, named `<Class>Tests`. When several small types are tested together, the class is named after the group (e.g. `CharacterMutatorsTests`, `EnumIdentityProvidersTests`).
- **Test names** follow `Method_Scenario_ExpectedResult` (e.g. `AlterCondition_WithoutSubscribers_DoesNotThrow`).
- **Arrange / Act / Assert** blocks separated by a blank line, using explicit types like the production code.
- **No mocking library.** Test doubles are small hand-written classes in each project's `Fixtures/` folder.
- **One kind of double per fixture file, named after what it contains.** For example `TestBuffs.cs` holds the test buffs, `TestWeapons.cs` the test weapons. A single-class file is named after its class (`TestCreature.cs`). Don't add a class to a file whose name describes something else, and don't create catch-all files such as `TestDoubles.cs`.
- **Behaviour confirmed as intended** (Architecture.md §9.2) is pinned by tests as it is.
- **Defects found while testing** get a test describing the *correct* behaviour. While the defect is still open, mark the test `[Fact(Skip = "Known defect (docs/Architecture.md §9.4): ...")]`, and remove the `Skip` when the defect is fixed. Open defects and their skipped tests are listed in Architecture.md §9.4; fixed ones are in §9.3.
- **Every fix is checked against the old code**: the new tests must fail when the fix is reverted, while the existing tests of the surrounding behaviour must pass both before and after (no regressions).
- **Randomness** cannot be seeded yet (Architecture.md §7.1), except in the map generators, which receive their `Random`. Other random code is tested with range assertions, "eventually returns every value" loops, or statistical tolerances wide enough to never fail in practice.
- **Content/data integrity tests** that check every type of a kind at once (not one production class) live in a `Content/` folder, e.g. `ConsoleRoguelike.Demo.Tests/Content/DemoContentTests.cs`.
- **Don't give `TileMap`s to assertions that print their values** (`Assert.All`, `Assert.Equal` with collections of maps...). The maps of the world are connected in circles, and xUnit crashes the whole run when it has to print one. Use a loop, or compare something taken from the map.
- **Excluded code** (Architecture.md §10) has no tests. Whole files are excluded from coverage in `tests/coverlet.runsettings` (`ExcludeByFile`). When only one member of an otherwise tested file is excluded, mark that member with `[ExcludeFromCodeCoverage(Justification = "...")]` (from `System.Diagnostics.CodeAnalysis`) and point the justification to Architecture.md §10.

- **The tests run in English** (`GameTextsInitializer`), although the game's default is Spanish, and a missing or wrong text makes a test fail. A test that changes the language of `GameTexts.Instance` must be in the `SadConsole` collection, which runs alone, and set English again when it ends.

### Shared fixtures

| Project | Fixture | Purpose |
|---|---|---|
| GameRules.Tests | `TestCreature` | Minimal `Creature` used to exercise `BaseCharacter` logic (resources, stats, attributes, skills). Its `ActionProvider` decides what it does on its turn (no action by default), `GetActionCalls` counts how many times it was asked for an action, and `DiesAtTheEndOfItsTurn` kills it when its turn ends. |
| GameRules.Tests | `TestPlayer` | Minimal `PlayerCharacter`: it only acts when an action is queued with `SetNextAction`, so `GameEngine.Next` stops on its turn. |
| GameRules.Tests | `TurnCountingPlayer` | A `TestPlayer` that counts the turns it ends. |
| GameRules.Tests | `ScriptedAction` | An action that does what the test says and records who performed it. `ScriptedAction.Travel(map)` takes the party to a map. |
| GameRules.Tests | `TestHumanoid` | Minimal `BaseHumanoid`, also usable as `Trader`, `Stealable` and `TileInhabitant`. |
| GameRules.Tests | `TestItems.Create(...)` | Builds a `BaseItem` with the given value, condition, quality, weight, category and rarity. |
| GameRules.Tests | `TestItemEnchantment` | Configurable enchantment (rarity, applicability) that records what it was applied to. |
| GameRules.Tests | `TestConversationChoice`, `TestAbility`, `OtherTestAbility`, `TestEvent` | Minimal implementations of GameRules interfaces and records. |
| GameRules.Tests | `CharacterSnapshot` | Captures every stat and resource maximum of a character, to assert exactly which ones changed. |
| GameRules.Tests | `TestValues` + `RecordConstructorAssertions` | Generic checks that every event / action result record exposes its constructor arguments and null-guards its reference arguments. New records are picked up automatically. |
| Application.Tests | `TestItems`, `OtherTestItem`, `TestAbility`, `TestOnHitEffect`, `TestItemEnchantment`, conversation choice/page doubles | Inputs for the identity providers and inventory utilities. |
| GameRules.Tests | `RecordingLogger` (`TestLoggers.cs`) | Keeps every logged message in memory, to assert what the engine logged. |
| Application.Tests | `DemoAssemblyLoader` | A `[ModuleInitializer]` that loads the Demo assembly before any test runs, so `GameIdentities.Instance` can resolve Demo types (Architecture.md §7.2). |
| Application.Tests | `GameTextsInitializer` | A `[ModuleInitializer]` that sets the game's texts in English and makes a missing or wrong text throw. |
| Application.Tests | `TestLogger` | Keeps every logged message, to assert what was logged. |
| Application.Tests | `DemoTypes`, `DemoItemFactory` | Every concrete Demo type of a given kind (items, abilities, inhabitants, conversation pages/choices...), and real Demo items built through their blueprint constructor. |
| Demo.Tests | `MapAnalysis` | Measures generated maps: connected regions, walking distances, passage widths, tile counts. |
| Application.Tests | `TestCharacterMutators` | A mutator kind the presentation doesn't know, to test the unknown-mutator error. |
| Application.Tests | `ManualTickClock` | A server's clock that ticks when the test says. |
| Application.Tests | `TestGameSession` | A `GameSession` over a local engine for worlds with several players, as a networked game has. The hero is the first player; the test chooses who is away, can take the turn away from the hero (`CanPlay`), and raises the connection, disconnection and world-replaced events. It also switches how time passes, ticks (`Tick`) and can imitate the recovery of a failed tick (`FailTick`). |
| Application.Tests | `Polling.Until(condition, poll)` | Waits (10 s at most) for something done on other threads, such as a server answering, calling the poll (an application or client update) between checks, as the game loop would. |
| Shared.Tests | `TemporaryDirectory` | A unique temp folder for tests that write files, deleted when disposed. |
| GameRules.Tests | `TestStatue`, `UncapturableValue` (`TestRestorables.cs`) | A `Restorable` inhabitant whose constructor needs another one (for creation order and cycles), and a value object that breaks the capture convention. |
| Demo.Tests | `CapturedStates` | Round trips of captured states: capture an entity and everything it references, restore it, capture the copy again and compare both value by value (`AssertEqual` also compares whole `WorldState`s). |
| Demo.Tests | `DemoItems` | Every concrete Demo item type, created with the constructor its blueprint uses. |
| Networking.Tests | `NetworkTestSetup` | The test serializer (with the `Chat` message), a fast heartbeat, short handshake timeout, and `Hello`s that match the server. |
| Networking.Tests | `Chat`, `Unregistered` (`TestMessages.cs`) | A game message for the tests, and one nobody registered. |
| Networking.Tests | `Inbox<T>` | Collects what events report, so a test can await the next one (with a 5 s timeout instead of hanging). |
| Networking.Tests | `ManualApprover` (with `PendingJoin`) | A join approver the test decides by hand, as the host would. |
| Networking.Tests | `SplittingTransport` | Wraps a transport so writes arrive in small pieces with short delays and reads get a few bytes, as over a slow network. |
| Networking.Tests | `TrickleStream` | A stream whose reads return one byte each. |
| Multiplayer.Tests | `DemoContent` | The Demo assembly, its concrete types and items, the `GameTypeNames` for it, and `WorldProperties` with every Demo ability and recipe. |
| Multiplayer.Tests | `MessageTestWorld` | A small world with every kind of entity a message can refer to (two players, one dead with its headstone, a trader and his rack, a bandit, a wolf, a signpost, a campfire, an item pile, one item of every type), and `ValueFor(type)`, a value of any type an action or event constructor needs. |
| Multiplayer.Tests | `TestUsableOnItemItem` | An item usable on another item: no Demo item is one yet. |
| Multiplayer.Tests | `TestGames` | Small worlds for networked games: players side by side, two wolves and a bunny that keep the NPCs busy, heroes able to cast Berrycraft; an optional customization (starving players, a transition...). |
| Multiplayer.Tests | `GameTestHost` | A `GameServer` and `GameClient`s over the in-memory transport: joining, starting a game, driving each client's `Update` like the game loop (keeping the events each one received), waiting until everything settled, and `AssertInSyncAsync`, which compares every client's whole world with the server's (maps, visibility, entities, progress) in a canonical form. |
| Multiplayer.Tests | `RecordingApprover` | The host's decisions on join requests, set by the test, with every request it was asked about. |
| Multiplayer.Tests | `RecordingTransport` | Records the type and size on the wire of every message the server sends, and can make the last client stop reading. |
| Multiplayer.Tests | `ManualTickClock` | The server's clock in `GameTestHost`: it only ticks when the test says, also while stopped, to imitate a late tick. |
| Multiplayer.Tests | `FaultyWolf` | A wolf whose AI throws in continuous time, to make a tick fail. |
| Networking.Tests | `StalledStream` | The other side neither sends nor reads. |
| GameRules.Tests | `TestWorldBuilder` | Builds a small `World` on walkable stone floor: size, the hero and other players (`WithPlayer`, after the hero in `World.Players`), inhabitants and their positions (queued for turns in the order added), special tiles, item types and enchantments. |
| GameRules.Tests | `TestEquipment`, `TestArmor`, `TestMeleeWeapon`, `TestRangedWeapon`, `TestOnHitEffect` | Equipment doubles with fixed damage and resistances; the on-hit effect records each application. |
| GameRules.Tests | `TestUsableOnSelfItem`, `TestUsableOnTileItem`, `TestUsableOnItemItem`, `TestSelfTargetAbility`, `TestTileTargetAbility`, `TestItemTargetAbility` | Usable items and abilities that record their calls and return a configurable validation result. Whether they consume the turn is configurable too (`ConsumesTurn`, true by default). |
| GameRules.Tests | `BlueprintHumanoid`, `BlueprintCreature`, `ConcreteBlueprintItem` (+ abstract base and sibling) (`TestBlueprintTypes.cs`) | Types with the constructor shapes that blueprints create by reflection. |
| GameRules.Tests | `TestHumanoidBlueprint`, `FixedItemBlueprint` (`TestBlueprints.cs`) | A concrete humanoid blueprint, and an item blueprint that always builds a given item. |
| GameRules.Tests | `TestBuff`, `OtherTestBuff` (`TestBuffs.cs`) | Concrete buffs. |
| GameRules.Tests | `StaticInhabitant`, `VisionBlockingInhabitant` (`TestInhabitants.cs`) | Inhabitants that aren't characters, see-through and opaque. |
| Demo.Tests | `TestAIBehavior` | An AI behavior that always returns the same action and counts its calls. |
| Demo.Tests | `TestWorldBuilder` | Demo's own world builder (same idea as the GameRules one), plus helpers that register every Demo item type and enchantment in `WorldProperties`. |
| Demo.Tests | `TestCharacters`, `TestCreature`, `TestManaPotion`, `TestUsableOnSelfItem`, `TestUsableOnTileItem` | Factories for Demo characters (hero, citizens, bandits, blacksmith) and small doubles for the Demo usable-item bases. |
| GameRules.Tests | `TestRecipe`, `TestCraftingItems.cs`, `TestProviders.cs` | A configurable recipe, ingredients of a group, and providers of each kind (item, ability, expiring inhabitant). |
| Application.Tests | `CraftingFixtures` | Gives a character items of crafting. |

### Headless SadConsole (UI tests)

The Application screens, states and presenters create SadConsole surfaces, which normally need the MonoGame window. `ConsoleRoguelike.Application.Tests/Fixtures/Headless/` provides a host that runs without one:

| Fixture | Purpose |
|---|---|
| `HeadlessGameHost` | A `GameHost` without window or graphics device. It loads the game's real font (`Fonts/DefaultFont.font`; only the PNG size is read), renders nothing (`TestRenderer`, `TestRenderStep`, `TestTexture`) and reads the keyboard from a `TestKeyboardState`. `GameHost.Instance` is global, so `HeadlessGameHost.Start()` creates a single host for the whole test run. |
| `SadConsoleCollection` / `SadConsoleFixture` | Every test class that creates SadConsole objects is marked `[Collection(SadConsoleCollection.Name)]`. The collection starts the host and runs its tests one at a time, because they share the host and its keyboard. |
| `KeyboardInput.Press(keys)` | Returns a SadConsole `Keyboard` in which the given keys were just pressed, to pass to `ProcessKeyboard`. |
| `KeyboardInput.Hold(time, keys)` | Holds keys on the game's own keyboard (`GameHost.Instance.Keyboard`), with its repeats, and returns it. Without keys it releases them all: do it before the test ends, as the keyboard is shared. |
| `GameLoop.Settle(rootScreen)` | Runs `MainScreen.Update` frames until the engine has processed the pending turns and every event has been presented: it stops at the first frame that starts and ends without presenting anything. A single call is not enough after a change of map, where the engine stops before the rest of the turn. That is when the game accepts keyboard input again (input is ignored while presenting, as in the real game). |
| `TestWorldBuilder` (Application) | A walkable world with a Demo `Hero`. Its default size (200×60) is larger than the map viewport at every zoom level, so the camera follows the hero as in the real game. Use `WithSize` for small maps, which are shown centred, and `WithPlayer` for other players after the hero. |

A typical UI test: build the world, `new RootScreen(new LocalGameSession(world, new NullLogger()))`, `GameLoop.Settle(root)`, send `root.ProcessKeyboard(KeyboardInput.Press(Keys.D))`, `GameLoop.Settle(root)`, then assert on the world, the active screen, the main screen state or the log.

More helpers in the same folder:

| Fixture | Purpose |
|---|---|
| `GameScreens` | `Create(world)` builds the real `RootScreen` (with a `LocalGameSession`) and settles it; `Create(session, role, joinRequests)` does it for any session, role and host's join requests. `Press(root, keys)` presses keys and settles again, `Present(root, eventBag)` presents what already happened in the world as the game loop does, and `LogText(root)` returns what the in-game log shows. |
| `MouseInput` | `Click`, `MoveTo` and `MoveAway` on a surface cell, through SadConsole's own mouse processing, so the screens' `MouseButtonClicked` / `MouseMove` handlers run as in the game. |
| `ScreenText` | `Lines(screen)` / `All(screen)`: the text a screen shows (printed surfaces and visible controls), with borders and map glyphs turned into spaces. Used to assert on labels, prices, log lines, etc. |
| `ListSurfaces` | The header, rows and selector surfaces of a list screen, plus `ClickRow` / `ToggleRow`. |
| `TestListParent`, `TestListColumn`, `TestListFooter` (`Fixtures/`) | A minimal list model (a parent with string children), column and recording footer, to test the list framework without game content. |

Code that reaches `SadConsole.Game.Instance`, the real MonoGame host, can't run headless: Esc-to-exit in `DefaultState`, and Shift+click multi-selection in `ListScreen`.

---

## 4. Progress

Progress follows the tiers in [Architecture.md §8.1](Architecture.md#81-tiers).

| Tier | Status |
|---|---|
| 1 – Pure unit | **Done** |
| 2 – Domain component | **Done** |
| 3 – Engine integration | **Done** |
| 4 – Content/data integrity | **Done** |
| 5 – UI | **Done** |

### Tier 1 – what is covered

| Project | Test classes |
|---|---|
| Shared.Tests | `RngTests`, `PointExtensionsTests`, `IEnumerableExtensionsTests`, and for the logging system `LogSystemTests`, `FileLoggerTests`, `LoggersTests` |
| GameRules.Tests | `ResourceITests`, `ResourceFTests`, `TurnQueueTests`, `TileExtensionsTests`, `AbilityScalingTests`, `TradePriceTests` (`BuyItemsAction`/`SellItemsAction` prices, following the player's bartering from 0 to 100), `StealChanceTests`, `BaseItemTests` (without the excluded throw members), `GoldPouchTests`, `ItemContainerTests`, `ItemConditionAndQualityTests`, `ValueMutatorTests`, `ItemEnchantmentsTests`, `CharacterMutatorsTests`, `AttributeLevelingHandlersTests`, `SkillLevelingHandlersTests`, `CharacterAbilitiesTests`, `EventBagTests`, `EventRecordsTests`, `ActionResultRecordsTests`, `CombatValuesTests`, `WorldPropertiesTests`. Also, from Tier 3: `WorldTests`, `GameEngineTurnOrderTests` |
| Demo.Tests | `MaterialAndFabricTests` (also every item worth more with each better material or fabric), `FoodTiersTests` (categories, values and prices by tier), `TwoHandedWeaponsTests`, `ItemPoolTests` (each pool draws a type that only the test has) |
| Application.Tests | `StringAlignmentTests`, `StringSplitTests`, `ColorExtensionsTests`, `StringParsingTests`, `ItemPresentationUtilsTests`, `ItemSelectionUtilsTests`, `ItemStackTests`, `EnumIdentityProvidersTests`, `TypeIdentityProvidersTests`, `IdentitiesTests`, `JsonConvertersTests` |

### Tier 2 – what is covered

Skill training tests cover the entire level curve and overflow through mastery in `BaseCharacterTests`, per-piece armor and Evasion rewards, individual melee/ranged strike results, value-based trades and theft, spell and wand XP, and related crafting skills. `WorldTests` and `ContinuousTimeTests` exercise Perception from the player's own field of view, including first sightings and repeated visibility. `DemoContentStateTests` checks round trips of XP and discovery history, including restoration of older player state. `GameServerRangedAttackTests` and `GameServerGameTests` verify synchronized XP, saved progress and the initial Perception level-up events. `SkillsScreenTests` and the event presenters' tests verify localized skill progress, mastery, live refresh and level-up messages.

| Project | Test classes |
|---|---|
| GameRules.Tests | `CharacterFactionsTests`, `EnemyFactionsTests` (adding and removing them, hostility that isn't mutual and survives leaving the map), `HostilityTests` (who becomes hostile to whom after an attack, between characters and between factions; self-attacks; what is kept after changing map or teleporting), `BaseCharacterTests` (resources, buffs, attributes, base/bonus skills and their leveling, stats, healing, damage by resistance, death, resource checks, paying action costs, turn states, food), `BaseHumanoidTests` (inventory, gold, bartering, equip/move/unequip, two-handed weapons, resistances from armor, melee/ranged attacks and costs, dropping items on death), `PlayerCharacterTests` (food, death with its headstone and kept items, resurrection), `BaseEquipmentTests`, one class per action (`WalkActionTests`, `PassActionTests`, `MeleeAttackActionTests`, `ItemHandlingActionsTests` for drop/loot/equip/unequip, `TradeActionsTests`, `StealItemsActionTests` (the items leaving their owner are unequipped), `UseItemActionsTests`, `CastAbilityActionsTests`, `ExecuteConversationChoiceActionTests`, `ResurrectActionTests` including the 5-turn ritual through the engine), `DialogTests`, `CharacterBlueprintsTests` (also two-handed weapons and the stock, never equipped), `ItemBlueprintsTests`, `SkillRequirementTests` |
| Demo.Tests | Items: `BaseMeleeWeaponTests`, `BaseRangedWeaponTests`, `ArmorTests`, `BaseJewelryTests`, `BaseFoodTests`, `BaseBerryTests`, `BaseManaPotionTests`, `BaseMagicWandTests`, `UsableItemCooldownTests`, `DemoEnchantmentsTests`, `MaterialAndFabricItemBlueprintTests`, `PoolItemBlueprintTests`. The creation shop: `StarterCharactersTests` (quantities, jewelry, and the same shop for the same seed). Abilities: `SparkAbilityTests`, `RottingFeastAbilityTests`, `MysticAugmentAbilityTests`, `BerrycraftAbilityTests`. Others: `DealDamageOnHitEffectTests`, `BanditTests`, `CharactersTests`, the AI: `CharacterAITests`, `CharacterDetectorTests`, `AttackBehaviorTests`, `FleeBehaviorTests`, `RoamBehaviorTests`, `HuntBehaviorTests`, `StrollBehaviorTests`, `ReturnToPostBehaviorTests`, `WanderBehaviorTests` and `WalkingDistancesTests` (each one alone, with a fixed seed when it is random), `AnimalsTests` (stats, attacks and meat of the wolf, the giant rat and the bunny), `AnimalsBehaviorTests` (who they attack or run from and at which distance, and a forest of wolves and bunnies playing 200 rounds), `CityDefenseTests` (the guard, and how the blacksmith and the citizens react when they are attacked), `CityPeopleTests` (every kind of guard hunting and keeping off transitions, sentries and their posts, citizens and their homes), `CharacterFactionsTests` (the factions and enemy factions of each character, hostility from Spark, melee and on-hit effects), `HumanoidBlueprintsTests`, `TradersTests` (toughness, capacity, what each buys, what it wears, refusing service, conversations), `TraderBlueprintsTests` (every stock's counts, ranges, rarities and odds over many traders, and a new item entering the stock of its trader), `BlacksmithConversationTests`, `GuardConversationTests`, `TownCrierConversationTests` (every person and the castle reached, the ways back, no page of the game with more than 6 choices or leading back to itself through static lists), `TownCrierTests` (running away in silence, coming back, sparse announcements over 3,000 rounds, its state), `AnnounceBehaviorTests` (every rule of the announcements), `WaitWhileHostileBehaviorTests`, `ReadSignpostActionTests`, `BankActionsTests`, `RestActionTests`, `AnnounceActionTests`, `SignpostTests`, `MapBoardTests`, `BankVaultTests`, `DemoEventRecordsTests`. Several tests run end to end through the real actions (eating, zapping a wand, casting, on-hit effects, equipping enchanted armor). |

Not covered on purpose:
- Lines that cannot be reached today: the `UnableToEquipItemResult` branch of `EquipItemAction` (`CanEquip` always returns true), the `InvalidTargetResult` branch of `StealItemsAction` (every `Stealable` is a `TileInhabitant`), and the final lookup in `CharacterAbilities.GetAbility` (behaviour confirmed in Architecture.md §9.2, #4).
- Demo's `ItemGenerator` (a thin random wrapper used only for the hero's starting kit) and `ConversationPages` / `ConversationChoices` (string constants only).
- The empty cells (−1) of a level becoming `VoidFloor` in `MapLoader`: Lindernix has none, and it only loads embedded levels.
- `WorldGenerator` and `MapLoader`: they load embedded resources and scan assemblies, so they belong to Tier 4.
- `TileMap`, `TileMapPathfinder` and most of `GameEngine`: covered in Tier 3.

### Tier 3 – what is covered

| Project | Test classes |
|---|---|
| GameRules.Tests | `TimeSystemsTests` (every mode has its own system, which keeps no state), `TurnBasedTimeTests` (who can act and who is awaited, also with everyone dead and the queue empty, whether `Next` played anything, a tick doing nothing), `TurnProcessorTests` (starting once, valid and invalid actions of players and NPCs, ending a turn or handing over the one of who died) |
| GameRules.Tests | `ContinuousTimeTests` (one action and one ended turn for each, players first, invalid and stale actions, travelling, deaths and resurrection), `TimeModeSwitchTests` (switching at each point of a round without repeating, skipping or moving NPCs, and discarding what was queued), `TimeSystemsRandomGamesTests` (seeded random games mixing both systems), `OutdatedActionsTests` (counterparts, items and targets that changed before the action), `LandingTests` (companions away from exits) |
| Demo.Tests | `GeneratedPartyTests` (players contiguous in a generated world's queue, and 8 players landing away from exits through its entrances and along its borders), `ConversationChoicesWorldTests` (no choice changes the world) |
| GameRules.Tests | `TileMapTests` (tiles and bounds, adding/moving/removing inhabitants, item containers and their events, random adjacent/random matching tiles, and pathfinding: shortest orthogonal paths, walls and occupied tiles, occupied destination, unreachable targets, map borders, non-square maps, the limited search area, long routes; tile visibility and known inhabitants), `TileMapFieldOfViewTests` (rooms, pillars, doors, range, map borders, blocking inhabitants, and symmetry on random maps), `GameEngineTests` (waiting for the player, performing and paying for queued actions, actions that consume the turn ending it and the others keeping it, one step per turn, a character killed by its own action not ending its turn, invalid actions and missing resources reported through `OnInvalidActionResult` without ending the turn, NPCs with an invalid action skipping their turn with a logged warning instead of freezing the game, crowded maps giving the turn back, one round per call without players, food over many rounds, killed characters leaving the turn order), plus `MapTransitionsTests` (walking into a transition, turn order on the new map, coming back, occupied arrival tile, teleports within the same map, walking out through a connected border), `GameEngineTurnOrderTests`, `WorldTests`, `MultiplePlayersTests` (several players: turns, shared vision, dead players, the party changing map together and leaving headstones behind, game over, which player an invalid action came from) and the `TurnQueueTests` (including inserting a character after another one) |
| Demo.Tests | `BanditTurnsTests`: a Bandit playing whole turns through the real engine (chasing the hero over several turns and attacking when adjacent, walking around walls, roaming when the hero is out of sight, forgetting it when it leaves the map), `LindernixTests` (the places of the city's people on the real map, 500 rounds in peace without anyone getting in the way or into shops, and a wanted player found wherever it hides), `GeneratedMapsTests`: bandits and citizens playing 200 rounds on a generated forest, cavern and castle without any invalid action |

### Tier 4 – what is covered

| Project | Test classes |
|---|---|
| Demo.Tests | `WorldGeneratorTests` (the real world: the hero, its 500 gold and starting kit, several heroes next to each other, the Lindernix map, the generated maps and every transition taken back and forth, the turn order, and every Demo ability, enchantment, item type and humanoid blueprint registered), `MapLoaderTests` (the embedded Lindernix level with the real blueprints: size, known tiles only, the seven traders behind their counters, each in its own building, the furniture of the inn and the bank, the board, the vault and the crier, the 13 signposts in their places, every inhabitant on a walkable tile, away from doors and reachable from the hero's start, as is every free tile, fixed vs. generated ids), `MapGeneratorsTests` and one class per procedural generator (many seeds and several sizes: closed and fully connected maps, same seed same map, passage widths, rooms and doors, tree density), `OverworldGeneratorTests` (the 3×3 grid, its connected and closed borders, one cavern per forest), `MapPopulatorTests` (how many NPCs each map gets, where they can be, the posts and homes, and names of their gender), `TransitionPlacerTests` (exits that don't split the map, far from each other), `DemoContentTests` (every item has the constructor its blueprint uses and keeps its id/condition/quality, every equipment has a body part and an applicable enchantment at every rarity and accepts every enchantment that claims to apply, abilities/enchantments/blueprints have the constructors `WorldGenerator` and `MapLoader` use, and every humanoid blueprint creates a valid humanoid 200 times in a row) |
| Application.Tests | `GameIdentitiesTests` (the real identity JSON loads, every enum value and every concrete Demo item, ability, on-hit effect, enchantment, inhabitant and conversation page/choice has an identity, glyphs within the font, only water animated, the misc identities with their name and description, and the turn as the yellow lightning), `IdentityTemplatesTests` (every real template renders with a real element and leaves no `{$argument}`, including the whole Blacksmith conversation), `ItemIdentityTests` (full item names with enchantment, material, rarity colour and category symbol), `ConversationTextsTests`, `DescriptorTests` and the concrete descriptor tests (`AbilityCastDescriptorsTests`, `ItemDescriptorsTests`, `DealDamageOnHitEffectDescriptorTests`), `CharacterMutatorExtensionsTests`, `PlayerIdentityProviderTests` (the slot colours, the away marker, the player glyph in sight and explored, slots), `EventPresentersTests` (every presenter targets a concrete event and can be created the way the engine does it, one presenter per event, unique event names across modules) |
| Application.Tests | `LanguageFilesTests` (for every language: each key of the identities and the code has a text, no text is unused, the same texts and values as in English, and every character can be drawn by the font), `TextLimitsTests` (every text can be written, and with long values fits where it is shown; a text with a new place or argument is added there; every announcement in a line of the log), `ItemNamesTests` (the 658 names that items can have in Spanish: genders, articles, the details panel, and the lists shortening only the names longer than their cell), `LanguageTextsTests`, `GameTextsTests`, `GlyphEncoderTests`, `ErrorTextsTests` (every error of the saves and the character choice, the closures, the ports and the action results) |

Not covered on purpose:
- `EventPresentationEngine` itself, which needs a real `RootScreen` (SadConsole). That belongs to Tier 5.
- `GameIdentities` load-failure paths (missing resource, unknown type name), which can't be triggered without changing the embedded data.
- Demo's `ItemGenerator` (only the hero's starting kit, checked through `WorldGeneratorTests`).

### Tier 5 – what is covered

All in Application.Tests, using the headless SadConsole host (§3). Every UI test class is in the `SadConsole` collection.

| Area | Test classes |
|---|---|
| Application flow | `ApplicationScreenTests` (with real servers: the start menu and its keys, a single-player game and cancelling it, leaving it with a confirmation, wrong names and ports, a port in use, the host's lobby, leaving the lobby, nobody listening, a guest waiting for the host and rejected, cancelling while waiting, banning and unbanning in the lobby, a host and a guest getting ready and playing until the host ends the game, a guest leaving and the host seeing it away; with a saves folder: the empty load list, a single-player game saved and loaded back, a save name already used, a hosted save loaded into the lobby where strangers are rejected, a save from another build loaded, saves that can't be read or restored, clicking a menu's text field keeping its keys, leaving a game disposing its screens, a new game started once; on a UDP port of the tests' own: the hosted game found in the join screen and joined by choosing it, a game being played announced as such, searching only while the join screen is shown; on a dedicated server, whoever leads the lobby gets the Start button, also after the leader leaves) |
| Composition and game loop | `RootScreenTests` (screen navigation, the save screen keeping Enter and Esc after its name field is clicked, the main screen keeping the keys after a map click, screen events turned into hero actions, invalid actions in the log, actions refused outside the turn, players leaving and coming back in the log, the session's disconnection and world replacement as signals and detaching from it, the game over with other players, the pause menu, closing the loot, buy and inventory screens when their subject is gone, shops closing and not opening when the party is wanted, a used potion that can't be used again and targeting kept across updates through a real single-player server, the host's join requests panel, targeting and conversations ending on death and travel, stealing from an ally closing on travel, held keys ignored after the world closes something or takes the hero along, the game saying it waits, the game over without NPCs), `MainScreenTests` (the engine runs only when nothing is being presented, input ignored while presenting, state switching), `MarginContainerTests` |
| Continuous time | `ContinuousTimeTests` (Tab and the button, the panel and the log, input during ticks, dialogs, cancelled steps, the still mouse and clicks on who just stepped in, zooming), `TravellingTests` (every row of the plan's §4.4 in both modes), `ContinuousTimeGamesTests` (5 random games through a server, a client and the screens, with updates in bursts) |
| Sessions | `LocalGameSessionTests` (the hero is the world's only player and worlds with several are rejected, submitted actions are performed on the next update, the update stops when the hero must act, invalid actions are reported), `NetworkGameSessionTests` (with a single-player server: the client's world and hero, actions performed by the server, refused while another waits, invalid ones reported with the action sent, the lost connection reported once, disposing), `OnlineGameTests` (single player, the session's lifetime, hosting on a free port, a port in use, a guest accepted, rejected or banned by the host over TCP, nobody listening, the host leaving and the guest leaving, a single-player game saved and loaded, a hosted save loaded as a hosted game, saving refused in the lobby and for a guest, the host announcing its game, hosting when the discovery port is taken, compatible announcements). These create no SadConsole objects, so they aren't in the `SadConsole` collection. |
| Menus | `MenuInputTests`, `PauseMenuScreenTests` (options by role, resuming, leaving with or without confirmation, saving only for whoever runs the server), `JoinRequestsScreenTests` (requests with name and address, F1/F2/F3 on the first one), `SaveAndLoadScreensTests` (save names, the list of saves, selecting and loading with the port), `JoinScreenTests` (the games found, choosing one fills its address and port, the choice kept while the list changes, joining with the fields, and the games named after their player), `LanguageSettingTests` (changing the language with the key and the button, the menus created again, the choice kept in the settings, and settings that can't be read or written) |
| Main screen parts | `MapScreenTests` (the camera follows the hero and clamps to the borders, water animated only in sight, zoom levels, fog of war, arrows of the connected borders, screen/world positions, mirror of inhabitants and item piles, players in their slot colours, the away marker), `LogScreenTests`, `InhabitantInfoScreenTests` (also whose turn it is, and away and dead players) |
| States | `DefaultStateTests` (every key binding; outside the hero's turn the actions are refused and the other keys work; Esc opens the pause menu; only the zoom and Esc while the hero is dead), `TargetingStatesTests` (look-at, stealing, attacking, tile-target ability and item states, Esc cancelling each one), `DialogStateServicesTests` (resting, the stash, the crier's pages and his refusal), `DialogStateTests` (also Bye and Trade outside the turn, other choices refused then, the page of the server's copy of the dialog, closing when the speaker is left behind, and not following another player's or another speaker's choices) |
| Commands | `CommandsTests` (the `WalkCommand` decision table, with the board, the vault and the crier, pass, pick up one item vs. open the loot screen) |
| Event presentation | `EventPresentationEngineTests` (queue, skipping events without presenter, chaining, presenter lifecycle), `Presenters/EventPresentersTests` (each presenter's log message or map update), `Presenters/OtherPlayersEventPresentersTests` (another player's actions aren't told as the hero's) |
| Lists | `ItemColumnsTests` (plurals of the stacks, weights written as the language does), `ListScreenTests` (rows, selection and clearing it when filled again, expand/collapse including the fixed child order, scrolling, footers), `ListDetailsWriterUtilsTests` (including the cost line, with the turn's symbol first), `ColoredLabelTests` |
| Screens | `StashScreensTests` (both ways, the amounts of gold, following another player's changes, closing when wanted), `MapBoardScreenTests` (the whole city drawn and numbered, the fog untouched), `InventoryScreenTests`, `InventoryAbilityItemTargetScreenTests`, `LootScreenTests`, `BuyScreenTests`, `SellScreenTests`, `StealingScreenTests`, `SkillsScreenTests`, `DialogScreenTests`, `CharacterPortraitScreenTests`, `GameOverScreenTests`. They cover key presses that queue the right hero action, the columns, details panels and footers, and for the screens with items, that what is gone can't be acted on: after opening them again, after the world changes, and while its events are presented. The shop and stealing tests also check that what a trader wears isn't listed, and the sell screen that only what the buyer trades is. `InventoryScreenTests` also has every row of the [E] and [Shift+E] table, for hands, fingers, items of one slot and two-handed weapons, with the text of each key. |

Not covered:
- `Program` (startup, exiting, closing the game on exit).
- The `Game.Instance` paths (Esc-to-exit on the game over screen, Shift+click multi-selection; §3).
- The new single-player game after a game over: the server's world can't be made to lose every player from a test. The server going back to the lobby is covered in `GameServerLobbyTests`/`GameServerGameTests`.
- Typing into the menus' text fields (the tests set the text). It was tried in the real game, as below.

The real game was also tried with two hidden-window processes on `127.0.0.1` (the method in `CLAUDE.md`), driven only by key presses: the host types its name and hosts, the guest types its name and joins, waits for the host, is accepted with F1 and gets ready with R, the host starts the game, both walk and pass in turn, the guest leaves from the pause menu, the host sees it away with its marker and keeps playing while the guest's turns pass, and ends the game with a confirmation. Also: the host ending the game while the guest plays (the guest is back in the start menu with "The host left"), and a single-player game from the start menu. For phase 7, a single-player game was saved from the pause menu with a typed name, left, and loaded back from the Load game list, with the hero where it was saved; and saved twice in a row, the second time with the name field's surface focused as a mouse click leaves it. Every run also had to end its process: leaving a game and starting another, then closing, used to hang it. For phase 8, the guest joined by choosing the host's game in the join screen's list, found through the real discovery port, instead of writing the address. For localization, a host in Spanish and a guest in English found each other, got ready, attacked each other and were told when the host left, each in their own language.
- Unused code: `SkillsListScreen.CreateItemStacks`, `DialogScreen.OnCurrentPageChanged`.
- `RootScreen.OnInventoryItemTargetScreenUsingItem`, part of the excluded item-on-item usage feature (Architecture.md §10).
- A few branches that can't be reached (`DialogState`'s null-conversation and non-trader cases, `UseAbilityOnItemFooter`'s non-`CharacterAbility` case) and some colour branches in `ConditionColumn`, `QualityColumn` and `ColoredLabel`.

### Captured states and serialization – what is covered

| Project | Test classes |
|---|---|
| GameRules.Tests | `StateValuesTests` (the captured form of every kind of value and how it is restored, also from the looser values of a text format; the errors), `StateCaptureAndRestoreTests` (following references, capturing each entity once, creation order of constructor references, cycles, unknown references, non-restorable types, maps with their tiles, inhabitants, piles, transitions, borders and visibility), `TileMapAndTurnQueueStateTests` |
| Demo.Tests | `DemoContentStateTests` (every Demo item, every enchanted equipment, every character in a changed state, humanoids with equipment, dead players, the signpost and the headstone round-trip, and keep behaving the same), `WorldStateTests` (the real generated world round-trips, before and after playing; it keeps the turn, the round, positions, piles, visibility, faction hostility and headstones, and can be played after restoring) |
| Multiplayer.Tests | `GameServerDedicatedTests` (the default limits, the next player leading the lobby when the host leaves it and starting the game, the game going on without the host with its turns passed, a game with nobody connected waiting until someone comes back, a connected leader after the game, a dead player coming back to an empty game not resuming it) |
| Multiplayer.Tests | `SaveGameFolderTests` (valid and invalid names, a new file listed with its information, newest first, files that aren't saves, names already used ignoring case, the same world read back and played, the whole city with its posts, homes, stash and last announcement, a save from another build loaded and one from another protocol version refused, broken files and worlds that aren't one), `GameServerSavedGameTests` (only the save's players join, each gets its character and the others are away, the saved world, away characters passing, an absent player joining later with the host's approval, a new world after everyone dies, waiting for the living who are away, starting refused without a living character, loading during a game refused) |
| Multiplayer.Tests | `GameServerContinuousTimeTests` (with a manual clock: ticks, replaced and late actions, switches, travel and what was explored, waiting, pausing, dropped and failed ticks, saving in each mode, clients that stop reading or fall behind), `IntervalTickClockTests` |
| Networking.Tests | `OutgoingQueueTests` (order, not waiting for who doesn't read, the limit and the timeout) |
| Multiplayer.Tests | `GameServerLobbyTests` (host, approvals, names in use, a full lobby, starting the game, leaving, the host leaving, new names after the start), `GameServerGameTests` (the start, turns, events made of each client's objects, update size, rejected actions, 60 random turns of three players with every client's whole world compared with the server's after each one, new items, death and resurrection, the party travelling and the turn going on after it, alone and with another player, a corrupted copy repaired by a snapshot, disconnected players passing their turns, the whole generated city with its traders' stocks and stories, and its stash shared by two players, the turn always given back with 60 NPCs, reconnecting by name, everyone dead back to the lobby), `CapturedValuesTests` (equality, diffs by path, applying them, the hash ignoring order), `NetworkIdsTests`, `GameTypeNamesTests`, `WorldJsonTests` (the real world through JSON and GZip, the compact forms, canonical JSON being the serializer's with sorted keys for a world with every item, and the size of a full snapshot of an 8-player world), `MessageJsonTests` (every concrete action and event of GameRules and Demo sent by a server and received by a client that restored the server's snapshot: same message, with the client's own entities; compact messages; references without network id) |

### Crafting – what is covered

| Project | Test classes |
|---|---|
| GameRules.Tests | `CraftingPlannerTests` (amounts, groups, one type, the choice, equipped items), `CraftingSourcesTests` (the 8 tiles, the order of providers, mana besides what is unpaid), `CraftingQualityTests`, `CraftingRecipesTests`, `CraftActionTests`, `PlayerCharacterRecipesTests`, `ExpiringInhabitantsTests` (round 300 and not before in both modes, and on arrival) |
| Demo.Tests | `CraftingContentTests` (every recipe can be built, learned and crafted, without overlapping requirements), `DemoRecipesTests`, `CraftingItemsTests`, `CampfireTests`, `SparkAbilityCraftingTests`, `CraftingWorldTests` (stations within reach, the inn's fire and water, what is on the floor) |
| Application.Tests | `CraftingScreenTests` (keys, filters, details, one craft per press, refresh, every recipe's details fitting the panel in both languages), `CraftingInOtherScreensTests`, `CraftingIdentitiesTests`, `CraftingDescriptorsTests` |
| Multiplayer.Tests | `GameServerCraftingTests` (crafting, reading, a stolen ingredient, a campfire lit, put out and expired, in both modes, with saves) |

The real game was also played with the window hidden and shown, from the menus: learning and cooking the stew at the inn, cooking in a forest with a campfire, a torch and Spark, forging, saving and loading.

### Networking – what is covered

| Project | Test classes |
|---|---|
| Networking.Tests | `MessageFramingTests` (frame layout, several frames, one-byte reads, streams ending inside a frame, lengths beyond the limit or negative), `InMemoryTransportTests` (both directions, waiting reads, ending a stream, disposed and replaced listeners, cancelled accepts), `TcpTransportTests` (real TCP on 127.0.0.1 on a free port), `JsonMessageSerializerTests` (every protocol message, the envelope, registration, invalid input as protocol errors, `$type` ignored), `ConnectionTests` (order, concurrent sends, heartbeat keeping a quiet connection open, Ping/Pong, time-out, closing with a reason, lost connections, oversized and malformed frames, closing once, a failing handler), `NetworkServerTests` (approval and rejection for every reason, a client leaving while waiting for approval, messages both ways, messages around `PeerJoined`, leaving, stopping, several clients, duplicate player ids, clients that don't say hello or say something else, nobody listening, over TCP, over the splitting transport), `LanDiscoveryTests` (real UDP on 127.0.0.1: a responder found with its announcement and address, the announcement as the game is when asked, several games by name, games that stop answering forgotten, answering only searches, ignoring answers that aren't games, one game answering from two addresses listed once with its network address, the search targets), `ReceiveLimitsTests` (messages beyond the received size, sends not limited by it, too many messages a second, bursts of twice the rate, no limits), `PendingConnectionsTests` (connections beyond the pending limits in total and per address closed until a place is free, clients leaving while pending freeing theirs) |

### Dedicated server – what is covered

| Project | Test classes |
|---|---|
| Server.Tests | `ServerOptionsTests` (defaults, every option, wrong arguments, the usage text), `DedicatedServerTests` (free ports on this computer and clients joining over TCP: where it listens, announcing on the local network or not, the first player joining and leading, the console accepting, rejecting and banning with the ban list saved, wrong numbers, accepting everyone not banned, the next player leading when the leader leaves, saving and playing the save again, saving without a game or with a used name, a save that doesn't exist, status, help, unknown commands, stop, players told why when it stops, a game waiting for the living saved and started again only with a living character) |

The real server was also run from its executable with commands piped to its console, and a hidden-window game joined it by address, led its lobby, started the game, walked and left, while the server reported each step and saved the game.

### Test counts

From before continuous time: to be updated from the next full run.

| Project | Passed | Skipped (open defects) |
|---|---|---|
| Shared.Tests | 68 | 0 |
| GameRules.Tests | 903 | 0 |
| Demo.Tests | 1568 | 0 |
| Application.Tests | 1572 | 0 |
| Multiplayer.Tests | 159 | 0 |
| Networking.Tests | 89 | 0 |
| Server.Tests | 24 | 0 |

### Coverage after Tier 5

Line coverage per module, with the §10 exclusions applied:

| Module | Covered lines | Coverage |
|---|---|---|
| Shared | 126 / 127 | 99.2% |
| GameRules | 1916 / 1938 | 98.9% |
| Application | 4373 / 4460 | 98.0% |
| Demo | 1704 / 1711 | 99.6% |

Every module is now at or close to full coverage. What remains is mostly code that can't be reached (listed in Tiers 2 and 5), the `Game.Instance` paths, unused code, and lines behind the open defects in Architecture.md §9.4. The excluded throw members of `BaseItem` and `GoldPouch` sit in otherwise tested files, so they still count against GameRules until they are marked `[ExcludeFromCodeCoverage]`.
