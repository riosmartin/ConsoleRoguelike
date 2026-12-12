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

`tests/coverlet.runsettings` limits coverage to the four production assemblies and excludes the files listed in [Architecture.md §10](Architecture.md#10-excluded-from-testing).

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
- **One kind of double per fixture file, named after what it contains.** For example `TestBuffs.cs` holds the test buffs, `TestTradeStands.cs` the test trade stands, `TestWeapons.cs` the test weapons. A single-class file is named after its class (`TestCreature.cs`). Don't add a class to a file whose name describes something else, and don't create catch-all files such as `TestDoubles.cs`.
- **Behaviour confirmed as intended** (Architecture.md §9.2) is pinned by tests as it is.
- **Defects found while testing** get a test describing the *correct* behaviour. While the defect is still open, mark the test `[Fact(Skip = "Known defect (docs/Architecture.md §9.4): ...")]`, and remove the `Skip` when the defect is fixed. Open defects and their skipped tests are listed in Architecture.md §9.4; fixed ones are in §9.3.
- **Every fix is checked against the old code**: the new tests must fail when the fix is reverted, while the existing tests of the surrounding behaviour must pass both before and after (no regressions).
- **Randomness** cannot be seeded yet (Architecture.md §7.1), except in the map generators, which receive their `Random`. Other random code is tested with range assertions, "eventually returns every value" loops, or statistical tolerances wide enough to never fail in practice.
- **Content/data integrity tests** that check every type of a kind at once (not one production class) live in a `Content/` folder, e.g. `ConsoleRoguelike.Demo.Tests/Content/DemoContentTests.cs`.
- **Don't give `TileMap`s to assertions that print their values** (`Assert.All`, `Assert.Equal` with collections of maps...). The maps of the world are connected in circles, and xUnit crashes the whole run when it has to print one. Use a loop, or compare something taken from the map.
- **Excluded code** (Architecture.md §10) has no tests. Whole files are excluded from coverage in `tests/coverlet.runsettings` (`ExcludeByFile`). When only one member of an otherwise tested file is excluded, mark that member with `[ExcludeFromCodeCoverage(Justification = "...")]` (from `System.Diagnostics.CodeAnalysis`) and point the justification to Architecture.md §10.

### Shared fixtures

| Project | Fixture | Purpose |
|---|---|---|
| GameRules.Tests | `TestCreature` | Minimal `Creature` used to exercise `BaseCharacter` logic (resources, stats, attributes, skills). Its `ActionProvider` decides what it does on its turn (no action by default), `GetActionCalls` counts how many turns it has played, `WalkCost` sets its walking cost and `DiesAtTheEndOfItsTurn` kills it when its turn ends. |
| GameRules.Tests | `TestPlayer` | Minimal `PlayerCharacter`: it only acts when an action is queued with `SetNextAction`, so `GameEngine.Next` stops on its turn. |
| GameRules.Tests | `TestHumanoid` | Minimal `BaseHumanoid`, also usable as `Trader`, `Stealable` and `TileInhabitant`. |
| GameRules.Tests | `TestItems.Create(...)` | Builds a `BaseItem` with the given value, condition, quality, weight, category and rarity. |
| GameRules.Tests | `TestItemEnchantment` | Configurable enchantment (rarity, applicability) that records what it was applied to. |
| GameRules.Tests | `TestConversationChoice`, `TestAbility`, `OtherTestAbility`, `TestEvent` | Minimal implementations of GameRules interfaces and records. |
| GameRules.Tests | `CharacterSnapshot` | Captures every stat and resource maximum of a character, to assert exactly which ones changed. |
| GameRules.Tests | `TestValues` + `RecordConstructorAssertions` | Generic checks that every event / action result record exposes its constructor arguments and null-guards its reference arguments. New records are picked up automatically. |
| Application.Tests | `TestItems`, `OtherTestItem`, `TestAbility`, `TestOnHitEffect`, `TestItemEnchantment`, conversation choice/page doubles | Inputs for the identity providers and inventory utilities. |
| GameRules.Tests | `RecordingLogger` (`TestLoggers.cs`) | Keeps every logged message in memory, to assert what the engine logged. |
| Application.Tests | `DemoAssemblyLoader` | A `[ModuleInitializer]` that loads the Demo assembly before any test runs, so `GameIdentities.Instance` can resolve Demo types (Architecture.md §7.2). |
| Application.Tests | `DemoTypes`, `DemoItemFactory` | Every concrete Demo type of a given kind (items, abilities, inhabitants, conversation pages/choices...), and real Demo items built through their blueprint constructor. |
| Demo.Tests | `MapAnalysis` | Measures generated maps: connected regions, walking distances, passage widths, tile counts. |
| Application.Tests | `TestCharacterMutators` | A mutator kind the presentation doesn't know, to test the unknown-mutator error. |
| Shared.Tests | `TemporaryDirectory` | A unique temp folder for tests that write files, deleted when disposed. |
| GameRules.Tests | `TestWorldBuilder` | Builds a small `World` on walkable stone floor: size, inhabitants and their positions (queued for turns in the order added), special tiles, item types and enchantments. |
| GameRules.Tests | `TestEquipment`, `TestArmor`, `TestMeleeWeapon`, `TestRangedWeapon`, `TestOnHitEffect` | Equipment doubles with fixed damage, SP cost and resistances; the on-hit effect records each application. |
| GameRules.Tests | `TestUsableOnSelfItem`, `TestUsableOnTileItem`, `TestUsableOnItemItem`, `TestSelfTargetAbility`, `TestTileTargetAbility`, `TestItemTargetAbility` | Usable items and abilities that record their calls and return a configurable validation result. |
| GameRules.Tests | `BlueprintHumanoid`, `BlueprintCreature`, `ConcreteBlueprintItem` (+ abstract base and sibling) (`TestBlueprintTypes.cs`) | Types with the constructor shapes that blueprints create by reflection. |
| GameRules.Tests | `TestHumanoidBlueprint`, `FixedItemBlueprint` (`TestBlueprints.cs`) | A concrete humanoid blueprint, and an item blueprint that always builds a given item. |
| GameRules.Tests | `TestBuff`, `OtherTestBuff` (`TestBuffs.cs`) | Concrete buffs. |
| GameRules.Tests | `StaticInhabitant`, `VisionBlockingInhabitant` (`TestInhabitants.cs`) | Inhabitants that aren't characters, see-through and opaque. |
| GameRules.Tests | `TestTradeStand` (`TestTradeStands.cs`) | Concrete trade stand owned by a given trader. |
| Demo.Tests | `TestAIBehavior` | An AI behavior that always returns the same action and counts its calls. |
| Demo.Tests | `TestWorldBuilder` | Demo's own world builder (same idea as the GameRules one), plus helpers that register every Demo item type and enchantment in `WorldProperties`. |
| Demo.Tests | `TestCharacters`, `TestCreature`, `TestManaPotion`, `TestUsableOnSelfItem`, `TestUsableOnTileItem` | Factories for Demo characters (hero, citizens, bandits, blacksmith) and small doubles for the Demo usable-item bases. |

### Headless SadConsole (UI tests)

The Application screens, states and presenters create SadConsole surfaces, which normally need the MonoGame window. `ConsoleRoguelike.Application.Tests/Fixtures/Headless/` provides a host that runs without one:

| Fixture | Purpose |
|---|---|
| `HeadlessGameHost` | A `GameHost` without window or graphics device. It loads the game's real font (`Fonts/DefaultFont.font`; only the PNG size is read), renders nothing (`TestRenderer`, `TestRenderStep`, `TestTexture`) and reads the keyboard from a `TestKeyboardState`. `GameHost.Instance` is global, so `HeadlessGameHost.Start()` creates a single host for the whole test run. |
| `SadConsoleCollection` / `SadConsoleFixture` | Every test class that creates SadConsole objects is marked `[Collection(SadConsoleCollection.Name)]`. The collection starts the host and runs its tests one at a time, because they share the host and its keyboard. |
| `KeyboardInput.Press(keys)` | Returns a SadConsole `Keyboard` in which the given keys were just pressed, to pass to `ProcessKeyboard`. |
| `GameLoop.Settle(rootScreen)` | Runs `MainScreen.Update` frames until the engine has processed the pending turns and every event has been presented. That is when the game accepts keyboard input again (input is ignored while presenting, as in the real game). |
| `TestWorldBuilder` (Application) | A walkable world with a Demo `Hero`. Its default size (200×60) is larger than the map viewport at every zoom level, so the camera follows the hero as in the real game. Use `WithSize` for small maps, which are shown centred. |

A typical UI test: build the world, `new RootScreen(world, new NullLogger())`, `GameLoop.Settle(root)`, send `root.ProcessKeyboard(KeyboardInput.Press(Keys.D))`, `GameLoop.Settle(root)`, then assert on the world, the active screen, the main screen state or the log.

More helpers in the same folder:

| Fixture | Purpose |
|---|---|
| `GameScreens` | `Create(world)` builds the real `RootScreen` and settles it, `Press(root, keys)` presses keys and settles again, and `LogText(root)` returns what the in-game log shows. |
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
| GameRules.Tests | `ResourceITests`, `ResourceFTests`, `TurnQueueTests`, `TileExtensionsTests`, `AbilityScalingTests`, `TradePriceTests` (`BuyItemsAction`/`SellItemsAction` prices), `StealChanceTests`, `BaseItemTests` (without the excluded throw members), `GoldPouchTests`, `ItemContainerTests`, `ItemConditionAndQualityTests`, `ValueMutatorTests`, `ItemEnchantmentsTests`, `CharacterMutatorsTests`, `AttributeLevelingHandlersTests`, `SkillLevelingHandlersTests`, `CharacterAbilitiesTests`, `EventBagTests`, `EventRecordsTests`, `ActionResultRecordsTests`, `CombatValuesTests`, `WorldPropertiesTests`. Also, from Tier 3: `WorldTests`, `GameEngineTurnOrderTests` |
| Demo.Tests | `MaterialAndFabricTests` |
| Application.Tests | `StringAlignmentTests`, `StringSplitTests`, `ColorExtensionsTests`, `StringParsingTests`, `ItemPresentationUtilsTests`, `ItemSelectionUtilsTests`, `ItemStackTests`, `EnumIdentityProvidersTests`, `TypeIdentityProvidersTests`, `IdentitiesTests`, `JsonConvertersTests` |

### Tier 2 – what is covered

| Project | Test classes |
|---|---|
| GameRules.Tests | `CharacterFactionsTests`, `HostilityTests` (who becomes hostile to whom after an attack, between characters and between factions; self-attacks; what is kept after changing map or teleporting), `BaseCharacterTests` (resources, buffs, attributes, base/bonus skills and their leveling, stats, healing, damage by resistance, death, resource checks, paying action costs, turn states, food), `BaseHumanoidTests` (inventory, gold, equip/unequip, resistances from armor, melee/ranged attacks and costs, dropping items on death), `PlayerCharacterTests`, `BaseEquipmentTests`, one class per action (`WalkActionTests`, `PassActionTests`, `MeleeAttackActionTests`, `ItemHandlingActionsTests` for drop/loot/equip/unequip, `TradeActionsTests`, `StealItemsActionTests`, `UseItemActionsTests`, `CastAbilityActionsTests`, `ExecuteConversationChoiceActionTests`), `DialogTests`, `CharacterBlueprintsTests`, `ItemBlueprintsTests`, `TradeStandTests`, `SkillRequirementTests` |
| Demo.Tests | Items: `BaseMeleeWeaponTests`, `BaseRangedWeaponTests`, `ArmorTests`, `BaseJewelryTests`, `BaseFoodTests`, `BaseBerryTests`, `BaseManaPotionTests`, `BaseMagicWandTests`, `UsableItemCooldownTests`, `DemoEnchantmentsTests`, `MaterialAndFabricItemBlueprintTests`. Abilities: `SparkAbilityTests`, `RottingFeastAbilityTests`, `MysticAugmentAbilityTests`, `BerrycraftAbilityTests`. Others: `DealDamageOnHitEffectTests`, `BanditTests`, `CharactersTests`, the AI: `CharacterAITests`, `CharacterDetectorTests`, `AttackBehaviorTests`, `FleeBehaviorTests`, `RoamBehaviorTests`, `WanderBehaviorTests` and `WalkingDistancesTests` (each one alone, with a fixed seed when it is random), `AnimalsTests` (stats, attacks and meat of the wolf, the giant rat and the bunny), `AnimalsBehaviorTests` (who they attack or run from and at which distance, and a forest of wolves and bunnies playing 200 rounds), `CityDefenseTests` (the guard, and how the blacksmith and the citizens react when they are attacked), `CharacterFactionsTests` (the factions of each character, hostility from Spark, melee and on-hit effects), `HumanoidBlueprintsTests`, `BlacksmithConversationTests`, `GuardConversationTests`, `ReadSignpostActionTests`, `SignpostTests`, `WeaponRackTests`, `DemoEventRecordsTests`. Several tests run end to end through the real actions (eating, zapping a wand, casting, buying from a weapon rack, on-hit effects, equipping enchanted armor). |

Not covered on purpose:
- Lines that cannot be reached today: the `UnableToEquipItemResult` branch of `EquipItemAction` (`CanEquip` always returns true), the `InvalidTargetResult` branch of `StealItemsAction` (every `Stealable` is a `TileInhabitant`), and the final lookup in `CharacterAbilities.GetAbility` (behaviour confirmed in Architecture.md §9.2, #4).
- Demo's `ItemGenerator` (a thin random wrapper used only for the hero's starting kit) and `ConversationPages` / `ConversationChoices` (string constants only).
- `WorldGenerator` and `MapLoader`: they load embedded resources and scan assemblies, so they belong to Tier 4.
- `TileMap`, `TileMapPathfinder` and most of `GameEngine`: covered in Tier 3.

### Tier 3 – what is covered

| Project | Test classes |
|---|---|
| GameRules.Tests | `TileMapTests` (tiles and bounds, adding/moving/removing inhabitants, item containers and their events, random adjacent/random matching tiles, and pathfinding: shortest orthogonal paths, walls and occupied tiles, occupied destination, unreachable targets, map borders, non-square maps, the limited search area; tile visibility and known inhabitants), `TileMapFieldOfViewTests` (rooms, pillars, doors, range, map borders, blocking inhabitants, and symmetry on random maps), `GameEngineTests` (waiting for the player, performing and paying for queued actions, invalid actions and missing resources reported through `OnInvalidActionResult`, NPCs with an invalid action skipping their turn with a logged warning instead of freezing the game, automatic pass when SP runs out, SP debt carried to the next turn, the 50-turn limit, food over many rounds, killed characters leaving the turn order), plus `MapTransitionsTests` (walking into a transition, turn order on the new map, coming back, occupied arrival tile, teleports within the same map, walking out through a connected border), `GameEngineTurnOrderTests`, `WorldTests` and the `TurnQueueTests` from the earlier fixes |
| Demo.Tests | `BanditTurnsTests`: a Bandit playing whole turns through the real engine (chasing the hero over several turns and attacking when adjacent, walking around walls, roaming when the hero is out of sight, forgetting it when it leaves the map), `GeneratedMapsTests`: bandits and citizens playing 200 rounds on a generated forest, cavern and castle without any invalid action |

### Tier 4 – what is covered

| Project | Test classes |
|---|---|
| Demo.Tests | `WorldGeneratorTests` (the real world: the hero, its 500 gold and starting kit, the Lindernix map, the generated maps and every transition taken back and forth, the turn order, and every Demo ability, enchantment, item type and humanoid blueprint registered), `MapLoaderTests` (the embedded Lindernix level with the real blueprints: size, known tiles only, Rickard and his 7 weapon racks, 4 signposts, every inhabitant on a walkable tile and reachable from the hero's start, fixed vs. generated ids), `MapGeneratorsTests` and one class per procedural generator (many seeds and several sizes: closed and fully connected maps, same seed same map, passage widths, rooms and doors, tree density), `OverworldGeneratorTests` (the 3×3 grid, its connected and closed borders, one cavern per forest), `MapPopulatorTests` (how many NPCs each map gets and where they can be), `TransitionPlacerTests` (exits that don't split the map, far from each other), `DemoContentTests` (every item has the constructor its blueprint uses and keeps its id/condition/quality, every equipment has a body part and an applicable enchantment at every rarity and accepts every enchantment that claims to apply, abilities/enchantments/blueprints/trade stands have the constructors `WorldGenerator` and `MapLoader` use, and every humanoid blueprint creates a valid humanoid 200 times in a row) |
| Application.Tests | `GameIdentitiesTests` (the real identity JSON loads, every enum value and every concrete Demo item, ability, on-hit effect, enchantment, inhabitant and conversation page/choice has an identity, glyphs within the font), `IdentityTemplatesTests` (every real template renders with a real element and leaves no `{token}`, including the whole Blacksmith conversation), `ItemIdentityTests` (full item names with enchantment, material, rarity colour and category symbol), `ConversationTextsTests`, `DescriptorTests` and the concrete descriptor tests (`AbilityCastDescriptorsTests`, `ItemDescriptorsTests`, `DealDamageOnHitEffectDescriptorTests`), `CharacterMutatorExtensionsTests`, `EventPresentersTests` (every presenter targets a concrete event and can be created the way the engine does it, one presenter per event, unique event names across modules) |

Not covered on purpose:
- `EventPresentationEngine` itself, which needs a real `RootScreen` (SadConsole). That belongs to Tier 5.
- `GameIdentities` load-failure paths (missing resource, unknown type name), which can't be triggered without changing the embedded data.
- Demo's `ItemGenerator` (only the hero's starting kit, checked through `WorldGeneratorTests`).

