# Movement performance in Lindernix

**Status: finished.** Steps 1 to 8 of the [checklist](#progress-checklist) are done: step 7 more than recovered what crafting's stock had added ([§8](#8-direct-canonical-writing-step-7)) and step 8 halved what was left of synchronization ([§9](#9-cheaper-capture-and-comparison-step-8)). Steps 9 and 10 weren't required, and further optimization was left for a later stage ([§10](#10-left-for-a-later-stage)). Every decision is in [§11](#11-decisions).

State synchronization is the largest measured cost of a step. The new city has more inhabitants and inventories, and both the server and the client capture and hash that state after every accepted step. In a hidden-window single-player run, the median gap between held-key steps rose from **50 ms before the city update to 98 ms in current Lindernix**. NPC turns add spikes, especially when several NPCs need new routes in the same round.

**Behavior preservation is required.** Keep the same input rules, action validation and costs, turn order, NPC decisions and route tie-breaks, shared visibility, events and presentation order, saves, and multiplayer recovery. Improve responsiveness by doing the same work faster and skipping work only when the result is provably identical. Keep the current movement repeat settings, pending-action and presentation gates, and interaction rules.

## 1. Baseline

The audit compared `cdf4b6d`, immediately before the Lindernix implementation, with `b335ece`, the original Lindernix build. Both used Release builds on Windows with .NET 6. See [Architecture](../../Architecture.md#22-game-loop-turn-processing) for the turn loop and [the synchronization overview](../../Architecture.md#112-keeping-copies-in-sync-sync) for what goes into an update.

### Held movement in the real game

Each build ran from its normal entry point with the MonoGame window hidden and the single-player in-memory server. The probe held **D** for ten steps near the starting area, then held **A** for ten steps back. It repeated the route six times in each build and recorded the frame on which each new hero position was presented. The table uses 80 intervals per build after dropping the first two traversals and the first two steps of each sampled traversal. This excludes the initial key-repeat delay and direction changes. The two cities have different layouts and the routes started at each build's default spawn.

| Metric | Before Lindernix | Current Lindernix |
|---|---:|---:|
| Time between presented steps, p50 / p95 | 50.0 / 50.1 ms | 98.2 / 121.3 ms |
| Time between rendered frames, p50 / p95 | 16.7 / 23.5 ms | 16.7 / 43.7 ms |
| Local refusals during 120 successful steps | 0 | 56 |

There were zero invalid movement results in these runs. A local refusal occurs before a command reaches the server. The held-key figures are from one run per build on this machine.

### Cost of one successful step

A temporary headless probe ran `GameEngine.Next`, captured the server's update with `StateChangeTracker`, then applied it to a `WorldReplica` and checked that the hashes matched. Each build ran three fresh generated worlds with one unequipped 100-SP hero, alternating between nearby free tiles at the start. Each run discarded 40 warm-up steps and measured 150 steps in each round category. The timings exclude input, message framing and transport, presentation, and rendering. Generation and AI were allowed to vary between runs.

| Phase | Before Lindernix p50 / p95 | Current Lindernix p50 / p95 |
|---|---:|---:|
| Simulation, hero keeps the turn | 0.02 / 0.03 ms | 0.03 / 0.05 ms |
| Simulation, step ends the round | 0.50–0.52 / 0.88–1.09 ms | 2.94–3.09 / 12.55–14.38 ms |
| Server event capture, state diff and hash, hero keeps the turn | 4.60–4.77 / 8.56–9.46 ms | 28.46–31.47 / 45.01–52.30 ms |
| Client apply and verification, hero keeps the turn | 4.28–4.56 / 8.32–9.52 ms | 27.10–30.56 / 42.13–48.94 ms |
| All three phases, hero keeps the turn | 9.66–10.18 / 14.90–19.35 ms | 56.91–61.30 / 78.52–91.94 ms |
| All three phases, step ends the round | 11.17–12.18 / 15.39–18.55 ms | 60.04–66.70 / 79.86–100.12 ms |

The table reports the range of the three runs' percentiles. The maps are both 128×64. The new city had 43 NPCs and roughly 411–427 captured entities per update, up from 11 NPCs and 84–88 entities. On steps where the hero kept the turn, server capture and client apply together allocated about **42 MiB per step**, up from about 11 MiB. With a pre-captured city state, one call to the hash method took 20–24 ms at the median and allocated about 15 MiB. The live path runs it on both sides of the update.

## 2. Networking and state synchronization

### What the server sends

| # | When | Message |
|---|---|---|
| 1 | Game start, reconnect, or client-requested resync | `FullSnapshot` carries the compressed `WorldState`, network ID table, and player information. The world includes all reachable maps and captured entities. |
| 2 | An action produces state changes or events, or an away player's turn advances on connect or disconnect | A versioned `StateUpdate` carries new entities, changed entity fields, map changes, progress, ordered events, and the verification hash. `NetworkIdsAssigned` precedes it when needed. A change to terrain currently carries that map's whole tile array. |
| 3 | The state and event queue are unchanged | No `StateUpdate` is sent. The server captures and compares the scope to make that decision. The baseline also hashed the scope before making that decision. An invalid move can still produce a separate `ActionRejected`. |

The expensive rebuild is the **in-memory synchronization scope**. `SyncScope` captures the current map, the previous map on travel, the players, event references, and the entities those records reference. This includes every merchant's inventory in Lindernix even during a quiet walk. The server captures and diffs the scope. The client applies changes, reconstructs events, recaptures the live scope, and verifies the hash before clearing the action-pending flag. In the baseline, each hash built a JSON tree, built a sorted copy, then created a string and UTF-8 bytes. This path runs in single player too. [Full snapshot and update paths](../../../src/ConsoleRoguelike.Multiplayer/Server/GameServer.cs#L611), [scope](../../../src/ConsoleRoguelike.Multiplayer/Sync/SyncScope.cs#L15), [server capture](../../../src/ConsoleRoguelike.Multiplayer/Sync/StateChangeTracker.cs), [client verification](../../../src/ConsoleRoguelike.Multiplayer/Sync/WorldReplica.cs#L43), [canonical JSON](../../../src/ConsoleRoguelike.Multiplayer/Serialization/StateJsonSerializer.cs#L61).

### Serialization and transport costs

One headless run with the current city encoded and decoded the real `StateUpdate` message before applying it. It measured 150 steps per round category after 40 warm-up steps. The figures cover JSON processing and exclude socket latency, receive-queue delay, and framing.

| Message | JSON payload, p50 / p95 | Encode, p50 / p95 | Decode, p50 / p95 |
|---|---:|---:|---:|
| Step where the hero keeps the turn | 654 / 655 bytes | 0.09 / 0.12 ms | 0.09 / 0.12 ms |
| Step ending the round | 12,662 / 13,423 bytes | 0.42 / 0.71 ms | 0.74 / 2.16 ms |

The initial `FullSnapshot` envelope in that run was **147,391 bytes**, including an 87,443-byte compressed world encoded into the envelope. The round-ending update can therefore cost more than a quiet step, while the largest measured cost remains building and checking the synchronization state.

`BroadcastAsync` sends the same message to each connected peer in sequence. `Connection.SendAsync` serializes it per recipient, and `MessageFraming` copies it into a fresh length-prefixed buffer. The in-memory transport makes another copy when it queues the write. At game start the server already captures one `WorldState`, then compresses it inside each peer's send. Once synchronization is cheaper, measure the benefit of sharing the encoded payload for a single broadcast and the compressed world for the initial snapshot. Reconnect and resync still need a snapshot of the current version. [Broadcast loop](../../../src/ConsoleRoguelike.Multiplayer/Server/GameServer.cs#L717), [connection](../../../src/ConsoleRoguelike.Networking/Connections/Connection.cs#L75), [framing](../../../src/ConsoleRoguelike.Networking/Framing/MessageFraming.cs), [in-memory pipe](../../../src/ConsoleRoguelike.Networking/Transports/BytePipe.cs).

## 3. Engine and presentation

1. **Most round-ending pathfinding time comes in bursts.** Ten patrol guards and fifteen citizens can use the unbounded `WalkingDistances` search to choose or replan a stroll. Sentries use a similar search to return to their posts. In three engine-only runs of the quiet route with 300 measured steps each, round-ending steps ran one distance search at the median and two at p95. The searches visited about 11,768 tiles combined at p95 and took 3.82–5.29 ms at p95 across the runs. Start by iterating neighbors directly and reducing allocations while keeping neighbor order and distance tie-breaks. Building the A* grid in `TileMap.FindPath` also scans the inhabitant list for each walkable cell. If this shows up in a chase, build an occupancy set once per search and keep the same grid, destination exception, and search limit. [Stroll replanning](../../../src/ConsoleRoguelike.Demo/Characters/AI/StrollBehavior.cs#L81), [distance search](../../../src/ConsoleRoguelike.Demo/Characters/AI/WalkingDistances.cs), [A* grid](../../../src/ConsoleRoguelike.GameRules/Maps/TileMapPathfinder.cs#L28).
2. **Visibility is recalculated throughout the round.** The same engine probe measured 49 shared-visibility updates and 97 total field-of-view calls, including NPC queries, on a median round-ending step. Shared visibility took 0.40–0.59 ms at the median across the three runs. Reuse the computed result while the map, living party, vision ranges, positions, and sight blockers are unchanged. Cache blocker positions separately for NPC queries if that scan still costs time. Preserve when tiles become explored, including intermediate visibility states during a round, same-map teleports, and the last view on party death. [Action execution](../../../src/ConsoleRoguelike.GameRules/Engine/GameEngine.cs#L85), [shared vision](../../../src/ConsoleRoguelike.GameRules/Worlds/World.cs#L110), [shadowcasting](../../../src/ConsoleRoguelike.GameRules/Maps/TileMapFieldOfView.cs).
3. **Validated actions calculate their resource costs repeatedly.** `GameEngine.ExecuteAction` asks for costs to check affordability before validation. `BaseCharacter.PerformAction` asks twice more after validation, once to check and once to debit. A normal walk therefore allocates three one-entry dictionaries, and `PassAction` creates empty ones. Measure reuse within the post-validation payment step and avoid allocating collections on known fixed-cost paths if worthwhile. Preserve the validation order, resource debits and events, and SP debt. A cache across validation needs proof that costs are identical at both points. The successful step where the hero kept the turn took about 0.03 ms of engine time in the original benchmark, so this comes after sync, pathfinding, and visibility. [Engine check](../../../src/ConsoleRoguelike.GameRules/Engine/GameEngine.cs#L85), [payment](../../../src/ConsoleRoguelike.GameRules/Characters/BaseCharacter.cs#L462), [walk cost](../../../src/ConsoleRoguelike.GameRules/Characters/Actions/WalkAction.cs#L90).
4. **Longer updates consume opportunities to handle an existing movement repeat.** `DefaultState` reads SadConsole's repeat-generated `IsKeyPressed` events. While an action is pending, the session can refuse a repeat. While events are being presented, `MainScreen` skips movement input. Reducing the time spent in these paths can restore cadence with the current keyboard handling and walk interactions. On a city round of about 100 events, presenter lookup and construction are repeated per event, and `MapScreen.UpdateView` redraws and marks all three layers dirty after a batch. Profile presentation and draw separately before optimizing either. Water animation already redraws only the visible animated cells every 400 ms. [Movement input](../../../src/ConsoleRoguelike.Application/Screens/Main/States/DefaultState.cs#L14), [input and presentation gates](../../../src/ConsoleRoguelike.Application/Screens/Main/MainScreen.cs#L60), [event presentation](../../../src/ConsoleRoguelike.Application/EventPresentation/EventPresentationEngine.cs), [map redraw](../../../src/ConsoleRoguelike.Application/Screens/Main/MapScreen.cs#L167).

## 4. Implementation plan

1. **Make the baseline repeatable.** Record input-to-presentation, repeat intervals, engine timings, capture and diff, canonicalization and hash, bytes and time per peer, client apply, presentation, redraw, allocations, and GC pauses. Sample timestamps in memory and report after the run. Compare the same Release configuration, routes, equipment, zoom, and warm-up. Include a quiet route, a doorway or market, a wanted-party chase, and a smaller forest or cavern. Use the hidden window for input and headless runs for attribution.
2. **Make the existing verification cheaper first.** Emit the same canonical JSON in sorted order without building a second JSON tree. Test streaming UTF-8 into the hash if encoding remains expensive. Pin the digest and its ordering rules with tests for nested values, entity and map references, tiles, and placements. Compute a digest only when the existing state comparison or event list indicates that a `StateUpdate` will be sent. Keep updates with events even when fields are unchanged.
3. **Build deltas from tracked mutations if capture still dominates.** Keep full snapshots for start, reconnect, resync, and saves. Give the hot path a synchronization-specific capture that omits save-only data, such as the full visibility grid, and reuses tile bytes until terrain changes. Track mutations at map, turn, character and item mutation sites, then recapture and diff only changed records. An event list alone misses changes such as `Pass` setting `TurnState`. Track nested inventory and equipment changes and include both maps during travel and the entities referenced by events, even after removal. Version or otherwise invalidate the cached captures at these mutation sites, and compare the incremental deltas against the existing full-scope capture on the same action stream before switching. The live client replica still needs independent verification. Reusing cached server values or trusting only the IDs in a delta could hide corruption on an untouched tile or entity, including the existing test that detects an altered tile. Reuse canonical fragments only with equivalent invalidation and coverage, and keep the same ordered deltas, events, and version-gap and hash-mismatch recovery. [Map capture](../../../src/ConsoleRoguelike.GameRules/States/StateCapture.cs#L118), [pass and turn state](../../../src/ConsoleRoguelike.GameRules/Characters/BaseCharacter.cs#L478), [corruption recovery test](../../../tests/ConsoleRoguelike.Multiplayer.Tests/Server/GameServerGameTests.cs#L238).
4. **Reduce the measured engine costs.** Optimize `WalkingDistances` with the same traversal and tie-breaks, and cache visibility under the conditions above. Benchmark an occupancy set for the A* grid and then consider the smaller action cost allocations. Keep the engine's existing stopping points and processing of multi-round SP debt, map changes, death, and away players. [Turn-loop regression](Lindernix.md#turns-without-a-fixed-limit).
5. **Remove repeated client and transport work where it measures well.** Reuse the client's turn-queue membership and faction hostility collections when they still match the expected state. Keep applying round, index, and removal state, and retain the full restore when any of those collections has diverged. If presenter lookup or drawing costs show up, cache lookups and skip redundant layer redraws with the same presentation order and animation timing. For multiple peers, test sharing one immutable encoded broadcast payload while keeping the per-connection send order, limits and failure handling. Keep ID assignments ahead of dependent updates and retain heartbeat and disconnect behavior. Compress the initial world once for all players starting that game. Profile framing copies and TCP send waits before broader networking changes. [Replica progress](../../../src/ConsoleRoguelike.Multiplayer/Sync/WorldReplica.cs#L118), [broadcast](../../../src/ConsoleRoguelike.Multiplayer/Server/GameServer.cs#L717).

### Progress checklist

1. [x] Establish the quiet Lindernix baseline with headless timings and a hidden-window held-key route.
2. [x] Stream canonical JSON from one tree into SHA-256. Pin the original digest and canonical ordering with regression tests.
3. [x] Compute the server hash only when sending a `StateUpdate`. Keep the rejection path and ordered event delivery.
4. [x] Reduce `WalkingDistances` allocations and path reconstruction cost with the existing traversal and tie-breaks.
5. [x] Compare the first changes with the baseline and run the complete Release suite.
6. [x] Prototype hashing directly from captured records and measure the remaining full-scope capture cost.
7. [x] Integrate direct canonical writing after verifying the original digest across saves, map changes, item and entity changes, and resync.
8. [x] Reduce remaining capture and diff costs. Evaluate mutation tracking against full capture before switching.
9. [ ] (Left for a later stage.) Measure and optimize repeated visibility work. Validate the engine in crowded and hostile routes, including A* grid construction.
10. [ ] (Left for a later stage.) Profile client presentation and transport with a TCP guest. Evaluate reuse of unchanged progress, encoded broadcasts, and initial snapshot compression.

## 5. Acceptance checks

1. (An aim, not a requirement.) On the same machine and quiet test route, aim for held-key p95 within one 60 Hz frame of the pre-city result, about **67 ms**, with the current repeat and input rules. Compare several runs and record the first keypress separately from steady repeat. Track round-ending p95 separately so a smooth median does not hide NPC spikes.
2. As an intermediate target, cut server capture and client apply p95 costs and their combined allocations by at least half. Record the result for both kinds of step before undertaking broader cache changes. Verify no extra snapshots during normal movement and no per-peer re-encoding if payload sharing is implemented.
3. Compare the optimized and baseline outputs for the same scripted inputs and controlled AI randomness. Check identical turns, costs, paths and tie-breaks, fog, event sequence, and final state. Include a blocked walk, an interaction reached by walking, resource debt, a doorway encounter, a chase, a death and resurrection, travel, and local held movement during a pending action.
4. Run `dotnet test src/ConsoleRoguelike.sln -c Release`. The audit baseline passed **4,383 tests**. Repeat the hidden-window route and validate single player and a TCP guest. Check ordered deltas and events, hash mismatch and version-gap recovery, reconnect, trade, shared stash, and existing save loading. [Testing guide](../../Testing.md).

## 6. First implementation results

1. **State verification.** The serializer writes sorted keys directly from the existing JSON tree into the hash stream. Both builds produced the same digest for the same captured Lindernix state. The server hashes after deciding whether an update is needed, so empty updates incur capture and comparison only. The regression tests cover the original digest, nested JSON ordering, normal deltas, rejection of an invalid step, and resync after a mismatch. [Canonical writer](../../../src/ConsoleRoguelike.Multiplayer/Serialization/StateJsonSerializer.cs#L61), [hash](../../../src/ConsoleRoguelike.Multiplayer/Sync/StateHash.cs#L17), [send decision](../../../src/ConsoleRoguelike.Multiplayer/Server/GameServer.cs#L611).
2. **NPC distance searches.** The breadth-first search iterates the same directions directly and reads the current distance once per cell. It builds the path from destination to origin and reverses it once. A regression test pins which route wins when two are equally short. [Distance search](../../../src/ConsoleRoguelike.Demo/Characters/AI/WalkingDistances.cs), [route test](../../../tests/ConsoleRoguelike.Demo.Tests/Characters/AI/WalkingDistancesTests.cs).

### Fixed-state measurements

Each build ran 200 measured iterations after 40 warm-up iterations in Release on the same Windows machine. Both loaded the same generated Lindernix snapshot. The isolated hash used 406 captured entities. The distance benchmark searched the same 5,876 cells and reconstructed a 156-step route from the west gate.

| Operation | Before p50 / p95 | After p50 / p95 | Mean allocation before → after |
|---|---:|---:|---:|
| Hash one captured city state | 19.94 / 32.02 ms | 10.10 / 15.50 ms | 15,418 → 8,026 KiB |
| Run one distance search and reconstruct its path | 1.87 / 2.42 ms | 1.16 / 1.23 ms | 1,241 → 412 KiB |

### Whole-step measurements

Each build also ran the headless walk probe twice from the same snapshot, with 40 warm-up steps and 150 measured walks per round category in each run. Values are ranges of the two runs' percentiles. NPC decisions can vary after loading because AI routes and random state are transient. Each update passed the server-to-replica hash check. Timings include simulation, capture and hashing on the server, and applying and verifying state on the replica.

| Phase | Before p50 / p95 | After p50 / p95 |
|---|---:|---:|
| Whole step, hero keeps the turn | 54.21–57.08 / 70.66–74.65 ms | 35.07–35.23 / 50.64–51.17 ms |
| Whole step, round ends | 58.86–62.32 / 74.48–80.84 ms | 42.23–42.58 / 56.32–57.58 ms |
| Server capture, diff and hash, hero keeps the turn | 26.14–26.50 / 41.56–45.99 ms | 17.44–17.65 / 22.71–23.74 ms |
| Client apply and verification, hero keeps the turn | 28.73–29.13 / 41.69–43.44 ms | 16.81–16.93 / 32.38–33.02 ms |
| Server capture, diff and hash, round ends | 26.16–26.34 / 39.06–42.79 ms | 20.62–20.67 / 26.37–29.78 ms |
| Client apply and verification, round ends | 27.82–28.73 / 43.69–45.33 ms | 18.24–18.49 / 34.57–35.86 ms |
| Simulation, round ends | 2.88–2.89 / 11.48–18.36 ms | 2.13–2.18 / 5.25–6.24 ms |

Server capture and client apply together allocated about **41.5 MiB → 27.0 MiB** per quiet step, a 35% reduction. They allocated about **42.5 MiB → 28.0 MiB** when the round ended. The largest remaining measured cost is still synchronization. These results leave room to reduce replica verification and the work of rebuilding the synchronization scope.

### Held movement in the real game

The same hidden-window input probe ran once per build in Lindernix. Both runs used a fresh game and the same east-west route from `(8, 34)`. Each completed 120 successful steps with 80 sampled repeat intervals after warm-up and initial key-repeat exclusions. The pending interval is the time between the first rendered frame that observed a pending action and the first that observed it cleared.

| Metric | Before | After |
|---|---:|---:|
| Time between presented steps, p50 / p95 | 100.0 / 119.9 ms | 100.1 / 101.3 ms |
| Time between rendered frames, p50 / p95 | 16.7 / 41.9 ms | 16.7 / 34.5 ms |
| Observed pending interval, p50 / p95 | 63.9 / 87.6 ms | 51.4 / 60.8 ms |
| Local repeat refusals | 33 | 4 |

Held movement had fewer stalls in this run. The median step interval stayed at about 100 ms, and the 67 ms p95 target remains open. The pending interval fell by about 27 ms at p95. Keep the existing input rules and use the next capture and replica improvements to test whether more steps can finish before the next repeat. TCP latency and hostile-city performance remain separate measurements on the checklist.

All **4,386 tests** passed with `dotnet test src/ConsoleRoguelike.sln -c Release --no-restore`.

## 7. Follow-up measurements

A temporary Release probe compared the first-pass build (`c40327b`) with a canonical writer that serializes the captured records directly into the hash stream. It reused the same 406-entity Lindernix snapshot, with 40 warm-up and 200 measured iterations. The prototype and the first-pass build produced identical digests for that snapshot and 150 subsequent movement states. The measurements isolate hash and capture work from the game window and transport.

| Operation | p50 / p95 | Mean allocation |
|---|---:|---:|
| First-pass hash, using one JSON tree | 11.60 / 19.22 ms | 8,026 KiB |
| Prototype hash, writing directly from captured records | 4.50 / 7.06 ms | 1,582 KiB |
| Capture the city scope | 3.33 / 6.85 ms | 5,300 KiB |
| Capture and compare an unchanged city scope on the server | 4.90 / 9.92 ms | 6,239 KiB |

1. **Remove the remaining JSON tree from the hash.** This probe measured a 61% drop in median hash time and an 80% drop in allocations per hash. Both server and client benefit. Before integration, verify the canonical output across captured value types, including ordering, numeric formatting, UTF-8, and entity and map references. Keep the full live-scope verification, then rerun the hidden-window route to measure its effect on movement. [Hash](../../../src/ConsoleRoguelike.Multiplayer/Sync/StateHash.cs), [canonical writer](../../../src/ConsoleRoguelike.Multiplayer/Serialization/StateJsonSerializer.cs#L61).
2. **Reduce the cost of each capture before adding mutation tracking.** The full capture still allocates about 5 MiB. `StateValues` repeats constructor and property discovery for captured values, `StateCapture` copies fog and map links that the hash and map delta do not use, and `CapturedValues` copies lists before comparing them. Verify these changes independently so the current hash coverage and snapshot behavior remain intact. Mutation tracking can follow if capture is still expensive. [Value capture](../../../src/ConsoleRoguelike.GameRules/States/StateValues.cs), [map capture](../../../src/ConsoleRoguelike.GameRules/States/StateCapture.cs#L118), [state comparison](../../../src/ConsoleRoguelike.Multiplayer/Sync/CapturedValues.cs).
3. **Measure the client frame timeline again after lowering synchronization costs.** Record when an update arrives, when the client finishes applying it, when the walk event is presented, and when the next repeat can be handled. The earlier median held-key interval stayed near 100 ms while pending time improved, so a hidden-window run is needed to see whether the next changes recover a repeat opportunity. Keep input rules and event ordering. Visibility, chase pathfinding, and repeated encoding for TCP peers are follow-up measurements for busy rounds and multiplayer. [Client update](../../../src/ConsoleRoguelike.Multiplayer/Client/GameClient.cs), [input and presentation](../../../src/ConsoleRoguelike.Application/Screens/Main/MainScreen.cs#L60).

## 8. Direct canonical writing (step 7)

[Crafting](Crafting.md) took Lindernix from about 500 to 624 captured entities, most of them new stock. `StateJsonSerializer` now writes canonical JSON with [CanonicalJsonWriter](../../../src/ConsoleRoguelike.Multiplayer/Serialization/CanonicalJsonWriter.cs), which walks the captured records without building a JSON tree, and `GameTypeNames` caches the short name of each type. What is captured, hashed, sent and verified is unchanged, so the protocol and the saves are too.

### Headless cost of one step

A Release probe walked a hero back and forth in one generated world, with the phases of the server and of a replica that verifies every hash. "Without the stock" is the same world with crafting's additions removed from the traders, an approximation of the city before crafting. The two builds alternated for two runs each, with 100 warm-up and 150 measured steps. The ranges are the two runs' percentiles.

| Phase, p50 / p95 in ms | Without the stock, old writer | With the stock, old writer | With the stock, new writer |
|---|---:|---:|---:|
| Hash | 18.10–19.38 / 26.67–28.66 | 22.82–23.54 / 30.01–33.36 | 3.87–3.97 / 11.10–11.47 |
| Server capture, diff and hash | 28.93–29.92 / 44.27–47.37 | 36.86–37.08 / 49.96–50.65 | 13.44–13.60 / 20.09–21.12 |
| Client apply and verification | 25.13–26.06 / 37.15–40.64 | 31.56–32.44 / 38.37–41.66 | 10.98–11.57 / 20.75–22.28 |
| Server and client allocations per step | 30.0 MiB | 33.6 MiB | 15.9 MiB |

The stock still has a cost relative to a city without it: about 3.5–3.8 ms per step for both sides together with the new writer, against about 14 ms with the old one.

### Held movement in the real game

One hidden-window run per build, in Release, on the route from `(8, 34)`: 14 steps east and back, six times, dropping the first two traversals and the first two steps of each. "Waiting" is the time the client didn't have the turn.

| Metric, p50 / p95 in ms | Old writer | New writer |
|---|---:|---:|
| Turn-based: time between steps | 99.9 / 124.4 | 66.4 / 102.4 |
| Turn-based: waiting | 61.1 / 87.0 | 24.8 / 44.0 |
| Turn-based: time between frames | 16.5 / 44.0 | 16.6 / 25.8 |
| Continuous: time between steps | 500.1 / 514.2 | 500.4 / 514.9 |

In continuous time the clock sets the pace of the steps, so they don't get faster.

### Verification

1. 66 recorded states gave the same digests, world JSON, canonical JSON and deltas in both builds: every Demo item, enchantments, float edge cases, piles, a tile change, hostility, turns, a death and travel to every map.
2. 55,102 unusual and random values gave byte-identical canonical JSON in both builds, also under other cultures, and eight threads sharing one serializer got the same text. A declared nullable `Point` is the one shape the serializer writes without the converter, so it keeps going through a JSON tree.
3. The involved tests passed in Debug: serialization, sync, saves and the game server (with resync) in Multiplayer, sessions, travel, continuous time and saves in Application, and the dedicated server. The full suite passed afterwards.

### What was left

Capture became the largest synchronization cost: about 5 ms at p50, 16 ms at p95 and 6.2 MiB on each side. That was step 8, whose candidates are in §7.2.

## 9. Cheaper capture and comparison (step 8)

Each change was measured and checked on its own:

1. **`StateValues`** finds what to read of each type of value object once, instead of searching its constructors and properties in every capture. It captures collections with loops, as the lambda it had allocated a closure in every call, for any value.
2. **`CapturedValues`** compares the two collections captures are made of (`Dictionary<string, object>` and `List<object>`) in place, without copying them. Any other collection is compared as before.
3. **`StateCapture`** keeps each writer's dictionary instead of a copy of it, and dictionary entries aren't boxed.

Two of §7.2's candidates weren't worth changing: copying a map's tiles and fog takes 0.06 ms, and comparing the tiles less than 0.001 ms.

### Headless cost of one step

The probe of step 7, on the same world with crafting's stock, two runs per build, alternating.

| Phase, p50 / p95 in ms | Before | After |
|---|---:|---:|
| Capture | 3.70–3.77 / 10.39–10.59 | 1.42–1.48 / 5.95–6.15 |
| Capture and compare | 5.93–6.05 / 12.51–27.06 | 2.27–2.43 / 6.62–6.65 |
| Server capture, diff and hash | 10.87–11.05 / 15.34–15.84 | 5.37–5.53 / 11.13–11.78 |
| Client apply and verification | 8.11–8.68 / 14.25–14.57 | 4.62–4.77 / 11.04–11.20 |
| Server and client allocations per step | 15.9 MiB | 6.3 MiB |

The machine was less busy than when step 7 was measured, so only compare figures within a table.

### Held movement in the real game

The route of step 7, one hidden-window run per build. The old build's last traversal was cut short by a guard in the way, whose dialog opens when bumped into (108 intervals sampled, against 120).

| Metric, p50 / p95 in ms | Before | After |
|---|---:|---:|
| Turn-based: time between steps | 50.1 / 66.7 | 50.0 / 56.0 |
| Turn-based: waiting | 11.7 / 24.1 | 5.6 / 11.5 |
| Turn-based: time between frames | 16.6 / 26.0 | 16.6 / 28.3 |
| Continuous: time between steps | 500.0 / 518.4 | 499.8 / 516.7 |

The median step was already at 50 ms before this step in these runs, so what improved is the waiting and the slow steps. Frames didn't improve.

### Mutation tracking

It was evaluated and isn't worth switching to now. It could save at most the server's capture and comparison, about 2.4 ms of the 10 ms both sides take, and the client would still capture its whole scope to verify it. In exchange, every place that changes state would have to report it, and a missed one would be a desync.

### Verification

1. The 66 recorded states of step 7 gave the same digests, world JSON (with the order of its keys) and deltas after each change.
2. Both builds gave identical results capturing each of 491 types of GameRules and Demo (errors included), comparing a million random pairs and diffing 200,000. Eight threads capturing every type for the first time at once agreed, and a capture doesn't change when the world does.
3. The involved tests passed in Debug: states, time systems and event records in GameRules, states and content round trips in Demo, serialization, sync, saves and the game server in Multiplayer, sessions, travel, saves and the application's screen in Application, and the dedicated server.

## 10. Left for a later stage

None of this was required to finish the plan.

1. **Step 9:** repeated visibility work, and the engine in crowded and hostile routes, which weren't measured again.
2. **Step 10:** client presentation and transport.
3. **The hash:** the largest part of synchronization after step 8, about 3.3 ms on each side.
4. **The stock of crafting:** it still adds about 1.1 ms per step for both sides together, measured with step 8's probe.
5. **Continuous time with 8 players:** measured before steps 7 and 8, and not again ([ContinuousTime §7.5](ContinuousTime.md#75-performance-now-and-in-the-optimization-session)).
6. **The acceptance checks of §5 that weren't run:** the scripted scenarios of check 3 that the involved tests and recorded states don't cover, and a TCP guest.

## 11. Decisions

1. The 67 ms p95 of held movement is an aim, not a requirement.
2. What the stock still costs is left for a later phase, if it's ever needed.
3. TCP is tested by hand with several computers, outside this plan's checks.
4. Steps 9 and 10 aren't required. Optimization continues at a later stage.
