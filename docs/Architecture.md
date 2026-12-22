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
| **ConsoleRoguelike.Application** | Executable | The **front-end**: SadConsole/MonoGame screens, input, presentation of events, identity (glyph/colour) data, the texts in every language (§6.8), and the menus to play alone, host, join and load. | GameRules, Demo, Multiplayer, Networking, Shared, SadConsole, MonoGame, Linguini |
| **ConsoleRoguelike.Networking** | Class library | **Connections with no game knowledge**: transports (TCP, in memory), message framing, JSON messages, the handshake and the heartbeat (§12). | Shared, Newtonsoft.Json |
| **ConsoleRoguelike.Multiplayer** | Class library | The **multiplayer layer** (see [Plans/Multiplayer.md](Plans/Completed/Multiplayer.md)): the game server and client, keeping every client's copy of the world in sync, JSON for captured worlds and messages, save files (§11). No game content and no presentation. | GameRules, Networking, Shared, Newtonsoft.Json |
| **ConsoleRoguelike.Server** | Executable | The **dedicated server**: a console app running a game with no window and no player of its own, for playing online or on a local network (§13). | Multiplayer, Networking, Demo, GameRules, Shared |

```mermaid
graph TD
    App[Application<br/>SadConsole front-end] --> Demo[Demo<br/>content]
    App --> Rules[GameRules<br/>engine]
    App --> Shared
    Demo --> Rules
    Demo --> Shared
    Rules --> Shared
    MP[Multiplayer] --> Rules
    MP --> Net
    MP --> Shared
    Net[Networking] --> Shared
    App --> MP
    Server[Server<br/>dedicated server] --> MP
    Server --> Demo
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
   - Sets the keyboard's `InitialRepeatDelay` to 0.12 s (SadConsole's is 0.8 s), so a held key repeats almost at once and a tap is still one press.
   - Loads the Demo assembly (`typeof(WorldGenerator).Assembly`), which the identities look for among the loaded assemblies (§7.2).
   - Touches `GameIdentities.Instance` so every identity JSON is loaded eagerly.
   - Reads `settings.json` (`GameSettings`), next to `logs` and `saves`, and sets its language in `GameTexts.Instance` before any screen is created (§6.8).
   - Returns an `ApplicationScreen` (§6.1) with the session logger and the `saves` folder, which sits next to `logs` (git ignores it) and holds the save files and the ban list, `bans.json`. Its `OnExitSignal` exits the game.
4. The `ApplicationScreen` shows the start menu. Every game, single player included, goes through a server: choosing one creates an `OnlineGame` (§6.1), and once the world arrives a `RootScreen` with its `NetworkGameSession`. `RootScreen` takes the `GameSession`, creates the `EventPresentationEngine`, `MainScreen` and all secondary screens, and wires their C# events.
5. When the window closes, `Program` disposes the `ApplicationScreen` (up to 5 seconds), which leaves the game being played so the others are told: when hosting, the game ends for them.

### 2.2 Game loop (turn processing)

This is turn-based time. Continuous time, in §2.4, plays the same turns when the clock ticks.

```mermaid
sequenceDiagram
    participant MS as MainScreen.Update
    participant S as GameSession
    participant GE as GameEngine
    participant C as Current Character
    participant EB as EventBag
    participant EPE as EventPresentationEngine
    MS->>EPE: IsPresenting?
    alt not presenting
        MS->>S: Update(eventBag)
        S->>GE: Next(eventBag)
        loop until a player has to act (or one round, without players to wait for)
            GE->>C: StartTurn (if WaitingForTurn)
            loop while PlayingTurn
                GE->>C: GetAction(world)
                Note over C: Hero returns queued action or null → Next() returns
                GE->>GE: HasEnoughResources? Validate?
                GE->>C: PerformAction → pays costs, action.Perform, Pass if it consumes the turn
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

- **Time systems** (`GameRules/Engine/Time/`): `GameEngine` delegates to the `TimeSystem` of `World.TimeMode`. The game plays with `TurnBasedTime`, and what follows is how it plays. `ContinuousTime` has its rules (§4.1), the server's clock moves it (§11.1), new games start in it and the players switch with Tab or the button of the character panel ([plan](Plans/Completed/ContinuousTime.md)). The server and the clients ask the time system who can act and who is waited for, so they don't look at turns themselves (§4.1).
- `GameEngine.Next` (`GameRules/Engine/GameEngine.cs`, played by `TurnBasedTime.Next`) has no limit of turns: it plays as many as it takes. The server calls it once per action, so a limit would leave the game waiting for nobody. **Without a living player on the current map it plays one round and returns**, as there is nobody to wait for (in the game there always is one while the party lives). It **returns as soon as a character's `GetAction` returns `null`**. This is how the engine waits for player input: `PlayerCharacter.GetAction` returns the action stored by `SetNextAction` and clears it.
- **Game over**: when every player is dead (`World.AllPlayersDead`, §4.3). From then on `Next` plays nothing else, whoever's turn it is. While some player lives, the game goes on: a dead player only leaves the turn queue. An NPC that dies because of its own action simply gives way to the next character.
- **Changing map**: `Next` returns right after an action that changes `World.CurrentMap`, so the new map is presented before anyone else acts on it. The step already consumed the traveller's turn, which ends on the next call. No player can send an action meanwhile, so the server makes that call itself (§11.1).
- **One action per turn**: an action whose `ConsumesTurn` is true ends the turn once it is performed (`BaseCharacter.PerformAction` calls `Pass`, unless the action killed the performer, who has no turn left to end). An action that doesn't consume it lets the character choose another one. `PassAction` doesn't consume it but ends the turn itself. Which actions consume it is in §4.4.
- Invalid actions (insufficient resources or failed `Validate`) are not executed. They raise `GameEngine.OnInvalidActionResult`, which the `GameSession` raises again as its own `OnInvalidActionResult` and `RootScreen` forwards to the in-game log. What happens next depends on who acted:
  - **The player** keeps its turn. Its queued action has been consumed, so the engine waits for new input.
  - **An NPC** (any character that is not a `PlayerCharacter`) has its turn skipped (`Pass`), and a warning with the character, the action (type and properties) and the validation result is written to the session log file. Without this, an NPC that kept choosing the same invalid action would be asked forever and freeze the game.
- Player input never calls the engine directly. Screens/commands call `GameSession.SubmitAction(action)` and the next `MainScreen.Update` processes it. `LocalGameSession` queues it with `SetNextAction(action)` on its hero.
- In the game the engine runs on the server (§11.1), single player included. There `NetworkGameSession.Update` is `GameClient.Update`: it applies at most one `StateUpdate` from the server, whose events are presented like the engine's (in continuous time `MainScreen` repeats it in the same frame until it caught up, §2.4), and `SubmitAction` sends the action to the server. The diagram's engine part happens on the server's loop.

### 2.3 Turn state machine

`TurnState` (`GameRules/Characters/TurnState.cs`): `WaitingForTurn → (StartTurn) → PlayingTurn → (Pass / an action that consumes the turn) → EndingTurn → (EndTurn) → WaitingForTurn`.