### Tier 5 – what is covered

All in Application.Tests, using the headless SadConsole host (§3). Every UI test class is in the `SadConsole` collection.

| Area | Test classes |
|---|---|
| Composition and game loop | `RootScreenTests` (screen navigation, screen events turned into hero actions, invalid actions in the log), `MainScreenTests` (the engine runs only when nothing is being presented, input ignored while presenting, state switching), `MarginContainerTests` |
| Main screen parts | `MapScreenTests` (the camera follows the hero and clamps to the borders, zoom levels, fog of war, arrows of the connected borders, screen/world positions, mirror of inhabitants and item piles), `LogScreenTests`, `InhabitantInfoScreenTests` |
| States | `DefaultStateTests` (every key binding, only on the hero's turn), `TargetingStatesTests` (look-at, stealing, attacking, tile-target ability and item states), `DialogStateTests` |
| Commands | `CommandsTests` (the `WalkCommand` decision table, pass, pick up one item vs. open the loot screen) |
| Event presentation | `EventPresentationEngineTests` (queue, skipping events without presenter, chaining, presenter lifecycle), `Presenters/EventPresentersTests` (each presenter's log message or map update) |
| Lists | `ListScreenTests` (rows, selection, expand/collapse including the fixed child order, scrolling, footers), `ListDetailsWriterUtilsTests`, `ColoredLabelTests` |
| Screens | `InventoryScreenTests`, `InventoryAbilityItemTargetScreenTests`, `LootScreenTests`, `BuyScreenTests`, `SellScreenTests`, `StealingScreenTests`, `SkillsScreenTests`, `DialogScreenTests`, `CharacterPortraitScreenTests`, `GameOverScreenTests`. They cover key presses that queue the right hero action, the columns, details panels and footers. |

Not covered:
- `Program` (startup and replacing the `RootScreen` on restart).
- The `Game.Instance` paths (Esc-to-exit, Shift+click multi-selection; §3).
- Unused code: `SkillsListScreen.CreateItemStacks`, `DialogScreen.OnCurrentPageChanged`.
- `RootScreen.OnInventoryItemTargetScreenUsingItem`, part of the excluded item-on-item usage feature (Architecture.md §10).
- A few branches that can't be reached (`DialogState`'s null-conversation and non-trader cases, `UseAbilityOnItemFooter`'s non-`CharacterAbility` case) and some colour branches in `ConditionColumn`, `QualityColumn` and `ColoredLabel`.

### Test counts

| Project | Passed | Skipped (open defects) |
|---|---|---|
| Shared.Tests | 68 | 0 |
| GameRules.Tests | 729 | 0 |
| Demo.Tests | 921 | 0 |
| Application.Tests | 934 | 1 |

### Coverage after Tier 5

Line coverage per module, with the §10 exclusions applied:

| Module | Covered lines | Coverage |
|---|---|---|
| Shared | 126 / 127 | 99.2% |
| GameRules | 1916 / 1938 | 98.9% |
| Application | 4373 / 4460 | 98.0% |
| Demo | 1704 / 1711 | 99.6% |

Every module is now at or close to full coverage. What remains is mostly code that can't be reached (listed in Tiers 2 and 5), the `Game.Instance` paths, unused code, and lines behind the open defects in Architecture.md §9.4. The excluded throw members of `BaseItem` and `GoldPouch` sit in otherwise tested files, so they still count against GameRules until they are marked `[ExcludeFromCodeCoverage]`.
