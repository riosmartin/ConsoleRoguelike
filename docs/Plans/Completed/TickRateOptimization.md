# Continuous time at 0.1 s

**Status: finished.** Steps 1–4 and the features are done and the final review found the performance fine. Results in [§9](#9-results). Step 5 and the rest of [§10](#10-left) were left for a later stage. The tick is already lowered: `GameServerSettings.DefaultTickInterval` is 100 ms (it was 500 ms), its pinning test says so, and [Architecture](../../Architecture.md#24-continuous-time) does too. This plan records where the time of a tick goes at that rate, the order to reduce it in, and the features that came with it: three speeds, held keys without the repeat delay, slower hunger and animations that every client sees whole ([§6](#6-features-that-come-with-the-tick)). Every decision is in [§8](#8-decisions).

**The aim:** play continuous time with a round every 100 ms, smoothly, in single player and when hosting **3 players**, the target. If it can't be reached, get as close as possible. **Behavior preservation is required**, as in [MovementPerformance](MovementPerformance.md): same rules, turn order, AI decisions and tie-breaks, events and their order, visibility and exploration, saves and multiplayer recovery. Work is skipped only when the result is provably identical. The exceptions are the ones decided in §8: how often clients verify their copy, the hunger rate, the clock waiting for animations, the speeds and the held keys.

## 1. Summary

1. **The game already keeps up.** In a hidden-window single-player run the server played 10.0 rounds a second and the screen stayed at 60 fps. What got worse are the **hitches**: while walking, 17.8% of the frames took over 25 ms, against 3.6% at 0.5 s.
2. **A tick is cheap in the engine and expensive in synchronization.** In Lindernix with one player, the CPU spent on a tick by the server and the client together is **14.6 ms at the median and 20.8 ms at p95**, plus **8 MiB** of allocations. Only 1.4 ms of the median is the rules. With 8 players it is 29 / 34 ms and 15 MiB.
3. **Every tick captures and hashes the whole synchronization scope twice**, once on the server and once on the client: about 640 entities with one player and 1,250 with eight, almost all of them unchanged (the traders' stock, the NPCs' equipment). Capturing and hashing take about 65% of the tick, and the hash alone 41% of the sampled CPU.
4. **The engine repeats visibility after every action**: for every living player, after the action of every NPC. With 8 players that is about 500 fields of view per tick, and the engine's share triples (1.4 → 4.9 ms at the median).
5. **On the game thread**, besides applying and verifying each update (5 / 10 ms, median / p95), the character panel rebuilds all its controls on every update and the map redraws its three layers. Re-rendering controls is 13% of the game thread's time.
6. **Allocations cause the hitches as much as the work**: 80 MiB a second with one player and 150 MiB with eight, which means a gen 1 collection every 2 to 4 ticks, pausing the server and the client in the same process.
7. **Strategy:** first cheaper synchronization with the same digests (the largest gain, both sides), then the engine's visibility and map lookups, then verifying less often, then the features of §6 and the game thread's redraws, measuring after each step.

## 2. How it was measured

Both tools are temporary and outside the repository, as in the previous performance plans. Release builds on Windows with .NET 6, on the generated world (Lindernix: 128×64, 43 NPCs).

| # | Tool | What it does |
|---|---|---|
| 1 | Headless tick probe | Generates a world in continuous time and plays it with the public building blocks, phase by phase: `GameEngine.Tick`, the server's visibility, event capture and `StateChangeTracker.Capture`, `StateHash.Compute`, the `StateUpdate` encoded and decoded with the game's message serializer, `WorldReplica.Apply`, and the client's capture and hash. Every player walks 10 tiles east and 10 back, one step per tick. 60 warm-up ticks, 300 measured. Each hash matched the replica's. |
| 2 | Hidden-window run | The real game from its entry point, with the window hidden as `CLAUDE.md` describes: N, the creation screen's tabs and Enter, 2 s of warm-up, 10 s idle and 12 s holding D and A in turns of 2 s. Frame intervals from `FrameRender`, rounds from the client's world, steps from the hero's position on the map screen. |
| 3 | Sampling profiles | `dotnet-trace` on tools 1 (8 players) and 2, read by inclusive time per method. |

One run per configuration on this machine, so compare figures within a table.

## 3. Baseline

### 3.1 The real game, single player (tool 2)

| Metric | 0.5 s tick | 0.1 s tick |
|---|---:|---:|
| Rounds per second (idle / walking) | 2.00 / 2.00 | 9.98 / 10.00 |
| Frame interval idle, p50 / p95 / p99 | 16.7 / 17.2 / 33.4 ms | 16.7 / 24.3 / 28.9 ms |
| Frame interval walking, p50 / p95 / p99 | 16.7 / 17.3 / 33.4 ms | 16.7 / 32.0 / 33.4 ms |
| Frames over 25 ms, idle / walking | 3.3% / 3.6% | 3.0% / 17.8% |
| Garbage collections in 10 s idle, gen 0 / 1 / 2 | 10 / 4 / 0 | 48 / 24 / 0 |
| Time between presented steps while walking, p50 | 500 ms | 100 ms |

The step p95 (700 ms) comes from the key repeat's initial delay at each change of direction, not from lag. Walking is worse than idling because each step also moves the camera (a full redraw) and toggles the "action queued" line, which rebuilds the character panel a second time ([§4.4](#44-the-game-thread)).

### 3.2 Cost of one tick (tool 1)

Milliseconds, p50 / p95. "Server" is what `GameServer.Advance` does after playing; "client" is what `GameClient.Update` does with one update. In single player both run in the same process, on two threads.

| Phase | 1 player, quiet | 1 player, wanted by the city | **3 players, quiet (target)** | 8 players, quiet |
|---|---:|---:|---:|---:|
| Engine tick | 1.35 / 4.31 | 4.16 / 8.46 | 2.65 / 6.27 | 4.91 / 11.60 |
| Server: visibility, events, capture and diff | 2.63 / 8.11 | 2.59 / 7.43 | 2.92 / 8.14 | 4.11 / 11.02 |
| Server: hash | 3.09 / 5.12 | 3.11 / 5.79 | 3.42 / 6.84 | 5.28 / 10.77 |
| Encode the update | 0.17 / 0.24 | 0.17 / 0.35 | 0.17 / 0.26 | 0.21 / 0.31 |
| Client: decode | 0.27 / 0.40 | 0.25 / 0.61 | 0.30 / 0.43 | 0.35 / 0.55 |
| Client: apply | 0.07 / 0.24 | 0.22 / 0.34 | 0.09 / 0.38 | 0.15 / 0.81 |
| Client: verify (capture and hash) | 4.91 / 10.36 | 4.85 / 10.09 | 5.29 / 11.10 | 8.63 / 16.90 |
| **Whole tick, both sides** | **14.58 / 20.75** | **18.11 / 23.92** | **17.49 / 23.37** | **29.06 / 34.26** |
| Allocated per tick, both sides | 8.0 MiB | 8.7 MiB | 9.8 MiB | 15.3 MiB |
| Gen 0 / 1 / 2 collections in 300 ticks | 150 / 75 / 1 | 161 / 80 / 0 | 183 / 92 / 1 | 287 / 141 / 2 |
| Entities in the scope, events per tick | 643, 23 | 611, 21 | 782, 25 | 1,249, 30 |
| Update size | 3.4 KB | 3.2 KB | 3.7 KB | 4.4 KB |

Against the 100 ms budget, the server uses about 8% of a core at the median with one player and 15% with eight, and 30% at p95. That fits. The problem is the client: up to 17 ms of verification lands on the game thread, inside a 16.7 ms frame.

### 3.3 Where the CPU goes (tool 3)

8 players, probe, share of all the measured ticks:

| # | Method | Share |
|---|---|---:|
| 1 | `StateHash.Compute` (both sides) | 41.5% |
| 1.1 | of which the `CryptoStream` and `StreamWriter` path into SHA-256 | 16.5% |
| 1.2 | of which escaping strings and property names (`WriteEscapedJavaScriptString`, `WritePropertyName`) | 11.2% |
| 1.3 | of which enums written by name (`StringEnumConverter` → `EnumUtils.TryToString`, reflection and boxing) | 9.0% |
| 2 | `StateCapture` of the scope (`SyncScope.Capture`, both sides) | 22.9% |
| 2.1 | of which growing the dictionaries of `StateWriter` (`Dictionary.Resize`) | 12.7% |
| 3 | `ContinuousTime.Tick` | 17.7% |
| 3.1 | of which `World.UpdateVisibility` | 10.6% |
| 3.2 | of which the NPCs' AI (`CharacterAI.GetAction`) | 7.0% |
| 4 | `CapturedValues.Diff` and comparison | 4.4% |

The hidden-window game, by thread:

| Thread | Method | Share of the thread |
|---|---|---:|
| Game | `GraphicsDevice.PlatformPresent` (waiting for vsync) | 41.3% |
| Game | Drawing (`SadConsoleGameComponent.Draw`) | 19.8% |
| Game | of which re-rendering controls (`ControlHostRenderStep.Refresh`) | 12.8% |
| Game | `GameClient.Update` (apply 6.1%, of which hash 3.7% and capture 2.2%) | 6.8% |
| Server loop | `BroadcastUpdate` (hash 39.0%, capture and diff 35.2%) | 77.5% |
| Server loop | `PlayTick` (AI 17.2%) | 20.9% |

## 4. Findings

### 4.1 Synchronization

1. **Both sides capture and hash the full scope every tick.** The scope ([SyncScope](../../../src/ConsoleRoguelike.Multiplayer/Sync/SyncScope.cs)) is the current map with everything on it and everything it references, so each trader's stock is captured and hashed ten times a second even when nobody trades. At 0.5 s this was 2 updates a second. At 0.1 s it is 10, with the same work each. [Server](../../../src/ConsoleRoguelike.Multiplayer/Server/GameServer.cs#L816), [client](../../../src/ConsoleRoguelike.Multiplayer/Sync/WorldReplica.cs#L43).
2. **The client verifies every update at 0.1 s.** It skips verification only when another update is already waiting ([GameClient.TryApply](../../../src/ConsoleRoguelike.Multiplayer/Client/GameClient.cs)), which seldom happens when it keeps up. So the cost of verifying grows with the tick rate, on the game thread.
3. **The hash writes small pieces through `StreamWriter` into a `CryptoStream`**, which feeds SHA-256 block by block through an async state machine, and Newtonsoft writes each enum through reflection and escapes each key again, though the same keys repeat in every capture. These costs don't change the digest and can be removed without changing a byte of the canonical JSON. [StateHash](../../../src/ConsoleRoguelike.Multiplayer/Sync/StateHash.cs), [CanonicalJsonWriter](../../../src/ConsoleRoguelike.Multiplayer/Serialization/CanonicalJsonWriter.cs).
4. **`StateWriter` starts each entity's dictionary empty**, so it grows 3–4 times per entity, for about 1,250 entities per capture with 8 players. [StateWriter](../../../src/ConsoleRoguelike.GameRules/States/StateWriter.cs).
5. **Unchanged entities are written again in full.** The server already knows which entities didn't change (the diff is empty), and the client can tell by comparing its fresh capture with the values it keeps. Their canonical JSON would be identical to the last one. [StateChangeTracker](../../../src/ConsoleRoguelike.Multiplayer/Sync/StateChangeTracker.cs).
6. **The update is encoded once per peer.** `Broadcast` calls `Send` for each player and each connection serializes it again. 0.2 ms each, so 1.5 ms per tick hosting 8. [Broadcast](../../../src/ConsoleRoguelike.Multiplayer/Server/GameServer.cs#L931).
7. **Bandwidth is fine but no longer negligible:** 3–4 KB per update is 30–45 KB/s for each guest, about 2.5 Mbit/s of upload for a host with 7 guests over TCP.

### 4.2 Engine

1. **Visibility after every action.** `TurnProcessor.ExecuteAction` calls `World.UpdateVisibility`, which computes a field of view for each living player, after every NPC's action too. An NPC's step only changes what the players see when it blocks vision, and no character does today (`BaseCharacter.BlocksVision` is always false). [ExecuteAction](../../../src/ConsoleRoguelike.GameRules/Engine/Time/TurnProcessor.cs), [UpdateVisibility](../../../src/ConsoleRoguelike.GameRules/Worlds/World.cs).
2. **Every field of view scans every inhabitant** to find the ones that block vision. [TileMapFieldOfView](../../../src/ConsoleRoguelike.GameRules/Maps/TileMapFieldOfView.cs).
3. **NPCs compute whole fields of view to answer small questions.** `CharacterDetector.Detect` uses `World.GetVisibleCharacters` (one field of view), and `AttackBehavior` then asks `World.CanSee` for one tile, which computes the whole field of view again.
4. **The map has no index by position.** `IsOccupied`, `GetInhabitantAt` (a `SingleOrDefault` over every inhabitant) and `AddInhabitant` scan all inhabitants, and the A* grid of `FindPath` calls `IsOccupied` for every cell of its area, so a chase costs cells × inhabitants. This is the difference between the quiet and the wanted rows of §3.2 (1.4 → 4.2 ms). [TileMap](../../../src/ConsoleRoguelike.GameRules/Maps/TileMap.cs), [TileMapPathfinder](../../../src/ConsoleRoguelike.GameRules/Maps/TileMapPathfinder.cs#L23).
5. **Smaller allocations in the AI:** LINQ chains and new collections per NPC per tick (`HuntingDistances` rebuilds its obstacle set on each call, `StrollBehavior` searches the whole map when replanning, `WalkingDistances` builds the occupied set from every inhabitant). Ten times more often than before.

### 4.3 Allocations and collections

Each tick allocates 8 MiB with one player and 15 MiB with eight, mostly in capture (dictionaries and boxed values) and in the hash (strings and buffers). At 10 ticks a second that is a gen 1 collection every 2–4 ticks. In single player and when hosting, the server and the client share the process, so each collection pauses both. Most of it disappears with §4.1, which is why allocations are measured with every step instead of being a step of their own.

### 4.4 The game thread

1. **The character panel rebuilds every control on every update.** `InhabitantInfoScreen.UpdateView` calls `ClearControls` and creates them again, so SadConsole re-renders the control host. `MainScreen.Update` calls it again whenever the "action queued" flag changes, which happens on every step while walking. [MainScreen](../../../src/ConsoleRoguelike.Application/Screens/Main/MainScreen.cs#L71), [InhabitantInfoScreen](../../../src/ConsoleRoguelike.Application/Screens/Main/InhabitantInfoScreen.cs#L176).
2. **The map redraws its three layers on every update**, including every terrain cell, though most ticks only move a few characters and the camera only moves with the hero. [MapScreen.UpdateView](../../../src/ConsoleRoguelike.Application/Screens/Main/MapScreen.cs#L367).
3. **`RootScreen.OnWorldUpdated` runs twice per update** (once when the events arrive, once from `UpdateUI`), and each time it compares every known recipe.
4. **Each event looks up its presenter by comparing type names** over every presenter type and creates it with `Activator.CreateInstance`. With 20–30 events per tick, it is 200–300 lookups a second. [EventPresentationEngine](../../../src/ConsoleRoguelike.Application/EventPresentation/EventPresentationEngine.cs#L43).
5. **The melee attack animation was never seen** (corrected while implementing: this item first said it held updates back). Its presenter ended in the frame it started and its `Dispose` took the animation away, so no presentation took time. It now ends with its 0.15 s animation, which the clock waits for (§6.3). [MeleeAttackEventPresenter](../../../src/ConsoleRoguelike.Application/EventPresentation/Presenters/MeleeAttackEventPresenter.cs).

### 4.5 Not performance, but changed by the tick

Whatever is counted in rounds now passes five times faster ([Architecture §2.4](../../Architecture.md#24-continuous-time)). Balance is left for a later stage ([§8](#8-decisions), decision 2). Only hunger changes now, so playing at 0.1 s can be tested comfortably.

| # | What | At 0.5 s | At 0.1 s | Now |
|---|---|---|---|---|
| 1 | Hunger (`PlayerCharacter.FoodConsumptionRounds`) | 10 rounds: every 5 s | every second | **50 rounds**: every 5 s at speed 1 |
| 2 | Walking and attacking: one action per round | 2 per second | 10 per second | unchanged |
| 3 | Citizens' pauses: 10–30 rounds | 5–15 s | 1–3 s | unchanged |
| 4 | The crier: at least 100 rounds between remarks | 50 s | 10 s | unchanged |
| 5 | Cooldowns of abilities and items, expiring inhabitants | in rounds | five times shorter | unchanged |

## 5. Strategy

Ordered by gain and risk. Each step is measured with the tools of §2 against the previous one and keeps the involved tests passing.

### Step 1: synchronization with the same digests

1. Hash into `IncrementalHash` from a pooled UTF-8 buffer instead of `StreamWriter` into `CryptoStream`.
2. Write enums from a cached name per value, and keys from a cache of their escaped form, as the same few hundred keys repeat in every capture. Keep Newtonsoft's escaping for values.
3. Give each `StateWriter` the capacity its type needed the last time.
4. Reuse the canonical JSON of unchanged entities, if the first three leave the hash expensive: the server keeps the previous `EntityState` when the diff is empty, and the client when its fresh capture equals the values it keeps. Both still capture their live entities, so the client's verification stays independent: only the writing of identical bytes is skipped.

Verification as in step 7 of MovementPerformance: recorded states give byte-identical canonical JSON and the same digests, under other cultures too.

### Step 2: the engine

1. `UpdateVisibility` computes again only when something it depends on changed: the map, the living players, their positions and vision ranges, the terrain, or the positions of what blocks vision. Otherwise the result is the same set, so exploration and the intermediate visibility states don't change. The blockers are found once per call, not per field of view.
2. A position index in `TileMap`, kept by `AddInhabitant`, `MoveInhabitant` and `RemoveInhabitant`, for `IsOccupied`, `GetInhabitantAt` and the A* grid. Same answers, with the same exception when a position is taken.
3. One field of view per NPC turn: `CanSee` reuses the one `Detect` computed in the same turn for the same position and range.
4. The smaller allocations of §4.2.5, where the profile still shows them.

Verification: the same scripted ticks with fixed AI randomness give identical events, positions and visibility before and after, quiet, wanted and with 3 players, including a death, travel and a same-map teleport.

### Step 3: verify less often

`GameServerSettings.VerificationInterval` (500 ms by default) is the least time between two updates that carry a hash. Zero hashes every update, as before, so going back is changing one value. Updates that change the map and every update in turn-based time always carry one. The others carry it when the interval passed since the last one. The client verifies the updates with a hash, and as today skips those that a newer one follows. It changes the protocol (the hash becomes optional), so `GameProtocol.Version` goes up. Recovery stays the same: a mismatch or a gap in versions asks for a resync. At speed 3 every update is verified, as before.

### Step 4: the game thread

1. The character panel updates the labels it has instead of creating its controls again, and only when what it shows changed.
2. The map redraws terrain only when the camera moved, visibility changed or tiles changed, and otherwise only the characters and the item layers.
3. `OnWorldUpdated` once per update.
4. A dictionary from event type to presenter factory.

Verification: the Application tests of the map, the character panel and continuous time, a hidden-window run, and one full-window check of the map and the panel, since their output changes how it is drawn.

### Step 5: multiplayer

1. Encode a broadcast update once and send the same bytes to every peer, keeping the per-connection order, limits and failure handling.
2. Measure a TCP guest at 0.1 s by hand, as before ([MovementPerformance §11](MovementPerformance.md#11-decisions)).
3. Only if bandwidth turns out to matter, look at the size of the update.

### Progress checklist

1. [x] Lower the tick to 0.1 s and measure single player, a wanted party, 3 and 8 players.
2. [x] Slower hunger (§4.5).
3. [x] Step 1: hash through `IncrementalHash`, cached enum names and keys, `StateWriter` capacity. Digests pinned.
4. [x] Step 2: visibility only when its inputs change, position index in `TileMap`, one field of view per NPC turn. Finding the blockers once per call wasn't needed: a field of view is now only computed when something changed.
5. [x] Step 3: `VerificationInterval`.
6. [x] Measure again.
7. [x] §6.1: the three speeds.
8. [x] §6.2: held keys without the repeat delay.
9. [x] §6.3: the clock waits for animations.
10. [x] Step 4: the character panel, the map and the event presenters. `OnWorldUpdated` once per update was left: cheap, and it decides the screens' state.
11. [ ] Step 5: one encoding per broadcast. TCP guest by hand.
12. [ ] Step 1.4, if the hash is still expensive.
13. [x] Final headless measurements. The hidden-window acceptance check is open (§10).

## 6. Features that come with the tick

### 6.1 Three speeds

| Speed | Tick |
|---|---|
| 1 | 100 ms (new games start in it) |
| 2 | 250 ms |
| 3 | 500 ms |

1. **F2** makes it faster (towards speed 1) and **F1** slower (towards speed 3), stopping at 1 and 3. Only on the map, like Tab, and from any player of the game, also a dead one.
2. The world keeps its `GameSpeed` like its `TimeMode`: it is part of the captured progress, so updates carry it, saves keep it and loading resumes in it. Saves without it load at speed 1.
3. A new message, `SetGameSpeed`, goes to the server, which changes it on its loop with a `GameSpeedChangedEvent` (who changed it and to which speed). The log says it in every language, and the character panel shows "[F1][F2] Speed 1" over the turn line. `GameProtocol.Version` is 7, so saves of version 6 don't load.
4. The rules don't know how long a tick is: the server maps each speed to its interval (`GameServerSettings.TickIntervals`) and starts the clock again with it. Changing speed in turn-based time only changes the value.
5. `MapScreen`'s "occupant just changed" time follows the current tick instead of the default one.

### 6.2 Held keys without the repeat delay

SadConsole repeats a held key after `InitialRepeatDelay` and then every `RepeatDelay`. The game sets the initial delay to 120 ms for every key, long enough that a tap doesn't become two presses and short enough not to be noticed, and keeps the repeat rate. In continuous time the client still sends at most one action every 50 ms and the server plays one per tick. In turn-based time a held key walks at the repeat rate, as it did after the old delay.

### 6.3 The clock waits for animations

Every client sees what every other one sees (the vision is shared), so a presentation that takes time is played by everyone.

1. In continuous time, a client tells the server with `PresentingChanged(true)` when a presentation is still going at the end of a frame (today, the melee animation, whose presenter now waits for it), and `PresentingChanged(false)` when the events it had are all presented. In turn-based time the animation also plays whole, before the next turn is shown.
2. The server drops the ticks that arrive while any connected player is presenting. Who disconnects stops counting. A tick may happen before the message arrives: that client applies the update after its animation, as it does today.
3. Turn-based time doesn't use the clock, so nothing changes there.

## 7. Acceptance checks

1. **Smoothness (the aim):** at 0.1 s, at most 1% of the frames over 25 ms in the hidden-window run, idle and walking, as [ContinuousTime §7.5](ContinuousTime.md#75-performance-now-and-in-the-optimization-session) proposed. Today: 3.0% idle and 17.8% walking.
2. **Headroom on the server:** a tick with 3 players under 25 ms at p95 for both sides together (a quarter of the tick), so a slower computer or a busier map still keeps 10 rounds a second. Today: 23 ms for both sides, 12 ms of which on the server.
3. **The client's share:** what a frame spends on an update under 4 ms at p95 with 3 players. Today: 12 ms.
4. **Allocations** per tick halved at least: under 5 MiB with 3 players. Today: 9.8 MiB.
5. **Identical behavior:** the comparisons of steps 1 and 2, then the involved tests of each step. The full suite is yours.
6. If a target can't be reached, the closest result is recorded with what is left, as in MovementPerformance §10.

## 8. Decisions

1. Clients verify at most every 500 ms, always on a change of map and in turn-based time. It is one setting, `GameServerSettings.VerificationInterval`, and zero verifies every update.
2. Balance is for a later stage. Hunger is 80% slower now (one food every 50 rounds) to test at 0.1 s comfortably.
3. Animations are played whole by every client in vision: the clock waits while any of them presents one (option A, §6.3), instead of every update waiting for every client.
4. The target is **3 players**. TCP is tested by hand.
5. Three speeds, changed by any player with F2 (faster) and F1 (slower) without wrapping around, saved with the game, starting at speed 1 (§6.1). `+` and `-` stay the zoom.
6. Held keys repeat without the long initial delay for every key, with a short one so a tap stays one press (§6.2).

## 9. Results

### 9.1 Cost of one tick, 3 players (tool 1)

Milliseconds, p50 / p95, quiet route. "After" hashes one tick in five, as `VerificationInterval` does at speed 1.

| Phase | Before | After |
|---|---:|---:|
| Engine tick | 2.65 / 6.27 | 1.45 / 3.62 |
| Server: visibility, events, capture and diff | 2.92 / 8.14 | 2.60 / 6.66 |
| Server: hash | 3.42 / 6.84 | 0.00 / 4.41 |
| Client: verify (capture and hash) | 5.29 / 11.10 | 0.00 / 7.18 |
| **Whole tick, both sides** | **17.49 / 23.37** | **5.31 / 17.27** |
| Allocated per tick, both sides | 9.8 MiB | 4.3 MiB |
| Gen 0 / 1 / 2 collections in 300 ticks | 183 / 92 / 1 | 81 / 42 / 2 |

With the city hunting the party the whole tick is 6.90 / 20.40 ms and 5.2 MiB. One engine tick alone went from 2.65 to 0.76 ms at the median in the first measurement after step 2. The rest of the variation between the two step 2 runs is the AI, whose randomness can't be fixed.

1. **Step 1** kept every digest: 43 recorded worlds (1 and 3 players, quiet and hunted) gave the same hash, world JSON and scope JSON as before, in English and German cultures. It saved only 7% of the hash: SHA-256 itself is now a fifth of it, as each hash writes about 430 KB of JSON. Writing less often (step 3) is what paid.
2. **Step 2** was checked in play: after each of 520 ticks the visible tiles were the same as a fresh computation and the occupancy the same as looking at every inhabitant, and every server hash matched the replica's.
3. **Speed** changed the pinned digest of `CapturedValuesTests` once, as the progress got the speed.

### 9.2 The real game, single player (tool 2)

| Metric | 0.5 s tick | 0.1 s tick, before | 0.1 s tick, after steps 1–3 and the features |
|---|---:|---:|---:|
| Rounds per second | 2.00 | 10.00 | 9.99 |
| Frames over 25 ms, idle / walking | 3.3% / 3.6% | 3.0% / 17.8% | 16.7% / 17.6% |
| Collections in 10 s idle, gen 0 / 1 | 10 / 4 | 48 / 24 | 22 / 11 |
| Time between presented steps, p50 / p95 / max | 500 / 1000 / 1001 ms | 100 / 700 / 717 ms | 100 / 117 / 201 ms |

1. The held key no longer waits: p95 117 ms against 700 ms.
2. Applying updates went from 6.8% to 1.8% of the game thread in the profiles. What is left on it is drawing (22%), most of it re-rendering the panel's controls (12%), which step 4 addresses. Step 4 was done after this run and isn't measured in the real game.
3. The idle frames over 25 ms rose in this run although no work on the game thread grew in the profile. One run per build can't tell whether it is the machine: it is the first thing to measure again (§10).

### 9.3 Three players on one computer

After step 4, three hidden-window games on the same computer: Ana hosting and Bo and Cy joining over TCP at 127.0.0.1, all through the menus, at speed 1. Each measured 10 s idle and 12 s holding D and A in turns of 2 s. The three share one CPU and GPU, so it is harder than three computers.

| Player | Rounds/s | Frames over 25 ms, idle / walking | Missed frames (over 33 ms), idle / walking | Steps p50 / p95 |
|---|---:|---:|---:|---:|
| Ana (host, with the server) | 9.98 / 10.00 | 1.7% / 16.5% | 0.2% / 1.8% | 100 / 117 ms |
| Bo | 10.00 / 10.00 | 1.0% / 9.6% | 0.0% / 0.0% | 100 / 118 ms |
| Cy | 10.00 / 10.00 | 0.8% / 10.1% | 0.0% / 0.0% | 100 / 117 ms |

1. Idle is about at the 1% aim. Walking isn't: most of those frames take 25–33 ms, and only the host misses whole frames, 1.8% of them.
2. What remains while walking is the camera: it moves with every step, so the terrain is drawn again ten times a second.

### 9.4 Acceptance checks

| # | Check | Result |
|---|---|---|
| 1 | At most 1% of the frames over 25 ms | **Met idle** with 3 players (0.8–1.7%), **not while walking** (9.6–16.5%, §9.3) |
| 2 | 3 players, under 25 ms at p95 for both sides | **Met**: 17.3 ms (20.4 hunted) |
| 3 | The client's share under 4 ms at p95 | **Met on 4 updates of 5** (0.5 ms). An update that is verified costs 7.2 ms at p95 |
| 4 | Allocations under 5 MiB with 3 players | **Met**: 4.3 MiB |
| 5 | Identical behavior | Checked as §9.1 says; involved tests pass |

## 10. Left

1. **Walking frames**: the terrain is drawn again on every step, as the camera follows the hero (§9.3). Shifting the drawn surface by the camera's step and drawing only the new edge would leave a few cells per step.
2. **The verified updates on the client**: capture (about 3 ms) and hash (about 4 ms) on the game thread every 500 ms. Hashing the captured scope on a worker, which ContinuousTime §7.5 found safe, would leave the capture.
3. **Step 5** (one encoding per broadcast) and the TCP guest by hand. With 3 players a second and third encoding cost about 0.4 ms per tick.
4. **Step 1.4**, reusing the JSON of unchanged entities, only if the hash shows up again.