- `BaseCharacter.StartTurn` only starts playing; it is the place for start-of-turn effects.
- `PlayerCharacter.EndTurn` processes food: if Food is 0 the player loses 1 HP (it isn't an attack) and dies at 0, otherwise every 50th round (`World.CurrentRound % 50 == 0`, 80% slower than the original 10 until continuous time is balanced) food drops by 1. NPCs don't consume food.
- `World.AdvanceTurn` moves the `TurnQueue` and increments `CurrentRound` when the queue wraps around. If the current character was removed during its turn (e.g. it died), the turn goes to the character that followed it.

---

### 2.4 Continuous time

How new games play. A tick is a round of the same turn queue that waits for nobody. The rules know what a tick is, only the server knows when one happens, and the screens only know whether the hero can act.

```mermaid
sequenceDiagram
    participant U as MainScreen
    participant C as GameClient
    participant S as GameServer (one loop)
    participant K as TickClock
    participant E as GameEngine
    U->>C: SubmitAction
    C->>S: SubmitAction (with the version it was chosen on)
    S->>S: SetNextAction, replacing the one before
    K->>S: tick, every 0.1 s at speed 1
    S->>E: Tick
    E->>E: players first: one action each, then the turn ends
    E->>E: the NPCs, then CurrentRound++
    S-->>C: StateUpdate, the same for everyone
    S-->>C: ActionResolved, to who sent one
    U->>C: Update, one update after the other until caught up
```

| # | Topic | How it works | More |
|---|---|---|---|
| 1 | Actions | One queued for each player, the last replaces the one before. Validated when performed. | §4.4 |
| 2 | Switching | Any player, with Tab or the button. To turn-based time, what is queued or on its way is discarded and no NPC moves. | §4.1, §11.1 |
| 3 | Travelling | It interrupts the tick. Everybody travels, the actions left are discarded and what was open closes. | §4.1, §6 |
| 4 | Waiting | No ticks without a living player connected, nor in the pause menu of a single player. | §11.1 |
| 5 | Clients | They apply and present one update at a time, and only verify the newest one when they are behind. | §11.1 |
| 6 | Saves | They keep the mode and the speed, and loading resumes in them. | §11.5 |
| 7 | Speeds | 1, 2 and 3: a tick every 100, 250 and 500 ms (`GameServerSettings.TickIntervals`). Any player changes it with F2 (faster) and F1 (slower), stopping at 1 and 3. New games start at speed 1. | §4.1, §11.1 |
| 8 | Animations | A presentation that takes time, as the melee animation, makes the clock wait until every connected client finished it (`PresentingChanged`), so everyone sees it whole. | §11.1 |

Never assume in the code how long a tick is: it is the `GameServerSettings.TickIntervals` of the world's speed. How a tick was made cheap enough for 0.1 s is in its [plan](Plans/Completed/TickRateOptimization.md). Whatever is counted in rounds (hunger, cooldowns, what the AI waits) becomes seconds with it. The decisions and risks are in the [plan](Plans/Completed/ContinuousTime.md).

### 2.5 World time, daily updates and day/night lighting

`WorldClock` derives the in-game time from `World.CurrentRound`. New worlds start at 08:00 and five completed rounds advance one minute. Both time modes complete rounds through `World.AdvanceRounds`. The clock is independent of the real-time server tick interval and remains continuous when switching time modes. The map header displays its localized name and a fixed-width HH:mm field. Other top-level game screens use the same right-aligned clock field in `MarginContainer`.

1. At 06:00, `DailyWorldUpdate` replaces merchant sale inventories using their existing humanoid blueprints, tops up merchant reserves, opens businesses and replenishes natural populations on every inactive map. `TileMap.PopulationRules` holds species and min/max counts, and `BaseCharacter.NaturalHomeMap` distinguishes generated natural inhabitants from summons. Each eligible map rolls fresh targets and adds missing characters. The party's current map skips that day's respawn.
2. At 19:00, occupants of closing businesses receive a warning. At 20:00, `DailyWorldUpdate` moves visitors to free exterior tiles and replaces registered doors with their closed, impassable variants. `Lindernix.ConfigurePremises` supplies the interior, entrances, exterior and proprietor. The inn remains accessible all day. Trader and bank actions check the same opening schedule as their doors.
3. Resting is a party action. `RestHoursScreen` chooses 4–24 hours, and `RestAction` validates the location and gold of every member. Each pays 3 gold per hour and recovers a proportional amount of each HP/mana resource (full recovery at eight hours). As a `TimeAdvancingAction`, a continuous-time rest is processed before ordinary character turns in the tick. `World.Rest` clears queued actions, resets the turn queue, advances 300 rounds per sleep hour without ordinary character turns or hunger, and wakes in turn-based mode. The same scheduler processes every crossed boundary.
4. `WorldLighting` derives ambient and artificial light from the current map, time, terrain and equipped or placed sources. Nighttime outdoor visibility is limited to the normal radius minus two tiles for unlit targets. Geometric line of sight still applies. Streetlamps illuminate their own tile and the eight adjacent tiles. Hearths have a radius of three tiles, campfires five and equipped torches six. The same cache feeds players, NPCs and rendering. Underground maps keep constant ambient light. `MapScreen` applies the derived palette to visible glyphs and animated tiles.
5. `MapState` and captured character values preserve the map names, premises, natural population rules and lighting data. `EventBag.AffectedMaps` extends the synchronization scope when daily updates mutate inactive maps. `StateUpdate.AffectedMaps` carries their IDs to the replica, and those updates are always hashed and checked, including when a client is catching up. The ordinary tick still captures the active map. A rest or shop ejection also invalidates stale action requests on the server.

The feature and its initial configuration are described in [WorldTime.md](Plans/WorldTime.md).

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

Flow: the Application starts the session once at game start (§2.1) and passes `LogSystem.Logger` to the `LocalGameSession`, which passes it to `GameEngine`. GameRules depends only on the `Logger` interface, never on files. The `logs/` folder is ignored by git.

---

## 4. ConsoleRoguelike.GameRules

### 4.1 World & engine

| Type | File | Responsibility |
|---|---|---|
| `GameEngine` | `Engine/GameEngine.cs` | Facade over the time system of `World.TimeMode`: `Next(eventBag)` plays what doesn't need time to pass (the turn loop, §2.2) and `Tick(eventBag)` what a tick of a clock allows (nothing in turn-based time, the rest of the round in continuous time). Both return whether anything was played. `SetTimeMode(mode, changedBy, eventBag)` switches between two turns or ticks: it finishes what travelling left with the system that started it, lets the new one prepare (`Enter`), adds `TimeModeChangedEvent` and calls its `Next`, so switching to turn-based time waits for a player without an NPC moving. `RecoverFromFailedTick` is the server's way out of a tick that threw: turn-based time, without an event as nobody chose it, giving up the turn of the NPC that was playing. Event `OnInvalidActionResult(performer, action, result)`, so the caller knows which player (or NPC) chose it. |
| `TimeSystem` | `Engine/Time/TimeSystem.cs` | Interface of the ways time can pass: `CanAct(world, player)`, `GetAwaitedPlayer(world)` (null when nobody is waited for), `ReplacesActions` (whether a new action replaces the one sent before instead of waiting for its answer), `UsesClock` (whether a clock has to tick for time to pass), `Enter` (prepares the world when time starts passing this way, playing nothing), `Next` and `Tick`. **It keeps no state**, so clients ask it about their copy of the world. |
| `TimeSystems` | `Engine/Time/TimeSystems.cs` | `Get(mode)`: the only instance of the system of each `TimeMode`. |
| `TurnBasedTime` | `Engine/Time/TurnBasedTime.cs` | The turn loop. Who can act is the awaited player: the current character, if it is a player playing its turn and the game isn't over. An invalid action counts as played, as it took the queued action. `Enter` discards the queued actions and, at the start of a round, puts the players first. |
| `ContinuousTime` | `Engine/Time/ContinuousTime.cs` | A tick is the rest of the round, waiting for nobody: at its start the players are rotated to the front, each character gets one action, and its turn ends whether it consumed it, didn't, was invalid or didn't exist. Every living player can act and nobody is awaited. **Travelling interrupts the tick**: every queued action is discarded and the turns of the players left are started, which is how `Next` finds them afterwards without keeping state: it ends them without actions and starts the next round at the party. Once every player is dead it plays nothing. |
| `TurnProcessor` | `Engine/Time/TurnProcessor.cs` | The steps every time system plays the same way: `StartTurn`, `ExecuteAction` (costs, validation, the report of an invalid action and the pass of an NPC that chose one, then visibility) and `EndTurn` (end of turn effects and the next character). When each one happens is up to the time system. |
| `World` | `Worlds/World.cs` | Holds `Players` (every player, dead or alive, in order; the constructor takes the list and requires at least one), `CurrentMap`, `Properties`, `CurrentRound`, `TimeMode` (which time system plays it: part of the captured state, so saves and copies keep it; `GameEngine.SetTimeMode` switches it) and a private `TurnQueue`. `GetLivingPlayers()` returns the living ones, all on the current map. `AllPlayersDead` ends the game. `Initialize()` fills the queue with every `Character` inhabitant of the map. `UpdateVisibility()` computes what the players see, sharing their vision (a tile is visible if any living player sees it), and stores it in the current map; it runs in `Initialize()` and after every action performed by the `GameEngine`, so walking or equipping a vision item takes effect at once. It does nothing once every player is dead, nor while nothing it depends on changed (`VisibilityInputs`: the map, its `TerrainVersion` and `VisibilityVersion`, where the living players are and how far they see, and what blocks vision), as most actions are NPCs' steps. `CanSee` and `GetVisibleCharacters` reuse the last field of view under the same conditions, as an NPC asks several in its turn. `Speed` (`GameSpeed`, 1 to 3, captured with the progress) is how fast continuous time passes; the rules only keep it. `CanSee(character, position)` tells whether any character sees a tile, with its own vision range; the tile-targeted actions use it (§4.4). `IsIntendedTarget(performer, position, target)` tells whether who was aimed at is still on the tile: a player always aims at someone or at nobody, an NPC doesn't need to say. `MovePlayersFirst()` (only when a round is about to start), `GetPlayersAfterCurrent()` and `StartNextRound()` are the queue's operations for continuous time. `GetVisibleCharacters(character)` returns the other characters it sees, computing its field of view only once. `RemoveExpiredInhabitants(eventBag)` removes the `ExpiringInhabitant`s of the current map whose round came: `World.AdvanceRounds` calls it during normal round completion and rest. `ChangeMap` expires the destination before placing the party, and the scheduler clears expired objects from inactive maps when needed for a scheduled update. `RemoveCharacter` removes from both queue and map. `AddCharacterAfter(character, previous)` puts a character back in the queue right after another one (resurrection). `ChangeMap(map, position, traveler)` takes the party to another map: the traveler to the position or the nearest free one, and every other living player to the nearest free tiles from which one step can't leave the map, by an entrance or an open border (without such a tile, the nearest free one). It rebuilds the queue with the traveler first and then the other players, because it happens during the traveler's turn. Dead players stay behind in their headstones. The previous map keeps its items, characters, headstones and explored tiles. Its characters stop playing ordinary turns until the party comes back, while scheduled world updates continue. It also ends the hostility between its characters (§4.3). `SetFactionHostility` / `IsFactionHostileTo` keep which factions are hostile to which, in every map and for the rest of the game. |
| `WorldProperties` | `Worlds/WorldProperties.cs` | Registries used by content generation: `CharacterAbilities`, `ItemEnchantments`, `ItemTypes` (list of concrete `Item` types), `HumanoidBlueprints` (by humanoid type), `CraftingRecipes` (§4.10). All ctor args are null-checked. |
| `TurnQueue` | `TurnQueue.cs` | Round-robin list with `Current`, `Advance()` (wraps; returns `true` when a new round starts), `AddCharacter`, `RemoveCharacter` (decrements `CurrentIndex` when removing someone before the current one; when removing the current one, the next `Advance` hands the turn to its follower instead of skipping it), `InsertCharacterAfter` (the inserted character plays right after the given one; the current character doesn't change), `MovePlayersFirst` (rotates it to the first player, keeping the cyclic order: the players are always contiguous) and `StartRound` (the turn goes to the front). |

### 4.2 Maps

| Type | Responsibility |
|---|---|
| `Tile` (enum) + `TileExtensions` (`IsWalkable()`, `BlocksVision()`, and `Provides(source)` for crafting, §4.10) | Tile kinds. Each value is the tile's cell in the Ogmo tileset (`MapTiles.png`, 16 cells per row), so every group starts at an explicit value (`StoneWall = 16`, `WoodenDoor = 32`, `DenseUnderbrush = 48`, `Passage = 64`). A new tile also needs its cell in the tileset, both in the PNG and in the copy embedded in `ConsoleRoguelike.ogmo`. Non-walkable: the walls (`StoneWall`, `WoodenWall`, `CavernWall`, `BrickWall`, `CastleWall`, `Battlement`), `DenseUnderbrush`, `Boulder`, `Water` (it can be seen over) and the furniture and decoration of the group at 96 (`Hedge` to `Safe`). `GrassFloor` and the city's floors of the group at 80 are walkable. Vision-blocking: `StoneWall`, `BrickWall`, `CastleWall`, `Battlement`, `WoodenWall`, `CavernWall`, `Door`, `WoodenDoor`, `DenseUnderbrush`, `Boulder` (doors can be walked through but not seen through). |
| `TileMap` | `Tiles[x,y]`, `Inhabitants: Dictionary<Guid, MapObject<TileInhabitant>>`, `ItemContainers: Dictionary<Point, ItemContainer>`. Add/move/remove/query inhabitants; add/remove items (emits `ItemContainerAddedToMapEvent` / `ItemContainerRemovedFromMapEvent` when a container is created/emptied); bounds checks; random tile helpers; `FindPath`. It counts the inhabitants on each position as they are added, moved and removed, which only happens through it, so `IsOccupied`, `GetInhabitantAt` on an empty tile and the A* grid don't look at every inhabitant. `TerrainVersion` and `VisibilityVersion` change with every tile and every change of visibility, for what is computed from them. `GetNearestFreePosition` and, for who is taken along, `GetNearestFreePositionAwayFromExits` (it doesn't go through transitions); `IsNextToExit` counts entrances and open borders, not teleports. |
| `TileMapPathfinder` | Wraps the **AStarLite** library. Builds a `WorldGrid` where walkable & unoccupied = 1, forces the destination to 1, no diagonals. `TileMap.FindPath` limits the search to a sub-area (`extraAreaSize` margin) and translates coordinates back. The library's `SearchLimit` is raised from 2,000 to 20,000 nodes, enough to cross a 128x64 map around obstacles. With `avoidTransitions`, transitions are in the way too. |
| `TileMapFieldOfView` | Symmetric shadowcasting, used through `TileMap.GetFieldOfView(origin, range)`. Returns the tiles in view, walls included, within `range + 0.5` tiles. Vision is blocked by `Tile.BlocksVision()` and by inhabitants with `BlocksVision`. Between two see-through tiles it is symmetric: if A sees B, B sees A. |
| `MapTransition` | Where a transition tile leads: a destination map and a walkable position in it. `TileMap.Transitions` holds them by position (`AddTransition`, `GetTransitionAt`), so a map can have any number, each to a different map, or to another tile of the same map (a teleport). The tile kind (`Passage`, `CavernEntrance`...) is only its look. `AddTransition` throws if the tile isn't walkable or already has a transition. |
| `MapBorder` (enum) + `MapBorderExtensions` (`GetDirection()`, `GetOpposite()`) | The four borders of a map. `TileMap.ConnectBorder(border, map)` connects a border with the opposite one of another map, in both ways; the shared side must have the same size. Then the player can walk out of the map there and arrives at the same place of the other side. `GetBorderTransition(position, border)` returns where, or null if the map can't be left there: no connected map, a corner, or a blocked tile at either side (as where the river leaves the city). |
| `TileVisibility` (enum) | What the player knows of a tile: `Hidden`, `Explored` (seen before, not in sight now), `Visible`. Each `TileMap` keeps its own grid (`SetVisibleTiles`, `GetVisibility`; out of bounds is `Hidden`). `IsInhabitantKnown` / `GetKnownInhabitantAt` are the single rule for what the player may be shown: any inhabitant in a visible tile, and only non-characters (signposts, headstones) in explored ones. |
| `TileInhabitant` (interface) | Anything occupying a tile: `Attackable + Entity` + `BlocksVision`, `AllowsItemBeneath`. Implemented by characters, `Headstone` (§4.3), Demo's `Signpost`. |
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
  - **Resources** (`CharacterResource`: Hp, Food, Red/Blue/Green/BlackMana) as `ResourceI`. Mana pools start at 0/0, food at 100/100.
  - **Attributes** (`CharacterAttribute`: Strength, Dexterity, Agility, Vitality, Intelligence), ints starting at 0. `AlterAttribute` calls the matching **`AttributeLevelingHandler`** (`Characters/Attributes/LevelingHandlers/`), which converts the delta into stat/resource changes (e.g. Agility → Dodge, TrapAvoiding; Vitality → max HP, ¼ to Poison/Disease/Bleeding resistance).
  - **Skills** (`CharacterSkill`, 21 values): a *base* part (`ResourceF` 0–100, with the fraction representing progress toward the next level) plus an integer *bonus* part from equipment. `GetSkill` returns base + bonus rounded toward zero. When the integer level of a skill changes, the matching **`SkillLevelingHandler`** (`Characters/Skills/LevelingHandlers/`, one per skill) applies stat changes. Magic skills raise their spellpower stat and mana pool; many weapon/armor handlers are intentionally empty. `AddSkillXp` converts the fraction to integer XP, carries any overflow through successive level requirements, applies the resulting base value through `AlterBaseSkill`, and emits `CharacterSkillXpChangedEvent`. Base levels are capped at 100.
  - **Skill reference:** [Skills.md](Skills.md) records the current roster, training, benefits, unlock requirements and shared mechanics.
  - **Training** (`Characters/Skills/SkillExperience.cs`, [original plan](Plans/Completed/SkillLeveling.md), [current roster and expansion plan](Plans/SkillRoster.md)): the cost to advance from base level L is `80 + 4 * L + L * L / 20` (integer division). Gameplay awards go to player characters after resolved actions. Direct training awards 16 XP, indirect training 8 XP, and failed attempts a quarter. Invalid and ignored actions award zero action XP. Weapon attacks carry their weapon skill and dual-wielding information, so each resolved strike trains the applicable skill. Defensive training awards 8 XP per equipped armor piece on a physical hit and 2 on a miss/dodge, grouped by armor type, including the lethal hit. Athletics awards 16 XP on a dodge and 1 XP per five ordinary walking steps. Spells, including wand casts, train their school when resolved. Crafting awards direct XP in the recipe profession (Alchemy, Smithing, Cooking or Survival), with related combat skills contributing to crafting quality. Trading awards 8 XP per 50 gold of involved item value (rounded up), with half that rate for Sneaking from theft. Potion consumption, gathering, stealth movement and wilderness walking train their respective skills. The skill reference lists exact coefficients and unlocks.
  - **Stats** (`CharacterStat`, 38 floats): derived values altered by handlers and mutators. They start at 0, except `VisionRange`, which starts at 6 tiles (`BaseVisionRange`), and `BackstabPower`, which starts at 100%. `Character.VisionRange` is that stat rounded down, with a minimum of 1. Items change it with a `StatMutator`, and each Perception level adds 1% of the base range.
  - **Combat**: `AttackResolution` rolls melee/ranged attack accuracy, then the defender's Dodge, then critical chance on a successful hit. A critical hit multiplies damage by 1.5. `ReceiveAttack` applies resistance (`damage / (1 + resistance/100)`, True damage ignores it), then Resilience (True damage ignores it too), reduces HP, and calls `Die` at 0 HP. Misses and dodges can provoke hostility. Magic and on-hit damage use direct damage resolution. `AttackResolution.Predict` uses the same calculations without changing state or rolling randomness, including predictable damage-dealing on-hit effects.
  - **Factions** (`Characters/Factions/CharacterFaction`: Player, Wilderness, Criminal, Citizen, Hunter, Prey): a character can belong to several (`AddFaction`, `RemoveFaction`, `HasFaction`). The concrete characters add theirs in their constructor.
  - **Enemy factions**: the factions a character is always hostile to (`EnemyFactions`, `AddEnemyFaction`, `RemoveEnemyFaction`, `HasEnemyFaction`), also added in the constructor. `IsEnemy(character)` is true when the other character belongs to any of them, whatever other factions either has. It isn't mutual: a bandit is hostile to citizens, but citizens aren't hostile to bandits unless they have `Criminal` as an enemy faction too. NPCs chase their enemies in sight because `CharacterDetector` reacts to anyone the NPC is hostile to (§5.3).
  - **Hostility** (`IsHostileTo`): a character is hostile to another one that belongs to one of its enemy factions, which never ends, or because of what it did (personal hostility). The personal one starts in `ReceiveAttack`, so every kind of attack causes it, even without damage:
    - *Between characters*: the victim, if it survives, becomes hostile to its attacker (`CharacterBecameHostileEvent`). It ends when the player leaves the map (`OnPlayerLeftMap`). The victim also remembers its `LastAttacker` until it is forgotten, which the AI uses to switch targets (§5.3).
    - *Between factions*: if a `Player` attacks a `Citizen`, the `Citizen` faction becomes hostile to the `Player` faction (`FactionBecameHostileEvent`). `World` keeps it and it never ends. `Guard` overrides `IsHostileTo` to follow it, so every guard of every map turns against the player, and hunts it in its map (§5.3). A failed steal from a citizen does the same.
    - Self-inflicted attacks (Spark on its own tile) change no hostility for anyone.
    - Attacks between players change no hostility either: players are always allies. They can harm each other, but nobody becomes hostile and `LastAttacker` isn't set.
  - `Die` → `OnBeforeDying` (abstract) → `world.RemoveCharacter` → `CharacterDiedEvent`.
  - `HasEnoughResources` / `PerformAction` check every cost. `PerformAction` pays them, performs the action and ends the turn if the action consumes it (§2.2).
- **`BaseHumanoid`**: inventory (`ItemContainer`), gold, equipment slots (`BodyPart`: Head, Chest, MainHand, OffHand, Legs, Feet, Hands, Left/RightFinger, Neck).
  - Resistances = stat + sum of equipped `Armor.GetResistance`.
  - Equip/unequip calls the item's `OnEquipped`/`OnUnequipped` (which applies/reverts its `CharacterMutator`s). Equipping into an occupied slot unequips first. Equipped items **stay in the inventory**.
  - Melee attacks come from `MeleeWeapon`s in Main/OffHand, or a 1-damage unarmed attack. Ranged attacks come from the `RangedWeapon` in the main hand, with distance passed to its accuracy calculation. The `RangedAttackAction` consumes one item of the weapon's `AmmoType` from the shooter's inventory.
  - `AddItem(GoldPouch)` converts the pouch into gold.
  - On death all inventory items are dropped on the tile (`CharacterDroppedItemsEvent`, only if there were any). Players keep theirs.
  - `Bartering` = Bartering stat, which Trading raises through its leveling handler; `StealthDetection` = StealthDetection stat.
  - **Equipping**: an item is never in two slots, since equipping it in another one moves it. A **two-handed** weapon (`Equipment.IsTwoHanded`) is stored only in the main hand, so it attacks and applies its mutators once, and blocks the off hand. Equipping one unequips both hands, and equipping in the off hand unequips it. `EquipperExtensions.GetSlotsInTheWay` has that rule, also used by the blueprints, and `UnequipIfEquipped` is called by whatever takes an item from its owner (buy, sell, drop, steal).
- **`PlayerCharacter`**: the only character that needs to eat (§2.3). `SetNextAction` / `GetAction` single-slot queue (§2.2). `LearnRecipe`, `HasLearnedRecipe` and `KnowsRecipe` are what it can craft (§4.10). A world can have several (§4.1); they share the turn queue with the NPCs, their vision, and travel together.
  - **Perception**: `World.UpdatePlayerDiscoveries` uses each living player's own cached field of view, records each newly visible living character once by ID through `PlayerCharacter.DiscoverCharacter`, and awards 16 XP. The engine checks discoveries when play begins, and the turn processor checks them during player turn starts, after performed actions and after deaths at turn end. Visibility is recomputed when a discovery changes a viewer's range. Only the simulation records discoveries. Saved player state includes the sorted IDs, so restoring or revisiting a map preserves discovery history. Old saves start with an empty discovery history.
  - **Death**: `Die` removes it like any character (`CharacterDiedEvent`), keeps its items, sets `IsDead`, adds a `PlayerCharacterDiedEvent`, and places a **`Headstone`** (`Characters/Headstone.cs`) on the tile where it died (`HeadstoneRaisedEvent`). If no player is left alive it also adds `AllPlayersDiedEvent`, which ends the game. A dead player stays in `World.Players` but has no turns and doesn't eat. Its queued action is forgotten.
  - **`Headstone`**: a `TileInhabitant` that refers to the dead player. It blocks the way but not the vision, allows items beneath it, and can't be attacked or destroyed. It belongs to the rules, not to Demo, so its identity is looked up in GameRules too (§6.3).
  - **Resurrection**: `ResurrectAction` (§4.4) calls `Resurrect`, which clears `IsDead`, sets HP to 1, the food to at least 10 and the turn state to `WaitingForTurn`; everything else is as it was when the player died.
- **`Creature`**: non-humanoid, no conversation, 0 resistances.
- **Mutators** (`Characters/Mutators/`): `CharacterMutator.Mutate/Unmutate` reversible modifiers: `AttributeMutator`, `BonusSkillMutator`, `StatMutator`, `CurrentResourceValueMutator`, `MaxResourceValueMutator`. Constructors reject a value of 0.
- **Blueprints** (`Characters/Blueprints/`): `HumanoidBlueprint` creates a humanoid via `Activator.CreateInstance(type, id, name)`, runs its starting-item `BlueprintExecutor`s, and auto-equips equipment into the first compatible slot with nothing in the way (the off hand isn't free next to a two-handed weapon). An optional list of stock executors adds items that it carries without ever equipping them. `CreatureBlueprint` uses `(id)`.
- **Abilities** (`Characters/Abilities/`): marker `Ability`; `CharacterAbility` (ParentSkill, MinimumSkillRequired); `ActiveAbility` (Cooldown, AbilityCosts, ConsumesTurn) specialised into `SelfTargetAbility`, `TileTargetAbility` (Range), `ItemTargetAbility`. Each has `ValidateCasting` + `Cast`. `AbilityScaling` gives the standard scaling `1 + INT/20 + skill/50`. `CharacterAbilities` (`Characters/Skills/`) is the registry by type. Passive abilities define fixed reversible mutations. Each character recalculates eligible passives from base skills and external bonuses, adding passive skill grants until eligibility stabilizes. Equipment swaps batch these changes and resource maxima. Active abilities store independent per-character ready rounds, which advance with world time and rest. Applied passive identities and ready rounds are captured with character state. Skills screens show active, passive and base-skill recipe unlocks.
- **Conversations** (`Characters/Conversations/`): `Conversation(HomePage)`, `ConversationPage(Choices)`, `ConversationChoice.Execute(Dialog, World, EventBag)` and `ConversationChoice.ChangesWorld` (false when it only changes the dialog or the screen), `Dialog` (interlocutor + current page; `SetPage` emits `ConversationPageChangedEvent`).
- **Buffs**: `BaseCharacter` stores at most one `Buff` per type (`AddBuff` throws on duplicates, plus `RemoveBuff`, `ReplaceBuff`, `HasBuff`). `Buff` supports reversible stat mutations and optional round-based expiry. The world expires buffs during ordinary turns and resting. Stealth records per-observer detection. Buffs are captured and replicated with character state.
- **Reactors** (`CharacterTurnStartedReactor`, `CharacterTurnEndedReactor`) are placeholders and not yet wired in.

### 4.4 Actions

All in `Characters/Actions/`. Each implements `CharacterAction`:

```csharp
bool ConsumesTurn { get; }
Dictionary<CharacterResource,int> GetActionCosts(Character performer);
ActionResult Validate(Character performer, World world);
void Perform(Character performer, World world, EventBag eventBag);
```

Validation returns an `ActionResult` record (`Characters/Actions/Results/`). `SuccessfulActionResult` means OK. The others describe the failure: `InvalidPerformerResult`, `InvalidTargetResult`, `OutOfRangeResult`, `OutOfLineOfSightResult`, `InvalidMovementResult`, `ItemNotFoundResult`, `ItemContainerNotFoundResult`, `InsufficientGoldResult`, `NoItemEquippedResult`, `UnableToEquipItemResult`, `NotEnoughResourcesResult`, `ResourceAlreadyFullResult`, `NotEnoughConditionResult`, `InvalidItemResult`, `HealthAlreadyFullResult`, `InvalidActionResult(message)`.

| Action | Costs | Validation | Effect / events |
|---|---|---|---|
| `WalkAction(direction)` | The turn | \|dx\|,\|dy\| ≤ 1; in bounds (or the player leaving through a connected border); walkable; unoccupied | Moves inhabitant; `CharacterWalkedEvent`. If the player steps on a transition, `World.ChangeMap` and `CharacterChangedMapEvent`; if it leads to the same map, the player is only moved there (`CharacterTeleportedEvent`), so neither the turn order nor the map screen is reloaded. Walking out of the map through a connected border only emits `CharacterChangedMapEvent`. NPCs walk over transitions as normal floor |
| `PassAction` | – (ends the turn itself) | always OK | `performer.Pass` |
| `MeleeAttackAction(target, intendedTarget)` | The turn | `IsAdjacent`; target is `Attackable`; it is the intended one (`World.IsIntendedTarget`) | One `ReceiveAttack` per weapon; inserts `MeleeAttackEvent` *before* the damage events; applies `OnHitEffect`s on hit |
| `RangedAttackAction(target, intendedTarget)` | The turn | Main-hand ranged weapon; intended attackable target; within weapon range and performer's line of sight; inventory contains compatible ammunition (`NotEnoughAmmoResult` otherwise) | Removes one ammo item, resolves one attack, inserts `RangedAttackEvent` before consequences and applies on-hit effects on hit |
| `ThrowItemAction(item, tile)` *(not implemented yet, excluded from testing, §10)* | The turn | Humanoid; within `GetThrowDistance` | Precision roll (`new Random()`), may land on random adjacent tile; attacks inhabitant; item placed on map; `ItemThrowEvent` |
| `DropItemsAction(items)` | The turn | Humanoid owns all items | Items unequipped and moved to the map; `CharacterDroppedItemsEvent` |
| `LootItemsFromTileAction(items, pos)` | The turn | Humanoid; ≥1 item; container exists; the performer is on its tile; it contains the items | Items moved to the humanoid; `CharacterLootedItemsFromTileEvent` |
| `EquipItemAction(item, slot)` | The turn | Humanoid; a player has the item (NPCs can equip what they don't own yet); `CanEquip` (always true for now) | `EquipItem`, which first unequips the item from its other slot and what is in the way (§4.3) → `CharacterEquippedItemEvent` |
| `UnequipItemAction(slot)` | The turn | Humanoid; slot not empty | `CharacterUnequippedItemEvent` |
| `BuyItemsAction(items, seller)` | – | Trader; the seller serves the buyer (`TraderExtensions.Serves`: on the map and not refusing it); seller has items; enough gold | Unequips them from the seller. Price = `value × (2 − bartering/200)`, with the buyer's bartering counted from 0 to 100; `CharacterBoughtItemsEvent` |
| `SellItemsAction(items, buyer)` | – | Trader; the buyer serves the seller (`TraderExtensions.Serves`); seller has items; buyer has gold | Unequips them from the seller. Price = `value × (0.5 + bartering/400)`, with the seller's bartering counted from 0 to 100; `CharacterSoldItemsEvent` |
| `StealItemsAction(items, target)` | The turn | Humanoid; target is TileInhabitant on the map; distance ≤ 1; target has items | Chance per item = `clamp(50 + (Stealing − (detection + (weight−0.1)·10))·2.5, 0, 100)/100`, multiplied across items; roll with `new Random()`; stolen items are unequipped from the victim; `CharacterStoleItemsEvent` / `CharacterFailedToStealItemsEvent` |
| `UseItemOnSelf/OnTile/OnItemAction` | `item.UseCost`, and the turn if `item.ConsumesTurn` | Humanoid that has the item (on item: also the target item) + item's `ValidateUse`. On tile: the performer must also see the tile (`World.CanSee`), checked before the item, and the intended target must be there, checked after it | `item.Use` then `item.AfterUsed` |
| `CastSelf/Tile/ItemTargetAbilityAction` | `ability.AbilityCosts`, and the turn if `ability.ConsumesTurn` | ability's `ValidateCasting`. Item: a humanoid has the target item. Tile: the performer must also see the tile (`World.CanSee`), checked before the ability, and the intended target must be there, checked after it | `ability.Cast` |
| `ExecuteConversationChoiceAction(dialog, choice)` | – | performer is `PlayerCharacter` | `choice.Execute`; `ConversationChoiceExecutedEvent` with who chose |
| `ResurrectAction(headstone)` | The turn | performer is `PlayerCharacter`; the headstone is on the current map; orthogonally adjacent (`IsAdjacent`) | Removes the headstone, puts its player on that tile with 1 HP and at least 10 food (`PlayerCharacter.Resurrect`) and in the turn queue right after the performer; `PlayerCharacterResurrectedEvent`. The ritual takes only the performer's current turn |
| `CraftAction(recipe, ingredients)` | The recipe's costs and the turn | A player; still has each item (an ally can steal one); every source is still there (`CraftingSourceNotFoundResult`) | Creates the products, uses up the items, pays and uses the providers, signs the products (`CrafterName`); `CharacterCraftedItemsEvent` |

`BuyItemsAction.CalculateBuyPrice`, `SellItemsAction.CalculateSellPrice`, `StealItemsAction.GetItemStealChance/GetStealChance` are `public static` and are reused by the UI. They are ideal pure-function test targets.

### 4.5 Combat

`Combat/`: `Attack` (attacker, `AttackType`, `DamageType`, damage, hit/crit chance, on-hit effects), `AttackResult` (`Hit`/`Missed`/`Dodged`/`Blocked`/`Negated`/`Ignored`, damage dealt and critical-hit flag), `AttackResolution`, `AttackPrediction`, `Attackable`, `Healable`, `Healing`/`HealingResult`, `Armor`, `MeleeWeapon`, `RangedWeapon`, `Resistance`, `OnHitEffect.Apply(owner, target, world, eventBag)`.

### 4.6 Items

| Type | Responsibility |
|---|---|
| `Item` (interface) / `BaseItem` | Id, `BaseValue`, `Value` = `base × (1 + condition/200 + quality/200)`, `Condition`/`Quality` (`ResourceI` 0–100 subclasses `ItemCondition`/`ItemQuality`), Weight, `ItemCategory`, `ItemRarity`, single `ItemEnchantment`, `ItemMutator`s, throw formulas, `CrafterName` (who crafted it, or null). |
| `GoldPouch` | Special item converted into gold when added to a humanoid. Most members throw `NotImplementedException`. |
| `ItemContainer` | List wrapper used for inventories and tile piles (no stacking). |
| `ItemCarrier` | Gold + item ownership contract (base of `Trader`, `Stealable`). |
| `UsableOnSelfItem` / `UsableOnTileItem` / `UsableOnItemItem` | Usable item contracts: `UseCost`, cooldowns, `ValidateUse`, `Use`, `AfterUsed`. |
| `BaseEquipment` (`Characters/Equipments/`) | `BaseItem` + `Equipment`: allowed `BodyParts` + list of `CharacterMutator`s applied on equip and reverted on unequip. `IsTwoHanded` is false unless overridden. |
| Enchantments (`Items/Enchantments/`) | `ItemEnchantment` (ValueModifier, Rarity, `CanBeAppliedTo`, `Apply`), registry `ItemEnchantments.Get(predicate)`. `BaseItem.SetEnchantment` throws `ItemAlreadyEnchantedException` / `InvalidEnchantmentException`, and sets rarity from the enchantment. |
| Blueprints (`Items/Blueprints/`) | `ItemBlueprint.Build(world)`. `GenericItemBlueprint(type, cond range, quality range, enchantment rarity table)`: resolves abstract types to a random concrete type from `WorldProperties.ItemTypes`, creates via `Activator.CreateInstance(type, Guid, ItemCondition, ItemQuality)`, then rolls an enchantment rarity. If the roll is not `Common`, it applies `ItemEnchantments.GetRandomApplicableEnchantment(item, rarity)`, which falls back to lower rarities when nothing of the rolled rarity fits the item and throws `NoApplicableEnchantmentException` if nothing fits at all. `GoldPouchBlueprint(min,max)`. `BlueprintExecutor(blueprint, chance%, min, max)` rolls whether and how many items to build (`Execute` is virtual, for Demo's `CopyForEachPlayerExecutor`). |
| `ItemMutator` / `ValueMutator` | Reversible item modifications (base value). |

### 4.7 Trading & stealing contracts

- `Trader : ItemCarrier, Stealable` + `Bartering`. Prices read it through `TraderExtensions.GetPriceBartering`, which counts it only from 0 to 100, so buying to sell again never makes a profit. The stat itself has no limits.
- `Stealable : TileInhabitant, ItemCarrier` + `StealthDetection`.
- What a trader offers is up to it, and the screens apply it (the actions don't validate it): `Trader.GetItemsForSale()`, `Trader.Buys(item)` (what it doesn't buy isn't listed to be sold), `Trader.RefusesService(customer, world)` and `Stealable.GetStealableItems()`. `BaseHumanoid` offers all it carries, buys everything and serves everyone. A trader's items are all in its inventory: there are no stands.

### 4.8 Events

`Events/`: `Event` is an empty base `record`. `EventBag` is an ordered list (`AddEvent`, `InsertEvent(evt, index)`, `HasEvents`). About 30 concrete event records, one per kind of change (walked, died, resource/attribute/skill/stat changed, gold changed, equipped/unequipped, bought/sold/stole/failed to steal/looted/dropped, item container added/removed, item thrown, melee attack, character/faction became hostile, conversation page changed/choice executed, headstone raised, player resurrected, all players died). Constructors null-check reference arguments.

**Events are the main observable output of GameRules.** Most tests should assert on the `EventBag` contents in addition to state.

### 4.9 Captured states (`States/`)

The whole game can be **captured** as plain data and **restored** later, for snapshots sent to other players and for save games.

- **`Restorable`** (interface): an entity with `CaptureState(StateWriter)` and `RestoreState(StateReader)`. Implemented by `BaseCharacter` (resources, attributes, base and bonus skills, including fractional XP progress, stats, buffs, factions and enemy factions, personal hostility, `LastAttacker`, turn state), `BaseHumanoid` (gold, inventory, equipment), `PlayerCharacter` (`IsDead`, learned recipes, discovered character IDs), `BaseItem` (condition, quality, base value, rarity, enchantment, mutators, crafter's name), `BaseEquipment` (character mutators), `GoldPouch`, `Headstone`, and in Demo `Signpost` and the item bases with their own state (material or fabric, on-hit effects, jewelry's random resistance, cooldowns). Subclasses add their values to their base's. Restoring sets the values directly: equipment isn't applied again (its mutators are already in the captured stats), leveling handlers don't run, an enchantment isn't applied again, and no events are raised. The queued action of a player, the AI and the conversation aren't captured: they belong to the turn being played or come from the type.
- **Values** (`StateValues`): references to entities become `EntityReference(id)` and maps `MapReference(id)`. Numbers, strings, enums, Guids and points stay as they are, and lists and dictionaries are kept with string keys. **Any other object is a value object**, captured as a `ValueState`: its type and the arguments of the longest public constructor whose parameters all match public properties of the same name (mutators, on-hit effects, buffs, item conditions, resources, attack results, conversation pages and choices...). A `Dialog` also keeps its page. Restoring converts back to the requested type and also accepts the looser values a text format gives back (other number types, enum names, Guid strings, points as two numbers). A constructor parameter that doesn't match its property breaks the convention and is reported when capturing (`DealDamageOnHitEffectEvent`, `EmptyFlask` and `RawMeat` had one, and were renamed). What to read of each type of value object is found once and kept for the process, so capturing doesn't search it by reflection every time.
- **Creating entities again** (`StateRestore`): through the public constructor that has a `Guid id` parameter (the longest one). Its other arguments are the captured values with the same name (case insensitive), so each `CaptureState` also writes what its constructor needs (`name`, `condition`, `quality`, `material`, `owner`...). Missing ones get the type's default, a new instance of a type with a parameterless constructor, or null. An entity a constructor needs is created first, and two entities that need each other can't be created. Then the maps get their inhabitants, piles, transitions and borders, and every entity restores its state.
- **World** (`World.CaptureState()`, `World.RestoreState(state, properties)`): a `WorldState` has every map reachable from the current one through transitions and borders (`MapState`: tiles and visibility as one byte per tile, the tiles seen now, inhabitants in order, item piles, transitions, borders), every entity on them or referenced by another (like dead players), the players, the turn queue (`TurnQueueState`, with a pending removal), the round and faction hostility. `StateCapture` visits maps and entities once each in a fixed order, so capturing a restored world gives the same state. It also resolves references to the live objects it captured. The registries (`WorldProperties`) aren't captured: they come from the content.
- Maps have an `Id` (`TileMap(Guid id, Tile[,] tiles)`; the other constructors create one) and `RestoreVisibility`. `TurnQueue.Restore`, and `ItemContainer(List<Item>)`.
- **Partial captures and restores**, for keeping copies in sync (§11): `World.CaptureProgress()` / `RestoreProgress(progress, resolver)` for the current map, round, time mode, turn queue and faction hostility (`WorldProgressState`); `StateCapture.AddMap(map)` captures one map without following its connections, and exposes the live objects it captured (`EntityObjects`, `MapObjects`); `StateRestore.AddEntities(states)` creates more entities later and `RestoreEntity(id, values)` restores one again. `World.CaptureState(capture)` and `World.RestoreState(restore, state, properties)` keep the capture or restore, which then resolves references to the live objects.

### 4.10 Crafting (`Crafting/`)

What each part is for, and its decisions, are in the [plan](Plans/Completed/Crafting.md). A recipe asks for **ingredients**, which are used up, and **sources**, which are capabilities (`CraftingSource`: fire, water, anvil) that don't say who gives them.

| Type | Responsibility |
|---|---|
| `Recipe` | Category, requirements, costs, what it makes (`ProductType`, `CreateProducts`), how it is known and what improves its quality. No state and a parameterless constructor: found by scanning, sent as a value object and compared by type. A `Type` can't be captured, so lists of recipes hold instances. |
| `IngredientRequirement` | An amount of an item type, concrete or of a group (interface or base class). `IsSameType`: all of one concrete type. `AffectsQuality`: false for containers. The requirements of a recipe can't overlap. |
| `SourceRequirement` | A source. Without `AllowsCarried`, only what is around counts. |
| `CraftingSourceProvider` | An item, inhabitant or ability that gives sources, with what using it costs and does. Tiles use `TileExtensions.Provides`. |
| `CraftingSources` | The search, in the crafter's tile and the 8 around it. In order: a tile, an inhabitant, a carried item that isn't spent, one that is, an ability with enough skill. A provider needs its mana besides what isn't paid yet: the recipe's costs in `Validate`, nothing in `Perform`, as the engine charged them. |
| `CraftingPlanner` | `CreatePlan(crafter, recipe, world, preference)`: a pure function for the screen. The cheapest or most valuable items, never equipped ones. A new source or provider needs no change in recipes. |
| `CraftingQuality` | Not random. Bonus % = (CraftingPower + recipe profession skill) × 0.25 × (1 + attribute / 100) + skill × 0.5, from 0 to 100. Quality and condition start from the average of the ingredients that count. |
| `CraftingRecipes` | The registry in `WorldProperties`, by category and then by the skill to unlock each one. |

A player **knows** a recipe from the start (`IsKnownFromStart`), by base skill (`UnlockedBy`, bonuses don't count) or because it read it (the learned-recipe list is saved). Training during play can unlock a recipe whenever its required base skill levels are reached.

### 4.11 Gathering (`Gathering/`)

`ResourceNode` is a stationary `TileInhabitant` with a gathering activity, product type and a way to create the resource. `GatheringTool` is an item with a compatible activity, material quality bonus and whether it is an improvised cutting weapon. `GatheringRules` selects a compatible tool with enough condition by preferring dedicated tools, higher expected yield quality and then greater remaining condition. `GatherAction` carries the position, node ID and chosen tool ID so that a node removed or item lost while targeting fails validation without consuming a turn.

Gathering requires orthogonal adjacency and consumes one turn. It awards one full-condition item whose quality is based on the tool's quality, material and a random variation of ±5. Dedicated tools and axes lose 1 condition, while swords and daggers lose 5 and only yield quality 1–25 wood. Axe-gathered wood has a minimum quality of 30. Each successful use independently has a 50% chance to deplete the node. `CharacterGatheredResourceEvent` records the resource, tool, node and depletion status, and its presenter removes the node from the mirrored map. Broken tools remain in inventory and depleted resource nodes are permanent until a future replenishment system is added.

---

## 5. ConsoleRoguelike.Demo

Demo provides concrete subclasses of the GameRules abstractions. Most Demo types are discovered **by reflection**, so new content does not need registering.

### 5.1 What Demo implements

| Folder | Types | Extends (GameRules) |
|---|---|---|
| `Characters/` | `Hero` (player; faction `Player` only, so attacks between players don't involve the guards; enemies `Criminal` and `Wilderness`), `BaseNpc` (abstract humanoid with an AI, §5.3) → `Bandit` (`Criminal`; enemies `Player` and `Citizen`), `Guard` (`Citizen`; enemy `Criminal`) → `PatrolGuard` and `SentryGuard` (saves its `Post`), `Citizen` (`Citizen`; saves its `Home`) → `FemaleCitizen` (only for the gender of its texts), `BaseTrader` (abstract, `Citizen`: 300 HP, 10,000 of carrying capacity, never leaves its place and hits back; what it wears is neither for sale nor to be stolen; refuses service to whom the Citizen faction is hostile to, without being hostile itself) → `Blacksmith` (buys weapons and armor), `Alchemist` (potions, berries, empty flasks), `MagicMerchant` (wands, inert wands, scrolls), `FoodVendor` (food ingredients), `Jeweller` (jewelry), `Innkeeper` (drinks, dishes and basic food; rents beds), `GeneralTrader` (gathering tools, wood, minerals, ingots and torches) and `Banker` (nothing; opens the stash), `TownCrier` (`Citizen`; 100 HP; saves its `Post`, the round of its last announcement and its line; doesn't talk to who is wanted), `BaseAnimal` (abstract nameless creature with an AI, a melee attack and raw meat to drop) → `Wolf` (`Wilderness`, `Hunter`; enemy `Prey`), `GiantRat` (`Wilderness`), `Bunny` (`Wilderness`, `Prey`; walks for half the cost and can't attack) | `PlayerCharacter`, `BaseHumanoid`, `Creature` |
| `Characters/Actions/` | `ReadSignpostAction` (doesn't consume the turn → `CharacterReadSignpostEvent`). `DepositItemsAction` (unequips first), `WithdrawItemsAction`, `DepositGoldAction` and `WithdrawGoldAction` move what is in the `BankVault`, each with its event, checking service availability. `RestAction` validates and charges the whole party, advances time and restores HP and mana according to the chosen hours (§2.5). `AnnounceAction` (the crier remembers the line and the round, the event tells who heard it, and it consumes the turn) | `CharacterAction` |
| `Characters/Announcements/` | `CrierAnnouncement`, the 21 lines of the town crier | – |
| `Characters/Blueprints/` | `BanditBlueprint`, `CitizenBlueprint` → `FemaleCitizenBlueprint`, `GuardBlueprint` → `PatrolGuardBlueprint` and `SentryGuardBlueprint` (static weighted item tables; the derived ones only change the type), `TownCrierBlueprint` (the citizens' gear), `BaseTraderBlueprint` → one for each trader: the personal set that it wears, its gold, and its stock, drawn from `ItemPool`s so no trader has a list of item types. The odds of materials and fabrics are shared by every trader | `HumanoidBlueprint` |
| `Characters/Conversations/` | A conversation for each trader (Home page: Trade / Story / Bye; Story page: Go home; each story choice is a class of its own with the same text) and guard conversation (Home page: Leave), shared by every guard. The innkeeper also has Rest, and the banker has Stash instead of Trade. The town crier's conversation groups the people in topics, as the dialog only shows 6 choices; the choices back to a group create its page when chosen, because pages that refer to each other in static lists can't be initialized. Choices: `RestConversationChoice` and `StashConversationChoice` (empty `Execute`, handled by UI, as a choice doesn't know who chose it), `ByeConversationChoice` and its variant `LeaveConversationChoice` (both close the dialog), `TradeConversationChoice` (empty `Execute`, handled by UI), `ChangePageConversationChoice`, `GoToHomeConversationChoice`. None changes the world (`ChangesWorld`). Trading and resting need the counterpart on the map and serving the player, and the four stash actions its vault on the map and a player the city doesn't want (`BankVaultExtensions.Serves`) | `Conversation`, `ConversationPage`, `ConversationChoice` |
| `Combat/OnHitEffects/` | `DealDamageOnHitEffect(damageType, damage)` + event | `OnHitEffect` |
| `Inhabitants/Signposts/` | `Signpost` (non-attackable, `SignpostMessage` enum) | `TileInhabitant` |
| `Inhabitants/MapBoards/` | `MapBoard` (non-attackable; bumping opens the map of the city) | `TileInhabitant` |
| `Inhabitants/Banking/` | `BankVault` (the party's one stash of items and gold, without limits; non-attackable and not `Stealable`; being on the map, it is saved and synchronized like any other) | `TileInhabitant`, `ItemCarrier` |
| `Inhabitants/Campfires/` | `Campfire`: fire for `DurationRounds` (300) rounds, saved with the round when it expires. It blocks the way but not the vision. Any attack puts it out, returning `Negated`, so there is no damage, on-hit effect or damage line in the log | `ExpiringInhabitant`, `CraftingSourceProvider` |
| `Crafting/` | `BaseRecipe` (one product with the crafting quality and condition), `BaseSwordRecipe` (of the metal of its ingots) and the 15 recipes in `Recipes/` (§5.5) | `Recipe` |
| `Items/` | Category bases: `BaseFood` (→ `BaseFoodIngredient`, `BaseFoodBasic`, `BaseDish`, `BaseDrink`; Rotten Matter is a `BaseFood` of the `Rotten` category), `BaseBerry`, `BaseScroll`, `BasePotion`, `BaseManaPotion`, `BaseMagicWand`, `BaseUsableOnSelfItem`, `BaseUsableOnTileItem`. Weapons: `BaseMeleeWeapon` → `BaseSword/Axe/BluntWeapon/Dagger/Staff`, `BaseRangedWeapon` → `BaseBow/Crossbow`. Armor: `BaseHeavyArmor` (Material), `BaseLightArmor` (Fabric), `BaseJewelry`. Every weapon and armor scales its value with its material or fabric. Bows, crossbows (but the Hand Crossbow), staves and the six great weapons are two-handed. Crafting: `BaseMetalIngot` (has a `Metal`, but isn't `MadeOfMaterial`, or blueprints would make wooden ones), `WoodLog`, `WaterFlask` and `Torch` (providers), `CampfireKit`, and `BaseRecipeItem` → one base for each trader that sells recipes → one class for each recipe that isn't known from the start. Marker interfaces: `Vegetable`, `FoodIngredient`, and `Berry : FoodIngredient` for every berry (`PurpleBerry` isn't a `BaseBerry`). `ItemPool` has the kinds of items to draw from (weapons, armors, both together, potions, berries, wands, scrolls, ingredients, basic food, dishes, drinks, jewelry), each found by type among `WorldProperties.ItemTypes` and never from a list of items. ~80 concrete instances under `Items/Instances/`. `ItemGenerator` for hard-coded starting gear. | `BaseItem`, `BaseEquipment`, usable/weapon/armor interfaces |
| `Items/Materials`, `Items/Fabrics` | `Material` {Wood, Bronze, Iron, Steel} with multipliers 0.5/0.75/1/1.5, `Fabric` {Cloth, Leather, Hardleather} with multipliers 0.5/1/1.5, `MadeOfMaterial`/`MadeOfFabric` | Demo-only |
| `Items/Blueprints/` | `MaterialItemBlueprint`, `FabricItemBlueprint`: like `GenericItemBlueprint` plus a weighted material/fabric roll; ctor `(Guid, cond, qual, material)`. They use the same enchantment fallback. `PoolItemBlueprint` draws any type of an `ItemPool`, with each as likely, and takes a material or fabric table for the types that need one. When it rolls a rarity, it only draws the types that accept an enchantment of that rarity, if any does. `BanditBlueprint` and `CitizenBlueprint` each define their own material/fabric weight tables | `ItemBlueprint` |
| `Items/Enchantments/` | `BaseItemEnchantment` → Arcanist (on-hit magic damage), Gilded (value only), Warding (+magic/phantasmal res, armor only), Archmage (+spellpower, armor only), Scouting (+1 vision range, any equipment) | `ItemEnchantment` |
| `Skills/Abilities/` | `SparkAbility` (Red, tile target, range 3, magical attack; also fire to craft, for what casting it costs), `RottingFeastAbility` (Black, item target: ingredient, basic food or dish → heal + `RottenMatter`; not drinks or rotten food), `MysticAugmentAbility` (Blue, item target: +quality to potions/wands), `BerrycraftAbility` (Green, self: random berry) + one event each | `CharacterAbility` + target interface |
| `Worlds/` | `WorldGenerator`, `MapLoader` + Ogmo DTOs; `MapGenerator` and its procedural implementations, `OverworldGenerator`, `TransitionPlacer` and `MapExit` (§5.4), `MapPopulator` (§5.2), `Lindernix` (the places that the people of the city use: posts, houses, passages and destinations, and the numbered `CityPlace`s of the map board, which go with the tiles of the level; and `IsWanted`, the one rule of who the city doesn't serve); `OldMapGenerator` is unused | – |

**Typical item definition.** A concrete class passes fixed stats to its category base:

```csharp
public class LongSword : BaseSword {
    public LongSword(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, material, 1.6f /*weight*/, 94 /*value*/, _bodyParts, 70 /*sp*/, 41 /*dmg*/) {}
}
```

`BaseMeleeWeapon` holds the formulas: hit = MeleeHit + skill; crit = MeleeCrit + 0.25·skill; damage = adjusted base × material multiplier.

### 5.2 World generation (`Worlds/WorldGenerator.cs`)

1. Creates one hero per player name (`Generate()` makes a single `Hero "Potamia"`; `Generate(playerNames)` any number, at least one), 100 HP, with hard-coded skills, gear (`ItemGenerator`) and 500 gold. Each starts with its short sword equipped.
2. Builds `WorldProperties` by **scanning all loaded assemblies** for concrete `CharacterAbility`, `ItemEnchantment`, `Item`, `HumanoidBlueprint` and `Recipe` types. Each is instantiated with a parameterless constructor (items are only collected as types).
3. `MapLoader.LoadMap("ConsoleRoguelike.Demo.Files.Ogmo.Levels.Lindernix.json", world)`:
   - Reads the **embedded resource** and deserialises it with Newtonsoft into `OgmoLevel`.
   - Layer `"Tiles"`: `data2D[row][col]` → `(Tile)index` (−1 → 0).
   - Layer `"TileInhabitants"`: entities `"Humanoid"` (built via `WorldProperties.HumanoidBlueprints`), `"Signpost"`, `"MapBoard"` and `"BankVault"`. Type names are resolved by simple name within the assembly whose name contains `"Demo"`. Positions are pixel coordinates / (8,16).
4. Adds the castle dungeon, whose entrance is at the back of the keep, at the end of its carpet (63,8), and is left at (63,9).
5. `OverworldGenerator.Surround(lindernix)` places Lindernix at the centre of a 3×3 grid of maps, all 128×64 and connected by their borders. The other 8 are random forests, each with the entrance to its own cavern. The outside of the grid is closed.
6. Places the first hero at (8,34), inside the west gate, and the others at the free tiles nearest to it, in the order of the names.
7. `MapPopulator` places the NPCs: in Lindernix, the town crier's post is where the level has him, and there are 10 sentries at their posts, 10 patrols outdoors and 15 citizens, men and women, in the four houses, each one saving where it started as its home; 10 guards in the castle; 4–6 wolves, 4–6 bunnies and 1–2 bandits in each forest; 7–12 giant rats and 2–3 wolves in each cavern. Except the sentries and citizens, each one goes to a random tile of the largest connected area, at 10 tiles or more from where the player can arrive (transitions, connected borders, its starting position). Bunnies are also placed at 12 tiles or more from any wolf. Guards and bandits get a random male first name, as their Spanish words are masculine, and citizens one of their gender.
8. `SetMap`, `Initialize`.

**Lindernix** is a walled city with a river, the castle with its moat, a central plaza with a fountain, a park, four houses, a farm, the five shops (Rickard's armory, Ilvana's apothecary, Arbolo's emporium, Crystalys' pantry and Voldo's jewellery), Marla's inn, Aldric's bank with its vault, the map board and the town crier at both sides of the fountain, premises for rent and 13 signposts. Every walkable tile can be reached from the start, each trader is alone in its building and is talked to from the front of its counter, and every border tile leads to a forest but the corners and the 8 of the river. `MapLoaderTests` and `WorldGeneratorTests` check those rules.

Rickard stocks 40 arrows and 40 bolts alongside his existing supplies. Bows require arrows and crossbows require bolts. The starter equipment shop offers 20 of each. Each ammunition unit is an ordinary restorable item, grouped by item type in inventory lists. See [RangedAttacks.md](Plans/Completed/RangedAttacks.md) for the damage balance, attack formulas and implementation checklist.

### 5.3 AI

`Characters/AI/`. An NPC owns a `CharacterAI`: a list of `AIBehavior`s, from the most to the least important. The first one that returns an action decides, and if none does, the NPC passes. `BaseNpc` connects it with the humanoids, and `BaseAnimal` with the animals. `CharacterAI.OnPlayerLeftMap` tells the behaviors when the player leaves the map.

| Type | What it does |
|---|---|
| `DetectionRule` | A kind of character to react to (a condition), and how close it has to be in a straight line. Without a distance, it is enough to see it. |
| `CharacterDetector` | Combines several rules. `Detect` returns the matching characters in sight, plus any the NPC is hostile to (its enemy factions included), starting from the nearest one. A detector without rules reacts only to the NPC's enemies and to whoever it is personally hostile to. |
| `AttackBehavior` | Chooses the nearest detected target it can reach or shoot. With a main-hand ranged weapon it shoots when the ranged action validates, otherwise it follows the target and attacks when adjacent. It **keeps its target** even if another one comes closer, and only switches to whoever attacks it. If it loses sight of the target, it goes to where it last saw it and gives up if it isn't in sight from there. If the way is blocked it waits, and chooses again after 3 actions. With `canMove: false`, it can attack an adjacent target or fire a valid ranged shot from its position. |
| `FleeBehavior` | Runs from the detected characters: of the tiles within 8 steps, it heads for the one that takes them the longest to reach. It stays if there is nowhere better. |
| `RoamBehavior` | Walks to a random tile 8–15 steps away, then to another one. It never stops at a door or a transition. For guards, it doesn't walk through transitions either. |
| `HuntBehavior` | Goes after the players it is hostile to, knowing where they are in its map without seeing them. It keeps no state. All the hunters of a map share one distance map to them (`HuntingDistances`), which ignores characters, and each looks up to 12 steps around itself for the way past whoever is blocking it. It never steps on a transition. |
| `StrollBehavior` | Walks to a random tile of another of its places, pauses and goes to another one, around whoever gets in the way. It never pauses in a door, in a passage (gates, drawbridge) or next to a door, and makes room when it is trapped, so two who cross in a door don't wait for each other forever. It never steps on a transition. |
| `ReturnToPostBehavior` | Stands at its post, and walks back to it when it isn't there. |
| `WaitWhileHostileBehavior` | Stays where it is while it is hostile to anyone on its map. |
| `AnnounceBehavior` | The town crier's remarks, from its post: 10% each round, at least 100 rounds after the last one, while a player is within 12 tiles (through walls) and nobody of the party is wanted. Never the same line twice in a row, nor one about someone who died. |
| `WanderBehavior` | Stays still most of the time, and sometimes takes a random step. |
| `WalkingDistances` | The walking distance from one or several tiles to the ones around them, optionally avoiding transitions, or ignoring characters. Used to flee, roam, hunt, stroll and return to posts, where the destination isn't known beforehand. `AttackBehavior` uses `TileMap.FindPath` instead. |

| NPC | Behaviors | Reacts to |
|---|---|---|
| `Bandit` | attack, roam | Its enemy factions in sight: `Citizen` and `Player` |
| `Guard` (the castle's) | attack, hunt, roam | Its enemy faction in sight (`Criminal`), and the factions that the `Citizen` faction is hostile to |
| `PatrolGuard` | attack, hunt, stroll between the gates, plaza, park, streets and courtyard | Its enemy faction in sight (`Criminal`), and the factions that the `Citizen` faction is hostile to |
| `SentryGuard` | attack, hunt, return to its post | Its enemy faction in sight (`Criminal`), and the factions that the `Citizen` faction is hostile to |
| The traders (`BaseTrader`), innkeeper and banker included | attack without moving | Only who attacked it |
| `TownCrier` | flee, wait while hostile, announce, return to its post. So it only goes back when it isn't hostile to anyone on the map, which for a player is after the party left it | Only who attacked it |
| `Citizen` | flee, stroll between its home, the plaza, the park and the streets (only with a home) | Only who attacked it |
| `Wolf` | attack, roam | Its enemy faction in sight (`Prey`), and anyone that isn't from the `Wilderness` within 5 tiles |
| `GiantRat` | attack, wander | Anyone that isn't from the `Wilderness` within 2 tiles |
| `Bunny` | flee, wander | Anyone that isn't a `Prey` within 5 tiles |

`RoamBehavior`, `WanderBehavior` and `StrollBehavior` receive their `Random`, so the tests can fix the seed. The other behaviors are deterministic. Routes and pauses aren't saved, as the rest of the AI's state.

Guards never step on a transition, or fighting on the castle's entrance would close it (`AttackBehavior` and `RoamBehavior` have an option for it, which other NPCs don't use).

### 5.4 Procedural maps (`Worlds/MapGenerators/`)

`BaseMapGenerator` implements `MapGenerator` (`TileMap Generate()`). Generators receive the size and a `Random`, so the same seed always produces the same terrain and resource node positions, and throw if the size is too small. Every generated map is closed by its border (except the open borders of a forest), has its unoccupied walkable tiles connected, and is generated before items, characters and transitions are placed. Forests create resource node inhabitants through `CreateMap`.

| Generator | How it works | Result |
|---|---|---|
| `CavernMapGenerator` | Scattered nodes connected by a minimum spanning tree plus some loops, carved by wandering tunnels. Then, where tunnels merged into blocks of 4×4 or more, a tile is filled if nothing gets disconnected or left 1 tile wide. | Passages almost always 2–3 tiles wide |
| `CastleMapGenerator` | Recursive splits with alternating direction, where every split line is a hallway. The areas left are rooms with 1 or 2 doors to a hallway, and pillars in the large ones. Retries layouts with few rooms. | About 26 rooms in 100×50 (at least 15 in practice) |
| `ForestMapGenerator` | The given borders are left open (walkable except their corners). Dense underbrush closes the others. Two layers of `ValueNoise` place trees, with boulder clusters and occasional short, interior rivers with bridges. Pending trees block terrain connectivity checks, then become inhabitants on forest floor. If obstacles isolate a bridge, bank or open border, the generator clears a connecting path. | Connected clearings and thickets, trees that can be harvested to open ground, and fishing spots on river tiles |

`TransitionPlacer.PlaceExit()` chooses where to put each exit of a generated map and returns a `MapExit` (the exit and the tile next to it where the player arrives). The player can't walk past a transition without taking it, so exits are only placed next to a wall where they don't cut the way between other tiles, never on a door nor on the borders of the map, and as far as possible (in walking distance) from the previous ones. `PlaceRandomExit(minimumBorderDistance)` chooses any valid place instead. `MapExit.ConnectWith` creates the transitions between two exits.

### 5.5 Crafting content

| # | Recipe | Ingredients | Sources | Known by |
|---|---|---|---|---|
| 1 | Cooked Meat | Raw Meat | Fire | Start |
| 2 | Water Flask | Empty Flask | Water, only nearby | Start |
| 3 | Campfire Kit | 2 logs | – | Start |
| 4 | Torch | 2 logs | Fire | Start |
| 5 | Meat Stew | Raw Meat, 4 of any vegetable | Fire, water | Its item (innkeeper) |
| 6 | Beer | Hop, Yeast | Water | Its item (innkeeper) |
| 7 | Blue Potion | 3 Blue Berries, Empty Flask | Water | Its item (alchemist) |
| 8 | Short, Long and Great Sword | 2, 3 and 5 ingots of one metal | Anvil | Swords 5, 15, 25, or its item (blacksmith) |
| 9 | Wand of Sparks | Inert Wand, 1 Red Mana | – | Red Magic 10, or its item (magic merchant) |
| 10 | Cooked Fish | 1 Small Fish or Big Fish | Fire | Start |
| 11 | Bronze Ingot | Copper Ore, Tin Ore | Anvil, fire | Start |
| 12 | Iron Ingot | 2 Iron Ore | Anvil, fire | Start |
| 13 | Steel Ingot | 2 Iron Ingots, 2 Coal | Anvil, fire | Start |

- **Stations**: the hearths, the river and fountain, and Rickard's anvil. The inn has a water tile at (98, 38), next to its hearth, so a stew can be made there without carrying either.
- **Found**: each recipe trader has a copy of its recipes for every player, as stock never comes back. 5% of bandits carry one and each cavern has one on the floor. Wood, fish and raw minerals are collected by gathering.
- **Values aren't balanced yet.** Buying an inert wand and selling the crafted one is profitable (the plan's §7 has the numbers).

### 5.6 Gathering content

`BaseResourceNode` in `Demo/Inhabitants/Resources` has seven concrete types. Trees occupy forest floor and block movement and vision. Copper, tin, coal and iron veins are placed by `MapPopulator` on accessible cavern walls, leaving the wall when depleted. Small and big fishing spots occupy river water, leaving water when depleted. A forest has a 40% chance of containing rivers, with one to three wholly interior channels and crossings. Trees use the forest's original density. Caverns get 8–16 deposits and fishing spots favor small fish at 75%. There are no gathering nodes in Lindernix or loose logs or ingots in generated wild maps.

`Pickaxe` and `FishingRod` are `BaseGatheringTool` items. Axes, swords and daggers declare a woodcutting capability. Bronze is a new equipment material with a 0.75 value/damage multiplier and a gathering quality bonus of 5 (wood 0, iron 10, steel 20). The four raw minerals are ingredients, while `BronzeIngot`, `IronIngot` and `SteelIngot` are the forgeable ingots. Raw fish use `BaseFoodIngredient` and the shared `Fish` group, and `CookedFish` is basic food.

Bob (`GeneralTrader`) occupies the formerly vacant shop north of the avenue near the western gate, with a sign, town crier information and a `CityPlace.GeneralStore` map marker. His finite stock guarantees gathering tools, wood logs, copper/tin/iron ore, coal, three ingot types and torches. `StarterCharacters` also offers an iron pickaxe, a wooden fishing rod and axes. Their material and prices are reproduced from the normal starter offer generation.

---

## 6. ConsoleRoguelike.Application

### 6.1 Composition & navigation

- **`Sessions/`**: the game being played, as the screens see it. `GameSession` (interface) exposes the `World` to show, the `Hero` (the player character controlled on this machine; screens use it wherever they need "the hero", since a world can have several players), `IsMyTurn`, `IsAway(player)`, `Update(eventBag)` to play or receive what happened: turns until the hero has to act, or ticks (it returns whether the world may have changed, even without events, such as another player passing), and `SubmitAction(action)` to send the hero's next action. When the hero can't act the action isn't sent and `OnActionRefused` is raised, which is only logged in turn-based time. Its other events: `OnInvalidActionResult`, `OnWorldReplaced` (a resync replaced the whole world), `OnPlayerConnectionChanged(player, connected)` and `OnDisconnected(reason)`. `GameSessionExtensions.IsWaitingForLivingPlayers()` tells whether every living player is away, so the game waits (§11.1). Screens, states and commands never call `GameEngine` or `Hero.SetNextAction` themselves (see [Plans/Multiplayer.md](Plans/Completed/Multiplayer.md)). The screens that need the hero but not the session (`SkillsScreen`, `DialogScreen`, the item-target screens, `ListDetailsScreen`) receive it in their constructor. It also exposes the `TimeMode`, `SetTimeMode` and the hero's `QueuedAction`; `GameSessionExtensions` has `IsContinuous`, `IsActionQueued` (passing doesn't count, as it is the same as doing nothing) and `CancelQueuedStep`.
  - `NetworkGameSession(client)`: the session of every real game, around a `GameClient` (§11.1). Its world is the client's replica, and it follows the client when a resync replaces it. It keeps showing that world after the game ends and the client lets it go. `IsMyTurn` is the client's, and false once the connection is lost. A rejection of an invalid action is reported with the action that was sent; any other rejection as refused. `OnDisconnected` is raised once.
  - `LocalGameSession(world, logger)`: a game with its own `GameEngine` and no server, for a world with exactly one player. The game doesn't use it any more; the UI tests do, because it plays synchronously. It has no clock: `Tick()` makes the next `Update` play a tick.
  - `OnlineGame`: a game through a server and the client playing it, in its three forms (`PlayerRole`): `CreateSinglePlayer` (a server on an `InMemoryTransport` that accepts everyone; joining starts the game at once), `CreateHost(port, bans, logger)` (a server on a `CombinedTransport` of an in-memory transport for the host's own client and TCP on `0.0.0.0:port`, with the host's `HostJoinRequests`; a port in use throws `SocketException`), and `CreateGuest(address, port, logger)` (a TCP client). `JoinAsync(name)` joins with the build fingerprint of the game's assemblies (`BuildFingerprints`). `GetSession()` creates the session the first time and `EndSession()` lets it go when the game ends. `LeaveAsync()` disconnects a guest, and for the host stops the server ("The host left"). The default port is 47700. A hosted game is announced on the local network by a `DiscoveryResponder` (`Discovery`): "Ana's game", with an id of its own, the protocol version and build, the lobby's player count, the maximum, its TCP port and whether it is in the lobby, read from the server's last lobby when asked. If the UDP port can't be listened on, the game is still hosted and can be joined by address. `IsCompatible(announcement)`: the same protocol version and build. Saves: `CreateSaveFolder(directory)` is the `SaveGameFolder` of this build (§11.5); `SaveAsync(name, folder)` saves the server's world between two turns or ticks (only the host or single player, who run the server; the player names are read from the client's world on the game thread); `SetClockPausedAsync` is for the single player's pause menu. `CreateFromSave(save, port, bans, logger)` restores the saved world and plays it alone if it was a single-player save, or hosts it otherwise (`LoadedSave`), to be joined with the save's `HostName`.
- **`Screens/ApplicationScreen.cs`**: the whole application, one screen at a time: `StartMenuScreen` (N new game, L load game, H host, J join, Esc exit, I next language, which creates the menus again), `LoadGameScreen` (the saves, newest first; a single-player save is loaded behind the `WaitingScreen` and played alone, any other is hosted on the port and goes to the lobby; a save from another version, or a port in use, is reported on the list), `HostScreen` (name and port), `JoinScreen` (the games found on the local network, with their host's address and port, players, whether they are in the lobby or playing, and "Another version" when they can't be joined; Up/Down chooses one and fills its address and port. Then name, address, port; "Waiting for the host to let you in..." while the host decides), `WaitingScreen` (while a single-player world is created, Esc cancels), `LobbyScreen` and the game's `RootScreen`. Connecting and the server's messages happen on other threads, so nothing touches a screen from them: `Update` looks at the pending join task, and in the lobby (or while waiting) calls `GameClient.Update` until the world arrives. What a `RootScreen` asks for while it is being updated (restart, leave, disconnected, world replaced) is deferred to the end of `Update`. A save asked from the `RootScreen` is written by `OnlineGame.SaveAsync`, and its result ("Saved as 'name'" or why not) is shown on the `SaveGameScreen` once the task completes; on exit a save being written is finished first. A failed join shows why on the screen it came from (`MenuInput.GetRejectionText`, `ErrorTexts`). While the join screen is shown a `LanGameFinder` searches the local network, and its games are given to the screen every frame; leaving the screen stops it. The `DiscoverySettings` (UDP port 47701 by default) are passed to hosted games too. A lost connection goes back to the start menu with the reason. After a game over, single player starts a new game on the same server, and the others go back to the lobby with the same players. Resyncs create a new `RootScreen` for the same session. A `RootScreen` or `LobbyScreen` that is removed is disposed with every surface in it, on the game's thread, so their textures aren't left to the garbage collector's finalizers (that made the process hang when closing after a second game). Joining a single-player game already starts it, so the waiting screen doesn't ask again. The visible screen is focused, as `RootScreen` does with its own screens.
- **`Screens/Menus/`**: `BaseMenuScreen` (a full-screen `MarginContainer` with centred buttons, text fields with a title, and a status line; Tab and the arrows move between fields; every button has a key), the menus above, `MenuInput` (name and port checks, rejection texts), `LobbyScreen` (the players in their slot colours, Host / Ready / Not ready, Away, "(you)"; a guest toggles ready with R; the host starts with Enter once everyone else is ready (on a dedicated server, the player leading the lobby, `IsLobbyHost`, which can change while the screen is shown: both buttons exist and only the one that applies is visible), sees this computer's addresses and the port with a firewall note, the join requests, and the bans, removed with Up/Down and Delete), `JoinRequestsScreen` (the host's panel: name and address of each player asking to join, F1 accept, F2 reject, F3 ban the first one), `PauseMenuScreen` (Esc resume, S save for the host and single player, L leave; the host, "End the game for everyone", and single player confirm with Y/N first) and `SaveGameScreen` (over the map: the save's name, checked with `SaveGameFolder.IsValidName`, and how saving went). With a loaded save, the host's lobby also says which players can join, and Start stays disabled, saying why, until someone chose a living character (`LobbyState.SavedParty` tells who is dead).
- **`Screens/RootScreen.cs`**: composition root and screen router. Takes the `GameSession` (`Session`, and its `World`), the `PlayerRole` and, for the host, the `HostJoinRequests`. Owns `EventPresentationEngine`, `MainScreen` and every top-level screen (Inventory, Loot, Stealing, Buy, Sell, Deposit, Withdraw, the amount of gold, map board, Skills, item-target screens, game over, pause menu). Subscribes to their C# events and translates them into `Session.SubmitAction(...)` or screen switches (`SetActiveScreen`, `OpenInventory`, `OpenBuyScreen(trader)`, `OpenStash(banker)`, `OpenVault(vault)`, `OpenMapBoardScreen(board)`, `OpenPauseMenu()`, which keeps the map visible behind…). The inventory, loot and stealing screens receive the session in their constructor; the others reach it through `RootScreen.Session`. From the session it logs "It's not your turn", players leaving and coming back, and once each time that the game starts waiting for a living player (`TellIfWaiting`, also from `MainScreen.UpdateUI`), and raises `OnDisconnectedSignal` and `OnWorldReplacedSignal`; `DetachFromSession()` stops listening. As soon as the world changes, before its events are presented, and again when they end, `OnWorldUpdated()` keeps the screens up to date, since others play outside this player's turn and the screens other than the main one take keys while events are presented. It closes the open screen whose subject is gone (a loot pile taken or left in another map, a trader, stealing target, vault or board that left the map, or anything when the hero died), and otherwise lists its items again with `RefreshItems()` or `RefreshStock()`, keeping the selection of what is still there. Stealing also closes when the party travels, as an ally who was being stolen from travels too. When the hero died or the party travelled, any state other than `DefaultState` ends, also under another screen: its positions are of the previous map, or the hero has none. Otherwise it tells the state (`MainScreenState.OnWorldUpdated()`), so `TileTargetItemState` cancels targeting with an item that is gone. When a screen or state closes like that, `MainScreen.IgnoreHeldKeys()` ignores the keys until the ones held then are released, as the keys of the menus also move the hero. `CharacterChangedMapEventPresenter` does the same for who was taken along by a traveller, and `ApplicationScreen` when a resync replaces the screens. Who travels keeps walking with the key held. The host's `JoinRequestsScreen` is drawn over the top right of the map while someone is asking and the main screen is active; its keys work even while events are presented. Signals: `OnRestartSignal` (after the game over), `OnLeaveSignal` (pause menu), `OnSaveSignal(name)` (the `SaveGameScreen`, opened from the pause menu with `OpenSaveGameScreen()`).
- **`Screens/RootScreen.cs`**: composition root and screen router. Takes the `GameSession` (`Session`, and its `World`), and owns `EventPresentationEngine`, `MainScreen` and every top-level screen (Inventory, Loot, Stealing, Buy, Sell, Skills, item-target screens). Subscribes to their C# events and translates them into `Session.SubmitAction(...)` or screen switches (`SetActiveScreen`, `OpenInventory`, `OpenBuyScreen(trader)`…). The inventory, loot and stealing screens receive the session in their constructor; the others reach it through `RootScreen.Session`.
- **`Screens/Main/MainScreen.cs`**: contains `MapScreen`, `InhabitantInfoScreen` (name, resources and factions of a character, with the food only for the player, whether it is hostile to the hero, and for players whether they are dead or away; with other players, its bottom line says whose turn it is in that player's colour, "Your turn" or "Bo's turn", or "Waiting for players" while the game waits, and nothing once every player is dead, when the turn queue can be empty) and `LogScreen`. When an update has no events but changed the world, it refreshes the map and the panel (`UpdateUI`). Runs the game loop (§2.2) and holds the current **`MainScreenState`** (State pattern): **How time passes**: the panel always shows the mode, with the button that switches it, and the speed ("[F1][F2] Speed 1"); F2 (faster) and F1 (slower) work where Tab does. The panel only changes the controls whose content changed, and the map draws its terrain again only when the camera, the tiles or the visibility changed, as both are updated with every update. In continuous time there are no turns, and the line over the mode says whether an action is queued. Tab (before the presentation gate, and only on the press) and the button work from the map, also while targeting or looking, but not in a conversation nor with another screen open. **In continuous time** `Update` presents events in the frame they arrive, also for a dead spectator, and catches up, applying and presenting one update after the other for up to 8 ms of the frame. Presenting doesn't block input then (`RootScreen.IsInputBlocked`). While something that takes time is still presented at the end of a frame, as the melee animation (0.15 s, which the presenter waits for), the session is told (`GameSession.SetPresenting`) so the server's clock waits. A mode that changed without its event is also told in the log: it is the server's way out of a failed tick.
  - `DefaultState`: key bindings. WASD → `WalkCommand`, Space → `PassCommand`, G → `PickUpItemsCommand`, I → inventory, Q → skills, C → crafting, T → `StealingState`, F → `AttackState`, H → `GatherState`, +/- zoom, Esc → pause menu (Tab is handled by `MainScreen`, for every state). They all work outside the hero's turn too: the actions are then refused by the session. While the hero is dead (not on the map) only the zoom and Esc work. Esc cancels targeting. `MainScreen` enters `LookAtState` from `DefaultState` while either Shift key is held and returns to `DefaultState` when both are released.
  - `LookAtState`, `StealingState`, `AttackState`, `TileTargetAbilityState`, `TileTargetItemState`: cursor-based tile selection. `GatherState` shows the chosen tool, yield, wear cost and possible quality range. Clicking an adjacent resource node submits a gathering action. `AttackState` uses the main-hand ranged weapon if equipped and otherwise selects melee. The right panel displays the effective hit chance after dodge, probability of a critical hit and expected damage for the hovered target using the rules' attack prediction. It refreshes with world changes and shows validation failures for an attack that cannot be performed. Walking into an enemy still selects melee.
  - `DialogState`: wraps a GameRules `Dialog` + `DialogScreen`, and closes (`OnWorldUpdated`) when the speaker isn't on the map any more. It only follows the choices of its own hero (`ConversationChoiceExecutedEvent.Character`) with its own speaker, as every player receives everyone's; choices → `ExecuteConversationChoiceAction`, except Rest, which opens `RestHoursScreen` and submits a `RestAction` with the chosen duration; Bye/Trade/Stash choices are handled after execution. The crier's dialog also closes when the hero becomes wanted. Outside the hero's turn Bye, Trade and Stash are handled here without an action, since they change nothing in the world. Through a server, the choice is executed on the server's copy of the dialog, so `AfterChoiceExecuted(dialog, choice)` takes the page from the dialog in the event. In continuous time the choices that don't change the world (`ChangesWorld`) are executed on its own dialog at once, without the server. Opening it cancels a queued step, as opening the loot, trade, stash and stealing screens does.
- **`MapScreen`** keeps its **own mirror** of inhabitant positions and item containers. It is updated only by presenters, so the view lags the model until events are presented. Camera/zoom logic lives here. It takes the session: players are drawn in the colour of their slot (their place in `World.Players`, the lobby order) and an away player's glyph gets the away marker, a `CellDecorator` drawn over the cell (§6.3). The camera follows the session's hero (or, while it is dead, another player on the map) and stays inside the map borders, plus one cell at the borders connected with other maps, where an arrow (`MapBorderIdentityProvider`) marks each seen tile from which the player can walk out. On an axis where the map is smaller than the viewport, the map is centred and the cells around it stay empty. It also knows the position under a still mouse (`HoveredPosition`), so the panel follows who walks under it, and whether the occupant of a cell of the screen changed less than 40% of a default tick ago (`OccupantJustChanged`): in continuous time the targeting states refuse such a click and stay, to click again. Both go by cell, so zooming forgets them.
- **Animated tiles** (`MapScreen`): a `TileIdentity` can have `Frames` (glyphs) or `FrameColors` (foreground colors) that cycle every 400 ms. Water cycles glyphs 290, 302 and 303, while hearths cycle flame glyphs 275, 304, 305 and 306 with four warm colors. `Update` redraws only the animated cells in sight from the last `DrawMap`, applying the cached lighting. Explored tiles retain their base symbol and explored color. Animation is presentation-only and independent of turns, saves and networking.
- **Fog of war** (`MapScreen`): hidden tiles are empty. Explored tiles use the identity's `GetExploredGlyph()`: the same glyph and colour at 50% alpha over an opaque black cell (over a transparent one SadConsole applies the alpha several times and the glyph is almost black). Characters and item piles are drawn only in visible tiles, and stationary inhabitants (including resource nodes, signposts, the map board and the vault) also in explored ones. The visibility is read from the `TileMap`, not mirrored. `SetMap`, called by `CharacterChangedMapEventPresenter`, reloads the whole mirror from the new map. The targeting states only show known inhabitants when hovering, and deaths and melee attacks out of sight are not presented.

### 6.2 Commands (`Commands/`)

`Command.Execute(World, RootScreen)`:

- **Travelling** (`RootScreen.OnWorldUpdated`): whoever was taken along is told by whom, and everything open closes except the pause menu and naming a save, the inventory, the skills and choosing an item included, also for the traveller. When time becomes turn-based, as when something closes by itself, the held keys are ignored until they are released.
- `WalkCommand(delta)` decides by what occupies the target tile. Signpost → `ReadSignpostAction`; MapBoard → its screen, also for who is wanted; BankVault → the stash, only without a banker on the map and not for who is wanted (otherwise "is in your way"); Headstone → `ResurrectAction`; character of one of the hero's enemy factions (`hero.IsEnemy`), or hostile to the hero (`IsHostileTo`: the hero's faction is one of its enemies, it is personally hostile to the hero, or it is a guard following the city's hostility) → `MeleeAttackAction`; the town crier for who is wanted → only "doesn't want to talk to you" in the log; character with conversation → `DialogState`; any other character → nothing, only "is in your way" in the log (attacking it takes `AttackState`), even if the hero is personally hostile to it; a campfire → only "is in your way", as putting it out takes `AttackState`; a resource node → the gathering key hint; other `Attackable` → attack; empty → `WalkAction`.
- `PassCommand` → `PassAction`.
- `PickUpItemsCommand` → one item: `LootItemsFromTileAction`; several: open `LootScreen`.

Commands send their actions with `rootScreen.Session.SubmitAction`. Other screens send actions themselves, through the session too (drop/equip/use/buy/sell/steal/loot/cast).

### 6.3 Identities (`Presentation/Identities/`)

An **identity** is the presentation data for a rules concept: glyph symbol (index in `Fonts/DefaultFont.png`), colours, and the keys of its texts (`NameKey`, `DescriptionKey`, `TemplateKey`...). The texts are in the language files (§6.8). Properties such as `Name` ask `GameTexts` each time, so the identities don't depend on the language.

- **`GameIdentities.Instance`**: static singleton that loads 29 embedded JSON files from `Files/Identities/` into `*IdentityProvider`s.
  - `Players.json` → `PlayerIdentityProvider`: the colours of the 8 player slots (the first, white, is the hero's own colour, so single player looks as before), and the away marker, glyph 297 (a small "z" in the top-right corner of the cell, drawn into `DefaultFont.png`) in yellow. `GetSlot(world, player)` is the player's index in `World.Players`.
  - `Misc.json` → `MiscIdentityProvider`: what has an identity without fitting in any other file, keyed by the Application enum `MiscElement`. Each one has a name, a description (in `misc.ftl`), a glyph and a colour. `Turn` (glyph 274, the yellow lightning) marks the actions that consume the turn in the costs of the details screens; its name and description aren't shown yet.
  - **Enum-keyed** files: Tiles, MapBorders, Skills, Stats, CharacterResources, Attributes, Factions, BodyParts, ItemCategories, DamageTypes, Resistances, Materials, Fabrics, SignpostMessages, CrierAnnouncements, CityPlaces, RecipeCategories, CraftingSources, TimeModes (the name, the color and the log's texts of who switched). Several providers verify that every enum value has an entry.
  - **Type-keyed** files: Items, Abilities, OnHitEffects, ItemEnchantments, TileInhabitants, ConversationPages, ConversationChoices, Recipes (which usually use the texts of their product), IngredientGroups. `ItemIdentityProvider.Get(Type)` is for what recipes ask for, as there is no instance. JSON keys are *simple class names* resolved by reflection in the Demo assembly. TileInhabitants also looks in GameRules, for `Headstone` (glyph 158, bright purple).
- Custom converters: `ColorJsonConverter` (`[r,g,b]` → `Color`), `ColorListJsonConverter` (a list of them) and `DescriptorJsonConverter` (`{Type, TemplateKey}` → descriptor instance by class name).
- Providers index dictionaries directly, so a missing identity throws `KeyNotFoundException` at runtime.

> When adding a tile, item, ability, etc. its identity JSON entry must be added too (see `CLAUDE.md`), and its texts in every language ([Localization/Guide.md](Localization/Guide.md)). An identity-completeness test is a high-value, cheap test (§8).

### 6.4 Descriptors (`Presentation/Descriptors/`)

Renderers of the texts that depend on an element. Each one has the key of a template in the language files. `Descriptor.GetDescription(character, element)` validates the element type (`InvalidDescriptorElementException`) and asks `GameTexts` for the template with the values of `GetArguments` (`{ $scaledDamage }`…). Resource symbols are written in the template itself (`{ RESOURCE("Hp") }`). Concrete descriptors exist for abilities (Spark, MysticAugment, RottingFeast, Berrycraft), items (Food, Berry, ManaPotion, Wand), on-hit effects and conversations (`RestChoiceDescriptor` writes the price of a bed), plus a generic passthrough.

### 6.5 Event presentation (`EventPresentation/`)

- **`EventPresentationEngine`**: queue of `Event`s. Presenters are discovered by **scanning all loaded assemblies** for `IEventPresenter` implementations. An event is matched to `EventPresenter<T>` by its **simple type name** (`typeof(T).Name`, kept in a dictionary when the presenters are found; no inheritance fallback; events without a presenter are skipped). The presenter is created via `Activator.CreateInstance(type, evt)`, then `Start(rootScreen)` → `Update` until `Ended` → `Dispose`.
- **Presenters** (`Presenters/`, ~35): one per event. Attacks are reported before their consequences (death, hostility). Most write a log line built from identities or update the `MapScreen` mirror (walk, death, item containers, melee animation).
- **Coreographies / Audiovisuals**: a sequencing framework (`SerialCoreography`, `ParallelCoreography`, `WaitAudiovisual`, `CustomInstantAudiovisual`). Nothing uses it yet, so it is excluded from testing (§10).

### 6.6 Secondary screens

All derive from `MarginContainer` (bordered `ScreenSurface`). Scrollable lists, details panels, and the message log share its right-margin scrollbar. `MarginContainer.SetScrollbar` takes the current top row, visible row count, total row count and a callback that scrolls and redraws the contents. The shared `ScrollViewport` helper clamps row offsets, keeps a selected row visible during keyboard navigation, and registers mouse-wheel handlers on the relevant surfaces. The thumb can be dragged and clicking the track jumps to that portion of the contents. Scrolling keeps the current list selection intact. Clicking a control (a text field, a button) makes SadConsole focus the surface holding it, the container's `ContainedScreen`, which would leave the screen's own keys (Enter, Esc…) unhandled. So when the contained surface gets the focus, `MarginContainer` gives it back to the outermost `MarginContainer` around it, the screen that handles the keys.

- **`Screens/Lists/`**: generic two-level list framework `ListScreen<Parent, Child>` (expand/collapse, single and multi-selection, scrolling), columns (`ListColumn`), footers, details panel (`ListDetailsScreen` + `*DetailsWriter`s). Details scroll independently with the mouse wheel when their contents exceed the visible height, keeping their scroll position during updates to the same selection. `SetData` clears the selection and normally raises `OnSelectedRowsUpdated` if something was selected. Callers restoring a selection can defer the notification until restoration is complete.
- **`Screens/Inventories/ItemLists/ItemListScreen`**: base of the lists of items (inventory, looting, stealing, buying, selling). `SetItems(items, keepView)` groups them by type and, with `keepView`, keeps the expanded stacks and the selection of the items still there: opening a screen fills it from scratch, refreshing it keeps the view.
- **Inventories**: `InventoryScreen` (drop, equip/move/unequip, use; [E] is the first slot of an item, main hand or left finger, and [Shift+E] the second: the key of the slot it is in unequips it and the other one moves it there), `InventoryListScreen` (items grouped into `ItemStack`s by type), columns, item detail writers, item-target screens.
- **Trading**: `BuyScreen`/`SellScreen` with price columns from `Buy/SellItemsAction.Calculate*Price`. They list `GetItemsForSale()` and what the trader `Buys`. If the trader refuses service, `RootScreen.OpenBuyScreen` only writes it in the log, and `OnWorldUpdated` closes the open shop with the same message, as someone else of the party can commit the crime.
- **Banking** (`Screens/Banking/`): `DepositScreen` and `WithdrawScreen` (`BaseStashScreen`, on an `ItemListScreen` as trading): [B] moves the selection, [Q] switches and [G] opens the `GoldAmountScreen` over them, which takes digits and an amount above 0 and up to what there is when it is confirmed. `OnWorldUpdated` refreshes them with `RefreshItems()`, as the stash is shared, and closes them when the party becomes wanted.
- **Map board** (`Screens/MapBoards/MapBoardScreen`): every tile of the map at 5×10 pixels, with the numbers of `Lindernix.BoardPlaces` over them and their legend (`CityPlaces.json`). It only reads the tiles, so the fog doesn't change.
- **Stealing**: `StealingScreen` (lists `GetStealableItems()`), `StealChanceColumn` (uses `StealItemsAction` chance functions).
- **Looting**: `LootScreen` over a tile's `ItemContainer`.
- **Skills**: `SkillsScreen` groups abilities by skill and casting raises events routed by `RootScreen`. The details show the current level, any bonus, and the percentage of XP toward the next base level, or mastery at level 100. `RootScreen.OnWorldUpdated` refreshes the skill rows and details when the hero's skill values change, preserving the selection. `CharacterBaseSkillLevelChangedEventPresenter` logs a level-up for the controlled hero.
- **Crafting** (`Screens/Crafting/CraftingScreen`, [C]): every recipe by category, with known/total. A mark says whether it can be crafted, can't or is unknown. The details have the exact product, each requirement with what would be used, the cost, and for an unknown one how to learn it.
  - [F] crafts one for each press (key repeats don't count) and the screen stays open. [E] switches the cheapest or most valuable ingredients, [R] hides the unknown recipes and [V] shows only the craftable ones.
  - `OnWorldUpdated` refreshes it. What leaves the list doesn't pass its selection to another. It closes on travel and death, and opening it cancels a queued step.
  - `RootScreen` compares the known recipes after each update: a new one is marked "New" until selected (not saved), and one unlocked by skill is also logged.
  - In other screens: `CommonItemPropertiesWriter` shows "Crafted by" and "Already learned", and the inventory adds `UsedInRecipesWriter` ("Used in", only known recipes).
- **Conversations**: `DialogScreen`, `CharacterPortraitScreen`.
- **Game over**: `GameOverScreen`, opened by `AllPlayersDiedEventPresenter` when every player is dead. A player's own death only writes in the log, for the local hero, that another player can resurrect it (`PlayerCharacterDiedEventPresenter`). `HeadstoneRaisedEventPresenter` adds the headstone to the map mirror, and `PlayerCharacterResurrectedEventPresenter` swaps it for the player and logs it. It tells the player that they have died ("Your party has died" with other players). The button or Enter restarts ("[Enter] Back to the lobby" with other players), Esc exits. Restarting goes through `RootScreen.OnRestartSignal` to the `ApplicationScreen`, which starts a new game on the server (single player) or goes back to the lobby, with a new `RootScreen`, so nothing from the previous game is kept.
- **`Screens/Utils/`**: `ItemSelectionUtils` (flatten selection), `ItemPresentationUtils` (condition/quality colours, steal-chance string), `CharacterMutatorExtensions` (mutator text/colour), `ListDetailsWriterUtils` (control factories, and the cost line of the details screens: the turn's symbol first when the action consumes it, then the amount of every resource).

### 6.7 Utilities

- `Utils/`: `ColorExtensions` (`InvertColor`, `GetColorString`, `GetItemRarityColor`), `StringParsing` (`SetColor`, `Parse`), `StringAlignment` (Center/Left/Right), `StringSplit` (word wrap, and `Fit`, which ends a text longer than its place in "..."), `MathExtensions.Modulo`, a duplicate `IEnumerableExtensions`.
- `Shared/`: `Parent<T>` (list-framework interface) and `ColoredLabel` control. This folder is not related to the Shared project.

### 6.8 Localization (`Localization/`)

Every text the player sees comes from the language files, through `GameTexts`. How to add texts and languages is in [Localization/Guide.md](Localization/Guide.md), and the Spanish words are in [Localization/Glossary.md](Localization/Glossary.md).

| Type | Responsibility |
|---|---|
| `GameTexts` | The singleton everything asks: `GameTexts.Instance.Get("log-item-bought", ("item", name), ("price", 20))`. `SetLanguage`, `Languages` (found from the embedded folders), `GetLanguageName`, `GetGender`, and `FormatDecimal`, since decimals are written as the language does and not as the system. A text missing in the language is shown in English, and one missing in both as `[String key not found]`. Each problem is logged once, or throws a `LocalizationException` with `ThrowOnProblems`, as in the tests. |
| `LanguageTexts` | One language: its `.ftl` files read with [Project Fluent](https://projectfluent.org), through the `Linguini.Bundle` package. It is the only class that knows the library. Syntax errors and repeated keys throw when loading. |
| `LocalizedName` | A name used in a sentence, with its gender and initial. An argument called `item` gives the text `$item`, `$itemGender` and `$itemInitial`. Items, inhabitants and body parts create them (`GetLocalizedName`, `GetLocalizedFullName`). |
| `GlyphEncoder` | The font follows code page 437, not Unicode: `á` is the glyph 160. The texts of the files are converted when they are written, but not their arguments nor what their functions return, because the game's symbols are characters too. `Á Í Ó Ú` were added to the font, as glyphs 298 to 301. |
| `GameSettings` | `settings.json`, with the chosen language. Spanish by default. A file that can't be read or written is logged and never stops the game. |

- **Files**: `Files/Localization/<language>/*.ftl`, embedded, with the same names and keys in every language (`en` and `es`).
- **Symbols**: any text can have `{ RESOURCE("Hp") }` and `{ SKILL("Swords") }`, the coloured symbols of the identities.
- **Errors** (`Presentation/ErrorTexts`): the rules, the server, the saves and the connections tell which problem it is with a type or an enum, and `ErrorTexts` gives its text. Details from Windows or .NET go only to the log file.
- **Never saved nor sent**: texts are already converted to glyphs and depend on the language. Only names and codes travel, so players of the same game can use different languages.
- **Changing the language** is only possible in the start menu. The menus write their texts when they are created, so `ApplicationScreen` creates them again. The screens of a game are created with it.
- **Places of fixed size**: the texts are written to fit the screens, not the other way round, and `TextLimitsTests` checks it. Item names are made of several texts, so in the lists the ones longer than their cell end in "..." (`InventoryItemNameColumn`), and the details show them whole.
- The **dedicated server** (§13) and the logs are only in English.

---

## 7. Cross-cutting concerns that affect testing

### 7.1 Randomness (no seams)

| Source | Used by |
|---|---|
| `Shared.Rng` (static) | `BlueprintExecutor`, `GenericItemBlueprint`, `GoldPouchBlueprint`, `MaterialItemBlueprint`, `FabricItemBlueprint`, `PoolItemBlueprint`, `BaseJewelry` ctor (`StarterCharacters` replaces that resistance with one from the draft's seed, as the server creates each shop again), `BaseAnimal.OnBeforeDying` |
| `IEnumerableExtensions.Random()` (static) | `TileMap.GetRandomAdjacentTile`, blueprints (random concrete type / enchantment) |
| `new Random()` inline | `TileMap.GetRandomTilePosition`, `StealItemsAction.Perform`, `ThrowItemAction.Perform`, the AI of the NPCs, `BerrycraftAbility`, `ItemGenerator`, `OldMapGenerator` |

Until an injectable RNG is introduced, random behaviour can only be tested with range or statistical assertions, or with edge cases where the outcome is forced (e.g. a 0% or 100% steal chance).

### 7.2 Reflection & assembly scanning

- `WorldGenerator` scans **all loaded assemblies** for content types. Test fakes implementing `Item`, `CharacterAbility`, `ItemEnchantment` or `HumanoidBlueprint` will be picked up and must have the expected constructors. Duplicate `HumanoidType` keys throw.
- `MapLoader` and `GameIdentities` find the Demo assembly with `GetAssemblies().Single(a => a.GetName().Name == "ConsoleRoguelike.Demo")`, and `DescriptorJsonConverter` finds the Application assembly with `== "ConsoleRoguelike.Application"`. The match is exact, so test assemblies such as `ConsoleRoguelike.Demo.Tests` do not interfere. These lookups only see assemblies **already loaded** in the AppDomain. In the game `Program` loads Demo before touching the identities. In tests, the Demo assembly must be loaded before touching `GameIdentities` or `MapLoader`: `ConsoleRoguelike.Application.Tests` does it once with a `[ModuleInitializer]` (`Fixtures/DemoAssemblyLoader.cs`).
- `EventPresentationEngine` registers presenters from all loaded assemblies, test assemblies included.
- Blueprints require concrete item constructors of the exact shape `(Guid, ItemCondition, ItemQuality[, Material|Fabric])`.
- Captured states (§4.9) resolve type names (`StateTypes`, full names) in **all loaded assemblies**, and create entities and value objects through constructors whose parameters are named like their properties or captured values.

### 7.3 Global/static state

`GameIdentities.Instance`, `GameTexts.Instance` (with the current language), `RootScreen.ScreenSize`, `StringParsing`'s parser, static RNGs, static blueprint tables and static conversation choice lists in Demo, `Game.Instance` (used by `DefaultState` and `ListScreen`), `GameHost.Instance.Keyboard` (read by `MainScreen.IgnoreHeldKeys`, and it works headless), and `BaseCharacter`'s static leveling handler dictionaries (stateless, safe).

### 7.4 SadConsole coupling

Everything in GameRules/Demo uses SadConsole only for the `Point` value type, so it is safe to test headless. In Application, every `ScreenSurface`/`ControlsConsole`/control-based class (all screens, states, detail writers, footers, presenters) most likely requires a running `Game.Instance` and loaded font. Treat these as integration/UI tests, or extract logic out of them.

---

## 8. Testability map & suggested test strategy

### 8.1 Tiers

| Tier | What | Dependencies | Examples |
|---|---|---|---|
| **1 – Pure unit** | Static/pure functions and simple value types | none | `ResourceI`/`ResourceF`, `PointExtensions`, `TurnQueue`, `Tile.IsWalkable`/`BlocksVision`, `AbilityScaling`, `Calculate*Price`, `Get*StealChance`, `BaseItem` value/throw formulas, mutators, leveling handlers, `ItemContainer`, `EventBag`, event/result record ctors, material/fabric multipliers, `StringAlignment`, `StringSplit`, `ColorExtensions`, `ItemPresentationUtils`, `ItemSelectionUtils`, identity providers built from in-memory dictionaries |
| **2 – Domain component** | Characters, items, actions, abilities, conversations against a small hand-built `World` | GameRules (+ Demo content) | `BaseCharacter` resources/attributes/skills/damage/death; `BaseHumanoid` equipment & inventory; every action's `Validate` and `Perform` (state + emitted events); Demo weapons/armor/consumables/enchantments/abilities; `Dialog` navigation; `Bandit.GetAction` |
| **3 – Engine integration** | `GameEngine.Next` turn loop, `TileMap` + pathfinding, `World` turn order | GameRules | Multi-character rounds, actions consuming the turn, food starvation, invalid-action notification, death removing from queue |
| **4 – Content/data integrity** | Reflection-based loading, embedded resources | Demo, Application assemblies | `MapLoader` loads Lindernix; `WorldGenerator.Generate()` succeeds; every concrete `Item`/`CharacterAbility`/`ItemEnchantment`/`OnHitEffect`/`TileInhabitant`/conversation type and every enum value has an identity in `GameIdentities`; every `Event` type has a presenter; every concrete item has the constructor blueprints require |
| **5 – UI** | Screens, states, presenters, list framework | Headless SadConsole host (test-only `GameHost`, see [Testing.md §3](Testing.md#headless-sadconsole-ui-tests)) | The real `RootScreen` driven with simulated key presses and clicks: navigation, key bindings, commands, presenters, lists, trading/looting/stealing/skills screens |

### 8.2 Test infrastructure

The test projects, conventions, commands and progress are documented in [Testing.md](Testing.md). In short:

- **xUnit** test projects named after the module they test (`ConsoleRoguelike.Shared.Tests`, `ConsoleRoguelike.GameRules.Tests`, `ConsoleRoguelike.Demo.Tests`, `ConsoleRoguelike.Application.Tests`, `ConsoleRoguelike.Multiplayer.Tests`, `ConsoleRoguelike.Networking.Tests`), under `tests/`, targeting `net6.0`, and included in `src/ConsoleRoguelike.sln`.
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
| 13 | `BaseRangedWeapon` | `GetRangedSpCost` uses float arithmetic and guards a zero ratio, the same way `BaseMeleeWeapon.GetMeleeSpCost` does; the result is converted to `int` only at the end. `GetRangedAttack` builds an `AttackType.Ranged` attack. Both cost methods were removed later, with energy ([TurnsInsteadOfEnergy](Plans/Completed/TurnsInsteadOfEnergy.md)). |
| 14 | `BasePotion` | Uses the `id` passed to the constructor, and `AfterUsed` adds an `EmptyFlask` to the user's inventory. |
| 15 | Armor & enchantment value | `BaseHeavyArmor`, `BaseLightArmor` and `BaseItemEnchantment` apply `BaseValue × (multiplier − 1)`, like `BaseJewelry` (and weapons, §9.3). Better materials/fabrics and enchantments increase value; Wood/Cloth decrease it. |
| 16 | Enchantment rolls | `ItemEnchantments.GetRandomApplicableEnchantment(item, maxRarity)` searches from `maxRarity` downwards, stopping above `Common`, for an enchantment that can be applied to the item. It throws `NoApplicableEnchantmentException` if there is none. `GenericItemBlueprint`, `MaterialItemBlueprint` and `FabricItemBlueprint` use it. |
| 17 | `CitizenBlueprint` | The weapon uses `MaterialItemBlueprint` and the vest uses `FabricItemBlueprint`, with weighted `_materialTable` / `_fabricTable` like `BanditBlueprint`. |
| 20 | `ListScreen` | `ExpandRow` inserts children in order. `CollapseRow` unselects every child, including the last. Expanding and collapsing share one `DisplaysChildRows` rule, so collapsing a parent whose children are not displayed (single child, `ExpandSingleItem` off) does not remove unrelated rows. |
| 23 | `StealingState` | Exits on `T` instead of `L`. |
| 25 | `DialogScreen` | The identity providers' `GetText` already applies the `ConversationDescriptor`, so `DialogScreen` parses that text directly instead of running the descriptor a second time. The displayed output is unchanged. |

### 9.2 Confirmed as intended (pin with tests, do not "fix")

| # | Behaviour |
|---|---|
| 2 | `BaseCharacter.ReceiveHealing` returns `HealingApplied = min(amount, maxHp − amount)`. |
| 4 | Character ability lookup accepts concrete types implementing CharacterAbility. |
| 10 | `EquipItemAction.Validate` does not require an NPC to have the item in its inventory, since it may equip something it doesn't own yet. A player does need it ([continuous time](Plans/Completed/ContinuousTime.md), Q15). |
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
| `Legguards`, `Pants`, `Coif` (Demo armor) | Legguards were worn on the Head (clashing with the Helmet), Pants on the Feet (clashing with Boots) and the Coif on the Feet. No item used the Legs slot. | Legguards and Pants are worn on `BodyPart.Legs`, the Coif on `BodyPart.Head`. A full heavy set (Helmet, Platemail, Gauntlets, Legguards, Greaves) or light set (Coif, Vest, Gloves, Pants, Boots) can now be worn at once. | `ArmorTests` (Demo) |
| `Items.json`: `EmptyFlask`, `InertWand` | Neither item had an identity, so the game crashed (`KeyNotFoundException`) when the inventory showed the empty flask left after drinking a potion, or a used-up wand. | Added both identities: "Empty Flask" and "Inert Wand", with descriptions. | `GameIdentitiesTests`, `ItemIdentityTests`, `IdentityTemplatesTests` |
| `ItemCategories.json`: `Misc` | No identity for `ItemCategory.Misc` (used by those two items), so their name with category symbol crashed too. | Added the `Misc` identity: name "Misc.", glyph 5, white (`[ 255, 255, 255 ]`). | `GameIdentitiesTests.MiscItemCategory_HasAnIdentity`, `ItemIdentityTests` |
| `Items.json`: `Coif`, `Helmet` | Both were named "Vest". | Named "Coif" and "Helmet". | `GameIdentitiesTests.ItemNames_AreUnique` |
| `ItemIdentity.GetFullName` / `GetFullNameWithSymbol` | The fabric was never added to the item name (a Leather Vest showed as "Vest"). | Items made of a fabric get the fabric's item name template applied, the same way as materials ("Leather Vest"). | `ItemIdentityTests` |
| `ArcanistEnchantment` (Demo) | It accepted ranged weapons but cast every item to `MeleeWeapon`, so enchanting a bow or crossbow threw `InvalidCastException`. | Its magical on-hit damage is added to melee and ranged weapons alike, and ranged attacks carry it. | `DemoContentTests` |
| `BaseBerry` (Demo) | A base class that was not `abstract`, so `WorldGenerator` registered it as a buildable item type. | Made `abstract`, like the other item base classes. | `DemoContentTests.BaseBerry_IsAbstractLikeTheOtherItemBases` |
| `ListScreen` mouse clicks (Application) | The click guards compared the visible row (`CellPosition.Y`) with the row count, ignoring the scroll offset, so clicking the last visible line of a scrolled-down list (e.g. the footer row) indexed past the rows and crashed the game. This affected the inventory, shop, loot and stealing lists. | Both handlers (`OnContentsMouseClicked`, `OnSelectorMouseClicked`) compute the real row index (`CellPosition.Y + _topVisibleRow`) first and only act when it is an existing row. Clicks on rows that exist behave as before. | `ListScreenTests` |
| `MarginContainer` constructor (Application) | `base(containedScreen.Width + 4, ...)` read the argument before the null check, so a null contained screen threw `NullReferenceException`. | The contained screen is validated inside the `base(...)` call (`GetContainedScreen`), so a null one throws `ArgumentNullException` (`containedScreen`). | `MarginContainerTests` |
| `MapScreen` (Application) | A map smaller than the viewport could not be shown: the camera clamp went negative and `DrawMap` read past the tile array, so building the main screen threw `IndexOutOfRangeException`. | Each axis on which the map is smaller than the camera is **centred** (negative camera origin), and the camera ignores the hero on that axis. `DrawMap` leaves the cells around the map empty, hovering them is reported like leaving the map (`Point.None`), and clicking them does nothing. On axes where the map is at least as large as the camera, the camera follows the hero and clamps to the borders exactly as before, so maps like Lindernix behave the same. | `MapScreenTests` |
| Item screens and targeting (Application) | The lists told nobody when they were filled again, so the screens kept acting on the last selection, and the open ones didn't follow the world. One potion could be drunk without end with [I] and [F], a dropped sword was equipped from the floor, and an item another player stole could still be used by its victim. | `SetData` clears and reports the selection, `OnWorldUpdated` refreshes the open item screen as soon as the world changes, and `TileTargetItemState` ends when its item is gone. The actions still don't require owning the item (§9.2, 10). `InventoryItemTargetScreen` only gets the first part: nothing opens it yet, as no item is usable on another, so it has to be refreshed here too when one is added. | `ListScreenTests`, `InventoryScreenTests`, `InventoryAbilityItemTargetScreenTests`, `LootScreenTests`, `StealingScreenTests`, `SkillsScreenTests`, `TargetingStatesTests`, `RootScreenTests` |
| `GameEngine.Next` | It stopped after 50 turns and the server calls it once per action, so with a crowded map, or with an SP debt of several rounds, nobody could act again. | No limit of turns, and one round per call when there is no living player to wait for (§2.2). | `GameEngineTests`, `GameServerGameTests` |
| `TileMapPathfinder` | AStarLite gives up after 2,000 nodes, so long routes around obstacles weren't found. | `SearchLimit` of 20,000. | `TileMapTests` |
| `BuyItemsAction`, `DropItemsAction`, `StealItemsAction` | The item stayed equipped on who lost it, with its bonuses. | It is unequipped first, as selling did. | `TradeActionsTests`, `ItemHandlingActionsTests`, `StealItemsActionTests` |
| `BaseMeleeWeapon`, `BaseRangedWeapon` (Demo) | The material didn't change the value. Only the creation shop corrected it. | The constructors apply the multiplier as armor does, and the shop's correction is gone. | `MaterialAndFabricTests` |
| Bartering | Prices read the Persuasion skill instead of the stat, selling used the trader's, and with enough of it items were free. | They read the player's Bartering stat, from 0 to 100. | `TradePriceTests`, `BaseHumanoidTests` |
| Equipping | [E] always used the first slot, so the second finger was never used, and an item could be in two slots at once. | [E] and [Shift+E] choose the slot, and equipping an equipped item moves it. | `InventoryScreenTests`, `BaseHumanoidTests` |
| `RottingFeastAbility` (Demo) | It accepted its own Rotten Matter, so one piece of food healed again and again. | Rotten Matter has the `Rotten` category, which it doesn't accept. | `RottingFeastAbilityTests` |
| `StarterCharacters` jewelry (Demo) | Jewelry takes its resistance from the global `Rng`, so the server's copy of a shop would give another one than the player bought. | The resistance comes from the draft's seed. | `StarterCharactersTests` |
| `DialogState` (Application) | The conversation stayed open when the party left its speaker behind. | It closes when the speaker isn't on the map. | `DialogStateTests` |
| `TileMap.GetBorderTransition` | It only looked at the other side, so a border tile where nobody can stand (a river's) showed the arrow of a way out. | Null if the tile itself can't be walked on. | `TileMapTests`, `WorldGeneratorTests` |
| `Tiles.json`: `WoodenWall`, `WoodenDoor` (Application) | They had no identity, so a map using them crashed when drawn. | Both have one, and every tile is tested to have it. Lindernix uses them. | `GameIdentitiesTests` |
| `DefaultState`: keys of a dead hero | With an ally alive, [L], [T] and [F] crashed looking for the hero's position, as did targeting from the screens of [I] and [Q]. | Only the zoom and Esc work while dead. | `DefaultStateTests` |
| `RootScreen`: death while targeting or talking | The state stayed: clicking crashed, and Trade opened a shop for a dead hero. | Those states end as soon as the hero is dead. | `RootScreenTests` |
| `ConversationChoiceExecutedEventPresenter` | Every player's choice was applied to the local conversation: another's Bye closed it and another's Trade opened a shop with the local speaker. | The event says who chose, and the conversation only follows its hero and speaker. The protocol is 4, so older saves don't load. | `DialogStateTests`, `GameServerGameTests` |
| `GameServer`: only the dead connected | Up to 1000 rounds of the absent living players were played at once, until they died. | The game waits and says it. A save needs a living character chosen to start. | `GameServerGameTests`, `GameServerSavedGameTests`, `GameServerDedicatedTests`, `ApplicationScreenTests`, `DedicatedServerTests` |
| `InhabitantInfoScreen`: turn of an empty queue | Everybody dying on a map without NPCs crashed. | No turn is shown once every player is dead. | `InhabitantInfoScreenTests`, `RootScreenTests` |
| `RootScreen`: travelling while targeting | Targeting, the panel and stealing from an ally stayed, on the new map's coordinates or showing who was left behind. | The states end and stealing closes. | `RootScreenTests` |
| `MainScreen`: keys held when a screen closes | A key held in a list became movement when the world closed it: 30 tiles in 3 s. | The keys are ignored until the held ones are released, also for who is taken along by a traveller and after a resync. | `RootScreenTests`, `ApplicationScreenTests` |
| Esc while targeting | It did nothing when attacking or targeting a tile, and an ability or item could only be left by using it. | Esc cancels. | `TargetingStatesTests` |

### 9.4 Open items

There are no known defects without a fix, so no test is skipped.

Not defects, but worth knowing:
- Code that can't be tested headless because it reaches `SadConsole.Game.Instance` (the real MonoGame host): Esc-to-exit in `DefaultState`, and Shift+click multi-selection in `ListScreen` (`OnContentsMouseClicked` with `AllowMultiselect`). Their logic is tested through the public selection methods instead.
- Unused code found by the UI tests: `SkillsListScreen.CreateItemStacks` is never called, and `DialogScreen.OnCurrentPageChanged` is never subscribed.
- `CharacterPickedUpItemEvent` and `CharacterBaseSkillDeleveledEvent` (GameRules) are not raised anywhere yet. They are kept on purpose for upcoming features.
- Several events have no presenter on purpose: state changes (attributes, ordinary skill/XP changes, stats, resources, gold) are read directly by the UI, `ConversationPageChangedEvent` is refreshed through the `ConversationChoiceExecutedEvent` presenter, and `ItemThrowEvent` belongs to the excluded throwing feature. Base skill level changes are presented in the hero's log.

---

## 10. Excluded from testing

These parts of the codebase are **kept in the code but excluded from testing and from the coverage target**, at your request. Do not write tests for them, and configure the coverage tool to ignore them. For example, use coverlet's `ExcludeByFile` setting, or mark the types or members with `[ExcludeFromCodeCoverage]` and enable coverlet's `ExcludeByAttribute`.

| Reason | Excluded code | Location |
|---|---|---|
| **Throwing is not implemented yet** (defect #6) | `ThrowItemAction`; `ItemThrowEvent`; the throw members of `Item`: `GetThrowDistance`, `GetThrowDamage`, `GetThrowPrecision` in `BaseItem` and `GoldPouch` | `GameRules/Characters/Actions/ThrowItemAction.cs`, `GameRules/Events/ItemThrowEvent.cs`, `GameRules/Items/BaseItem.cs`, `GameRules/Items/GoldPouch.cs` |
| **Item-on-item usage UI is work in progress** (defect #24) | `InventoryItemTargetScreen`, `UseItemOnItemFooter`, `InventoryItemTargetItemWriter`; `InventoryScreen.OnUseItemOnSelfSignal`, which is never raised | `Application/Screens/Inventories/ItemTarget/Items/` (whole folder), `Application/Screens/Inventories/InventoryScreen.cs` (that event only) |
| **Currently unused code** (defect #26) | `ResourcesDescriptor` | `Application/Presentation/Descriptors/Generic/ResourcesDescriptor.cs` |
| | `MathExtensions` | `Application/Utils/MathExtensions.cs` |
| | Application's `IEnumerableExtensions` (the Shared one is used and **is** tested) | `Application/Utils/IEnumerableExtensions.cs` |
| | `ListData` | `Application/Screens/Lists/ListData.cs` |
| | Coreography/Audiovisual framework: `Coreography`, `SerialCoreography`, `ParallelCoreography`, `IAudiovisual`, `WaitAudiovisual`, `CustomInstantAudiovisual` | `Application/EventPresentation/Coreographies/`, `Application/EventPresentation/Audiovisuals/` |
| | `TestMap.txt` (embedded resource, not code) | `Application/Files/TestMap.txt` |
| | `OldMapGenerator` | `Demo/Worlds/OldMapGenerator.cs` |
| | `ListExtensions` | `Shared/ListExtensions.cs` |

When an excluded part is finished or starts being used, remove it from this list and from the coverage exclusions.

---

## 11. ConsoleRoguelike.Multiplayer

The layer that lets several players share a game over the network, as planned in [Plans/Multiplayer.md](Plans/Completed/Multiplayer.md). It knows GameRules and Networking but not the game's content or its presentation: content types are found through the loaded assemblies, the content assemblies are passed in, and the world is created by a function the host gives.

### 11.1 Server and client

| Type | Responsibility |
|---|---|
| `Server/GameServer` (+ `GameServerSettings`, `ServerPlayer`) | The authoritative game, on a `NetworkServer`. **A single loop** owns the lobby and the world: every network event becomes a piece of work on it, so the rules never run on two threads. **Lobby**: the first player to join is the host; names are unique (ignoring case and spaces), at most `MaxPlayers` (8); the host approves the others (a `JoinApprover` given by the host's game); the host starts the game once everyone else is ready, and the world is created with the names in lobby order. **Joining after the start**: only its players come back, by name, without asking from the address they last had, and with the host's approval from another one. **Turns**: an action is accepted only when the world's `TimeSystem` lets its player act (otherwise `ActionRejected` with `NotYourTurn`, or `OutOfDate` in continuous time, where who can't act died after choosing; unreadable ones with `Unreadable`; invalid ones with `Invalid` and the validation result); the turns of disconnected players are passed while a player with a living character is connected. **Without one the game waits**, also with the dead connected, until one comes back; saving and loading again allows choosing a living character. After each turn or tick every connected client gets the same `StateUpdate`, and nothing is captured when nothing was played. **Time**: a new game starts in `StartingTimeMode` (continuous) and a saved one in its own. A `TickClock` (`IntervalTickClock`, every interval of `TickIntervals` for the world's speed: 100, 250 or 500 ms) posts ticks to the loop while the mode uses a clock, a living player is connected and it isn't paused (`SetClockPausedAsync`, for a single player's pause menu). A change of speed (`SetGameSpeed`, from any player, with a `GameSpeedChangedEvent`) starts it again with the new interval. A tick that comes while a connected player is presenting something that takes time (`PresentingChanged`, `ServerPlayer.IsPresenting`) is dropped, so every player sees it whole; who leaves stops counting. **Verification**: an update carries a hash only when `VerificationInterval` (500 ms) passed since the last one that did, when it changes the map, and always in turn-based time; zero hashes every update. It starts once the snapshots of a new game were sent, and starting again waits a whole interval. A tick that comes while another waits or is played is dropped. `SetTimeMode` switches, from any player of the game. Submitting, ticks, switches and connections share one `Advance`: play, pass the turns of who is away, broadcast, finish what travelling left, resolve the requests that left the queue (`ActionResolved`), end the game or update the clock. **Late actions**: what was chosen before the last arrival or switch to turn-based time (by the `Version` in `SubmitAction`) is rejected as `OutOfDate`. Who leaves loses its queued action. A tick that throws is logged, what changed is sent and the game changes to turn-based time (`GameEngine.RecoverFromFailedTick`). **The loop never waits for a client**: it serializes each message and leaves it in the connection's queue (§12). After a change of map the traveller's turn is already over and no player could act, so the server plays the rest of the turn itself and sends it in an update of its own, after the arrival (§2.2). **Snapshots** at the start, when a player comes back and on `RequestResync`. When every player is dead they go back to the lobby (without the disconnected ones); when the host leaves, the server stops. **Dedicated servers** (`GameServerSettings.EndsWhenHostLeaves = false`, §13): the host only leads the lobby. When it leaves, the first connected player becomes the host (also when a game ends, and when someone comes back to a game nobody was connected to); the game goes on. A game with nobody connected waits, and when someone with a living character comes back the turns of those still away are passed. By default every client's messages are limited to 64 KiB and 50 a second (§12). **Saved games**: `LoadGameAsync(world)`, before `Start` (it completes on the server's loop, so it is awaited after `Start`), makes the next game that world: only its players' names join the lobby (others are rejected as `GameAlreadyStarted`), each one gets the character with its name, and the characters of those who didn't join get a player who is away (it passes their turns, and joining later asks the host, since they have no last address). The game after that one is a new world again. A saved game doesn't start until someone in the lobby has a living character (`CharacterChoiceError.NoLivingCharacter`). It is also the `JoinApprover` of its `NetworkServer`, applying those rules before asking the host. |
| `Client/GameClient` | A player's side, on a `NetworkClient`. Messages wait in a queue; the game thread calls `Update(eventBag)`, which handles them and applies **at most one state update**, adding its events, so they can be presented before the next one. It knows the `Lobby`, the `World` (a `WorldReplica`), its `Hero`, the `Players`, who is away, `IsMyTurn` / `IsActionPending`, and while joining `IsAwaitingApproval` (the host is being asked). `SubmitActionAsync` sends an action only when the hero can act, with the version it was chosen on. In turn-based time one at a time. In continuous time nothing is pending: a new action replaces the one before, they are sent at most every 50 ms ending with the last one (`Update` sends the one held), and `IsActionQueued` says whether the last one still waits for the tick. `SetTimeModeAsync` asks for a mode, `SetSpeedAsync` for a speed, and `SetPresentingAsync` tells whether the screens present something that takes time (only a change is sent). Only updates with a hash are verified, and when a clock ticks, one that a newer one follows isn't verified unless it changes the map, so catching up is cheap. `Update` returns after a snapshot, so the new world's events don't reach the old screens. `ActionRejected`, `WorldReplaced` (a full snapshot arrived) and `PlayerConnectionChanged` are raised from `Update`. |
| `Server/HostJoinRequests`, `PendingJoinRequest`, `BanList` | The host's `JoinApprover`: a banned address is rejected at once; any other request waits in `Pending` until the host calls `Accept`, `Reject` (`Declined`) or `Ban` (which rejects every pending request from that address). A request whose player leaves goes away. `BanList` is a thread-safe set of addresses, saved as a JSON list when a path is given. |
| `BuildFingerprints` | `Of(assemblies)`: 16 hex characters of SHA-256 over the assemblies' module version ids, so only identical builds play together. An update whose hash doesn't match, or a skipped version, makes it ask for a resync and ignore updates until the snapshot arrives. |

### 11.2 Keeping copies in sync (`Sync/`)

| Type | Responsibility |
|---|---|
| `SyncScope` | The part of the world an update can change: the current map (and the previous one after the party travelled), the players, the entities the update's events refer to, and everything they all reference. Daily updates also include affected inactive maps, whose IDs are carried in the update. Only the current map plays ordinary character turns. |
| `StateChangeTracker` | The server's memory of what it last sent (every entity, map and the progress). After each turn or tick that played something it captures the scope again and reports the entities created, the values that changed (`CapturedValues.Diff`), inhabitants placed, moved or removed, item piles changed, tiles if any changed, and the progress (turn queue and hostility only when they changed). |
| `CapturedValues` | Equality of captured values, the changes between two captures by path (`"resources.Hp"`: nested dictionaries with the same keys are compared entry by entry, anything else is replaced whole), and applying them. |
| `StateHash` | 16 hex characters of SHA-256 over the scope and the progress as canonical JSON, fed straight into an `IncrementalHash` (`HashingStream`) (keys sorted; placements and piles sorted), so the order things were added in doesn't matter. Visibility isn't hashed: every client computes it, except what was seen on the way by who left the map or died in the same update, which the update carries (`MapChange.Explored` and `Visible`). |
| `WorldReplica` | A client's copy: restored from a snapshot, it keeps the last values of every entity. Applying an update creates the new entities, merges each change into the entity's values and restores the entity from all of them (so an entity that changes is also repaired), removes, moves and places inhabitants in that order, updates piles and tiles, restores the progress, computes the visibility, turns the events into its own objects, and compares the hash. |
| `LiveEntities` | The server's live entities and maps by id, from its captures, to resolve the actions players send. |

### 11.3 Messages (`Messages/`)

`GameProtocol` registers the game's messages on top of Networking's (with `CapturedValueJsonConverter` for captured values and network ids) and has the protocol `Version` (10 since timed buffs, stealth and resource regeneration were added; 9 since the skill roster changed; 8 since skill passives and character ability cooldowns were added to character state; 7 since the speeds: the speed in the progress, `SetGameSpeed`, `PresentingChanged` and updates without a hash; 6 since continuous time: the mode, the version of each action, `SetTimeMode` and `ActionResolved`; 5 since actions on a tile say who was aimed at, 4 since conversation choices say who chose). Lobby: `LobbyState` (`LobbyPlayer`s and whether a game is on), `SetReady`, `StartGame`, and `CharacterChoiceResult` with a `CharacterChoiceError` when a character isn't accepted or the game can't start. `DisconnectReasons` has the reasons of the `Disconnect`s players are told about. These messages have no text for the player, because each one may play in another language (§6.8). Game: `FullSnapshot` (version, the world as GZip-compressed JSON, every network id in order, the `GamePlayer`s), `NetworkIdsAssigned` (the ids of the entities the next update creates; the client numbers them as soon as it reads it, on the network thread, so the update can already refer to them), `StateUpdate` (`EntityState`s created, `EntityChange`s, `MapChange`s with `PlacementChange`s and `ItemPileChange`s, `ProgressChange`, captured events, hash), `SubmitAction`, `ActionRejected` (`ActionRejectionReason`), `ActionResolved`, `SetTimeMode`, `SetGameSpeed`, `PresentingChanged`, `RequestResync`, `PlayerConnectionChanged`. A step with the NPCs' turns after it is about 650 bytes.

### 11.4 Serialization (`Serialization/`)

| Type | Responsibility |
|---|---|
| `StateJsonSerializer` | `SerializeWorld` / `DeserializeWorld` for a `WorldState` (§4.9), with the Guids of its maps and entities, also GZip-compressed (`SerializeWorldCompressed`). `SerializeMessage(message, networkIds)` / `DeserializeMessage<T>(json, networkIds, resolver)` for actions and events: they are captured as value objects like any state, and their entities and maps travel as network ids that the receiver resolves in its own copy of the world (a `StateRestore` or a `StateCapture`). |
| `CanonicalJsonWriter` (internal) | The canonical JSON `StateHash` uses (`StateJsonSerializer.SerializeCanonical`): the serializer's JSON with the keys sorted, written while walking the captured values, without a JSON tree to sort. It knows the formats of `CapturedValueJsonConverter`, so a change to those formats has to be made in both. |
| `CapturedValueJsonConverter` | The compact JSON of captured values: `{"$e": id}` for entities, `{"$m": id}` for maps, `{"$t": "Type", "argument": value...}` for value objects, `[x, y]` for points, enums by name. For example a step east is `{"$t":"WalkAction","direction":[1,0]}`. |
| `GameTypeNames` | Writes a type by its simple name when it is unique among GameRules and the given content assemblies (Demo), and by its full name otherwise. |
| `NetworkIds` (namespace root) | Small consecutive ids for maps and entities instead of Guids. `FromState(state)` numbers the maps and then the entities of a full snapshot in their order, so the server and every client that restored it agree; `Assign` numbers new ones. |

A full snapshot of a generated world with 8 players (18 maps, about 1060 entities) is about 1.5 MB of JSON and 100 KB compressed.

### 11.5 Save games (`Saves/`)

| Type | Responsibility |
|---|---|
| `SaveGameFolder(directory, states, buildFingerprint)` | The save files of one folder, each one `name.save`: GZip-compressed JSON with the information first and the world last (`StateJsonSerializer.SerializeWorld`), so `List()` (newest first, skipping files that aren't saves) reads only the information. `Save(name, singlePlayer, hostName, players, world)` writes a new file and never overwrites: a name already used, ignoring case, is refused. `IsValidName`: letters, digits, spaces, `-` and `_`, at most 40 characters, and not a name Windows reserves (`CON`, `NUL`, `COM1`…). `Load(info)` refuses a save from another protocol version, and loads one from another build of the same version; a world that can't be read is reported. Every problem is a `SaveGameException` with a `SaveGameError`, which the Application turns into a text, and an English message for the logs and the dedicated server. |
| `SaveGameInfo` | Name, date (UTC), whether it was single player, the host's name, the players in the world's order, protocol version, build fingerprint, and the file. |
| `SaveGame` | The information and the `WorldState`. |

The build fingerprint changes with any change to the code of GameRules, Demo, Multiplayer or Networking, so it is kept in the save only as information: refusing other builds, as clients are, would lose every save with each change. A saved world that this build can't restore (a type or value it no longer has) is refused by `OnlineGame.CreateFromSave` with "This save can't be loaded by this version of the game", and the error is logged. The AI's internal state isn't saved: NPCs choose their targets again after loading.

---

## 12. ConsoleRoguelike.Networking

Connections between a server and its clients, with **no game knowledge**: it moves typed messages, lets clients join and finds games on the local network. It references only Shared (for logging) and Newtonsoft.Json. The game (Multiplayer, §11) registers its own messages and decides who joins.

| Folder | Types | Responsibility |
|---|---|---|
| `Transports/` | `Transport` (`Listen()`, `ConnectAsync()`), `TransportListener` (`AcceptAsync()`, returns a `TransportConnection`: the stream and the remote address) | How bytes travel: a duplex stream per connection, in order and without losses. |
| | `TcpTransport(host, port)`, `TcpTransportListener` | TCP with `NoDelay`. Port 0 listens on a free port (`TcpTransportListener.Port`). The remote address is the client's IP. |
| | `CombinedTransport(transports)`, `CombinedTransportListener` | Listens on several transports at once (`Listeners`, in order) and connects through the first. The host's server uses it: its own client in memory, the others over TCP. |
| | `InMemoryTransport`, `InMemoryTransportListener`, `InMemoryStream`, `BytePipe` | Within the process, for the host's own client, single player and tests. One instance is shared by the server and its clients. Disposing one end of a stream ends the other's (reads return 0). |
| `Framing/` | `MessageFraming` | Each message is a 4-byte little-endian length and the bytes. A negative length or one beyond the limit is a `ProtocolException`; a stream ending inside a message is an `EndOfStreamException`; ending between messages returns null. |
| `Messages/` | `MessageTypes`, `MessageSerializer`, `JsonMessageSerializer` | A fixed table of message types by name (the protocol's are always registered). Messages are JSON envelopes `{"type": "Welcome", "body": {...}}`; enums by name; `TypeNameHandling` and `$type` metadata are never used, so the sender can't choose a .NET type. Invalid input is a `ProtocolException`. The game can add JSON converters. |
| | `Hello(protocolVersion, buildFingerprint, playerName)`, `AwaitingApproval`, `Welcome(playerId)`, `Rejected(reason)` with `RejectionReason`, `Ping`, `Pong`, `Disconnect(reason)` | The protocol's own messages. |
| `Connections/` | `Connection`, `ConnectionSettings` (also `MaxReceivedMessageSize` and `MaxReceivedMessagesPerSecond`, the limits a server puts on what its clients send: a token bucket allowing bursts of twice the rate; breaking either is a protocol error), `ConnectionClosure`, `CloseReason` | Messages over a stream in both directions. `MessageReceived` reports them in order from a background task; sends from any thread wait in an ordered queue that a background task writes one at a time: `Send` doesn't wait, and `SendAsync` waits until it is written (both return false once closed). Over `MaxOutgoingQueueSize` bytes waiting (4 MiB; one bigger message still fits in an empty queue) the connection closes as lost, so nobody waits for who doesn't read. The heartbeat sends a `Ping` every interval (2 s) and answers with `Pong`; if nothing arrives for longer than the timeout (10 s) it closes as `TimedOut`. `CloseAsync(reason)` sends `Disconnect` first. It closes once, and `Closed` / `Completion` say why: closed locally, by the peer (with its reason), lost, timed out, or a protocol error. A failing `MessageReceived` handler is logged and doesn't close it. |
| `Discovery/` | `DiscoverGames`, `GameAnnouncement(gameId, name, protocolVersion, buildFingerprint, players, maxPlayers, tcpPort, inLobby, isPlayerName)`, `DiscoveredGame`, `DiscoverySettings`, `DiscoveryProtocol` | Finding games on the local network over UDP (port 47701 by default). The datagrams are the same JSON envelopes, with a type table of their own; anything else arriving, or anything too big, is ignored. Searches go to the general broadcast address (Windows sends it through one network only), the broadcast address of each of this computer's networks, and 127.0.0.1. |
| | `DiscoveryResponder(announce, settings)` | A host's side: it listens on the port (shared with other hosts on the same computer) and answers each search with the announcement the function gives at that moment. |
| | `LanGameFinder(settings, targets)` | Broadcasts a search every interval (2 s) and keeps the games that answer, one per game id (a game answering from several of its host's addresses is listed once, with an address other computers can use when there is one), dropping those silent for longer than the lifetime (6 s). `Games` can be read from any thread. |
| `Server/` | `NetworkServer`, `ServerSettings`, `NetworkPeer`, `JoinApprover`, `JoinRequest`, `JoinDecision`, `AcceptEveryoneApprover` | Accepts clients. The first message must be `Hello` within the handshake timeout (otherwise `Disconnect`). A different protocol version or build fingerprint, or an invalid name (blank, too long, control characters), is rejected without asking anyone. Otherwise the client gets `AwaitingApproval` and the `JoinApprover` decides, as long as it needs (its token is cancelled if the client leaves or the server stops): `Welcome` with the player id it chose, or `Rejected` with its reason. `PeerJoined`, `MessageReceived` and `PeerLeft` come from background tasks; a peer's messages are never reported before its `PeerJoined`, even when it sends right after `Welcome`. `StopAsync(reason)` disconnects everyone. Clients that haven't joined yet (saying hello or waiting for approval) are limited to `MaxPendingConnections` (32) in total and `MaxPendingConnectionsPerAddress` (4) from one address: beyond that a new connection is closed at once. |
| `Client/` | `NetworkClient`, `JoinResult` | `JoinAsync(hello)` connects, says hello and returns whether it joined (and as which player), was rejected (and why), or lost the connection. `AwaitingApproval`, `MessageReceived` and `Disconnected` events; subscribe before joining, since the server may send right after `Welcome`. |

---

## 13. ConsoleRoguelike.Server

The dedicated server: a console app that runs a `GameServer` with no window and no player of its own. It is how a game is played online, from a computer that stays on (a server with a public address, or a home computer with the TCP port forwarded on the router), and it works on a local network too.

| Type | Responsibility |
|---|---|
| `ServerOptions` | The command line: `--port` (TCP, 47700), `--lan-port` (UDP, 47701), `--no-lan`, `--name` (announced name, "Dedicated server"), `--accept-all`, `--load <save>`, `--saves <folder>`, `--help`. `TryParse` says what is wrong; `Usage` lists them. |
| `DedicatedServer` | Starts a `GameServer` on TCP with `EndsWhenHostLeaves = false` (§11.1), the world generated by Demo's `WorldGenerator`, and the same build fingerprint as the game (`BuildFingerprints.OfGame`). With `--load` it plays that save (by name, ignoring case), so only its players join. It announces the game on the local network (a `DiscoveryResponder`, §12) unless told not to. Players asking to join wait in a `HostJoinRequests`, decided from the console, or with `--accept-all` an `AcceptUnbannedApprover` lets in everyone not banned. The ban list and the saves are in the saves folder. `Update()` writes what changed: players joining, leaving, coming back, leading the lobby, asking to join (with the commands to answer), games starting and ending. `ExecuteAsync(line)` runs a command: `help`, `status` (also how time passes in the game), `requests`, `accept N`, `reject N`, `ban N` (N is 1 when left out), `bans`, `unban ADDRESS`, `save NAME`, `saves`, `stop`. Disposing it stops the server, telling the players "The server is shutting down". |
| `AcceptUnbannedApprover` | The `JoinApprover` of `--accept-all`. |
| `Program` | Parses the options, starts the log session and finds the saves folder as the game does, starts the server, and every 200 ms calls `Update` and runs the commands read from the console (on their own thread). Ctrl+C or `stop` stops it. |

Whoever leads its lobby starts the games from their game, and nobody's leaving ends them (§11.1). Players join it with Join, by address and port, or from the list of games on the local network.


## Equipment identities and material progression

1. The Demo catalog contains 35 conventional weapons, five spellcasting staves, 60 armor pieces (three heavy, medium, light and robe variants for each of five body slots), four off-hand shields and the existing jewelry. See [Equipment Identities](Plans/EquipmentIdentities.md) for the base profiles and tuning targets.
2. Weapon constructors supply an intrinsic WeaponCombatProfile and wearer-wide stat mutators. Local accuracy, critical chance, critical damage, armor penetration and status chances travel with the attack; dodge and parry apply to the wearer. Each material/fabric multiplier also scales signed intrinsic stat bonuses and applicable enchantments. Bronze, Iron, Steel, Hardsteel and Volcanite use 0.75, 1, 1.5, 2 and 2.5; Cloth, Leather, Hardleather, Elegant Leather and Magic Leather use 0.5, 1, 1.5, 2 and 2.5. Higher-tier material recipes are unlocked through Smithing and new ingredient items are available from traders. Fabric armor recipes consume rolls of a single type. Resource nodes for new tiers await world-content work.
3. AttackResolution handles accuracy, signed dodge, parry, shield blocking, variable criticals and penetration before damage. A partial block applies remaining damage, and full parries and blocks prevent weapon effects. AttackPrediction uses the same defenses. Bleeding, Stun, Stagger, Hamstring and Parry are victim-turn buffs with captured state; bleeding stacks deal four HP each for three turns. New generic Spellpower and mana-regeneration stats contribute to each color, with mana accumulating per completed turn and during sleep.
4. Crossbows store their loaded state in item capture. The fire command submits ReloadAction when unloaded, then returns to normal ranged targeting on the next command. Reload consumes an action and firing consumes a bolt. NPCs use the same action. Medium Armor and Robes skills grant reversible stat gains and train using armor defense XP and crafting.
5. Protocol version 11 includes the new stats, equipment states, effects and actions. The version 10 save reader maps removed staff types and upgrades legacy intrinsic modifiers, enchantments and ranged base damage during restoration. Network snapshots have an equipment profile version marker to prevent repeated upgrades.
