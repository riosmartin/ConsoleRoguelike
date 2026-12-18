# Plan - World time, creature respawning, trader restocking and party rest

**Status** - Implemented and verified on 2026-12-18. The streetlamp radius was subsequently reduced to the eight neighboring tiles and verified by a dedicated regression test. All 5,414 tests passed across the solution run and the isolated rerun of a networking timeout. Actual game rendering was checked using the hidden-window workflow for daylight, nighttime, torchlight, the rest selector and wake-up. Multiplayer tests verify rest requested by a guest, food preservation, and daily stock/population changes on inactive maps. Section 8 records the implementation defaults.

## 1. Confirmed behavior

1. Five completed turn rounds advance the shared world clock by one game minute, in turn-based and continuous time. Existing continuous-time speeds stay as they are.
2. Display the current map's localized name and a zero-padded five-character `HH:mm` clock. The clock uses a fixed right-aligned position on the map header and the top border of each other top-level game screen. Nested information panels share the visible screen's clock, keeping the main view free of duplicate values.
3. One common daily update at 06:00 opens businesses, restocks all living traders and replenishes natural creature and bandit populations on every map except the party's current map. Traders restock even on the active map. The innkeeper's wares replenish too.
4. All shops and the bank close at 20:00 and reopen at 06:00. The inn remains open 24/7. Warn shop occupants at 19:00. At closing, teleport visitors outside the entrance and lock the door. The proprietor and assigned residents stay inside. Closed businesses refuse service.
5. Each map defines the eligible natural inhabitant types and population ranges. At initial generation and each eligible respawn, roll a new target within those ranges and add missing inhabitants. Survivors retain their state and position. Summons do not count. Traders, guards, citizens and important NPCs do not respawn.
6. One player selects how long the party rests at the inn in whole hours, with a minimum of four. Every party character must be inside at execution and must be able to pay their own share. Each pays 3 gold per hour and recovers HP and all four mana resources proportionally to duration, reaching full recovery after eight hours. Rest is allowed while healthy.
7. Rest advances the shared clock, processes scheduled events and elapsed-round effects, skips ordinary actions and hunger, and wakes the whole party in turn-based mode.
8. Show opening hours on the city map board and when inspecting a closed entrance, including the next opening time. Old saves from before this feature do not need migration.
9. Outdoor environments have day and night lighting, shorter effective vision in unlit nighttime areas, and illumination from lamps, hearths, campfires and equipped torches. Use the same visibility rules for players and NPCs. The detailed design is in section 9.

| # | Time | Event |
|---|---|---|
| 1 | 00:00 | Calendar day rolls over |
| 2 | 06:00 | Daily restock, creature respawn on inactive maps, opening businesses and daylight |
| 3 | 19:00 | Warn occupants of closing businesses |
| 4 | 20:00 | Eject visitors, close businesses and nighttime |

## 2. Existing foundations

1. `GameRules/Worlds/World.cs` maintains `CurrentRound`. `TurnProcessor` advances it when the turn queue wraps. `ContinuousTime.Next` also starts a round when a tick interrupted by map travel finishes. Both paths currently expire inhabitants such as campfires.
2. `TurnBasedTime` waits for player actions. `ContinuousTime` plays a round per server tick even without an action. `GameServer` manages pauses, connections and speed (100, 250 or 500 ms per tick). Single player also uses the server.
3. The entire living party travels together between maps but has individual positions within a map. All maps are generated initially. Off-map characters ordinarily stay frozen until the party arrives, and `World.ChangeMap` already handles deferred expiration.
4. `Demo/Worlds/MapPopulator.cs` sets the initial populations through `CreatureBlueprint`, `HumanoidBlueprint` and valid reachable spawn positions. Named NPCs and traders come from `MapLoader` and the Lindernix level.
5. Lindernix's shops and inn are rooms on the city map. `Lindernix.cs` already defines named places, house interiors and patrol areas. Shop boundaries, doors, exterior landing areas and schedules need explicit definitions. Existing `Tile.Door` and `Tile.WoodenDoor` are walkable.
6. `HumanoidBlueprint` separates starting equipment and stock executors. `BaseTrader.GetItemsForSale` offers all unequipped inventory, including goods bought from players.
7. `Demo/Characters/Actions/RestAction.cs` currently charges one guest 50 gold and fully restores their HP and mana, leaves food unchanged, consumes no turn and rejects a guest with full resources. `DialogState` submits it for the innkeeper's rest choice.
8. The current shared bordered-screen class is `MarginContainer`. `MapScreen` uses the generic localized `ui-map-title` and `TileMap` has no name field.
9. Multiplayer captures the active map, previous map after travel, players and event-referenced entities. `StateChangeTracker`, `SyncScope`, `WorldReplica` and `StateHash` must account for scheduled changes on inactive maps.

## 3. World clock and common scheduler

1. Reuse the monotonic `CurrentRound` count and retain its units for existing round-based effects. Define five rounds per minute and 7,200 rounds per day. Derive the clock from a starting offset of 08:00 on day 1 plus the integer division of `CurrentRound` by five. Preserve the remainder representing progress through the current minute, and derive the day number from the full elapsed count. Use common clock helpers for display, sleep previews and scheduling to avoid mismatched calculations.
2. Centralize round completion and scheduled elapsed-time processing in GameRules. Both ordinary `TurnProcessor` completion and interrupted continuous tick completion invoke it. Existing free/invalid actions, time-mode switching, pauses and idle ticks retain their semantics. Five rounds advance a minute regardless of the number of players or NPCs.
3. A shared advancement operation processes scheduled boundaries in chronological order between the old time (exclusive) and new time (inclusive). Ordinary rounds take a cheap path when no work is due. Rest uses the same operation in larger increments. For example, sleeping from 18:30 for 12 hours crosses the 19:00 warning, 20:00 closure, midnight and 06:00 daily update once and ends at 06:30.
4. Use one daily update at 06:00. Enumerate all maps connected by transitions and borders once, without capturing their entire state just to enumerate them. Process creature rules on every map except `World.CurrentMap`, trader inventories on every map, and open businesses after the stock is ready. Use separate scheduled boundaries for the 19:00 warning and 20:00 closure. Allow general schedule definitions and map/business-specific configuration so future intervals can vary.
5. An active map skips that day's creature respawn entirely. Leaving the map later does not trigger catch-up. The next opportunity is 06:00 on a day when the party is elsewhere. Rest uses the actual party map at every crossed daily boundary.
6. Execute all mutations on the authoritative server at the actual scheduled time, including off-map placements, stock and doors. Persist the clock and any necessary schedule progress, initialize a newly generated world's stock/population/door state appropriately, and restore new-format saves without repeating a daily update at a boundary.
7. A full uninterrupted game day now takes 12, 30 or 60 real minutes at the existing tick speeds. Ordinary round-based effects retain their current counts. The present 50-round food consumption interval represents 10 game minutes and a 300-round campfire lasts one hour.
8. Use `WorldProperties` and the existing content registries to resolve generation and restock behavior in GameRules. Register content in Demo's world properties creation so initial games, restored games, local sessions and dedicated servers have the same rules. Worlds built by existing tests can use empty schedule content. `WorldProperties.ScheduleMinutes` and the scheduled-update callback allow future event times and content-specific rules. The generic clock and schedule operate on data and registry entries instead of depending on specific Demo classes.
9. Advance the round count to each crossed event time, process its effects, then continue to the destination round. Expire due active-map inhabitants before computing the resulting placements and lighting. Remove already expired off-map inhabitants when a scheduled mutation needs their positions, using the same expiration logic as arrival. Inactive maps otherwise retain their existing deferred expiry behavior. Apply daily inventory and placement changes, doors and the lighting phase before refreshing active-map visibility. During sleep, refresh player discoveries only on wake-up, so the party does not discover surroundings at intermediate sleeping times.
10. The server serializes actions and ticks on its existing loop. Prepare replacements and valid placements before mutating a business or population. Keep schedule bookkeeping consistent with completed work if a recoverable failure occurs, so a later action cannot repeat already completed stock changes or charges. The normal successful path publishes the whole scheduled result before another action executes. Record useful diagnostics for impossible landings or unavailable spawn positions without stopping the world for an ordinary population deficit.

## 4. Shops and trader restocking

### 4.1. Premises and opening hours

1. Add a reusable premises definition to GameRules for a map, interior tiles/region, entrances, exterior landing areas, residents and schedule. Use it for shops, bank and inn. Define actual Lindernix geometry alongside the existing places or in authored Ogmo metadata loaded by `MapLoader`. Verify all doors, counter areas, walkable interior tiles and multi-tile entrances.
2. All businesses including the bank use 06:00-20:00 except the always-open inn. Ordinary houses retain their current behavior. Business doors follow their schedule even if a proprietor dies. Service still requires the relevant trader or vault.
3. Introduce non-walkable, vision-blocking closed variants of shop doors with appropriate tile identities. Preserve each original door type and use `TileMap.SetTile` to update terrain versions, pathfinding and rendering. Only registered business entrances are affected.
4. Warn players inside a closing business at 19:00 via localized events. Deliver relevant warnings to occupants (the inn has no closing warning). If the clock is advanced during sleep, the party is in the inn and needs no irrelevant closing messages.
5. At 20:00 collect visitors, including NPCs and characters on doorway tiles. Reserve distinct, walkable, unoccupied exterior landing tiles nearest the designated outdoor entrance tile. Exclude interiors, other closed premises, doors and exits. Search nearby exterior tiles when the preferred spot is occupied. Preflight the placements to avoid trapping anyone or overlapping characters. Keep the proprietor and assigned residents inside.
6. Move visitors through ordinary placement methods and reuse `CharacterTeleportedEvent` or a suitable closure event. Keep their existing turn queue entries, update active-map visibility/discoveries, close the entrance and restore original door tiles at 06:00. Apply these changes to inactive maps too.
7. Share the opening state between entrance rules and business services. Use existing `TraderExtensions.Serves`, `BaseTrader.RefusesService` and buy/sell action validation. Distinguish closed-shop refusals from hostility refusals. Integrate `BankVaultExtensions.Serves` with stash actions. Existing hostility rules remain applicable. Actions selected before closing still need to respect the current shop state.
8. Update `RootScreen.OnWorldUpdated`, buy/sell/stash screens and `DialogState` to close invalid conversations and selections on closing/ejection. Cancel stale movement targets and queued steps, and use the existing held-key handling. Avoid leaving customers interacting with a closed shop.
9. Display opening hours and next opening time in closed-door hover details. Add opening hours to the city's existing map board entries in each language.
10. Verify both standard door types and every operating business entrance in Lindernix during content configuration. Use the existing door visuals as the basis of the closed glyph/color so players can readily distinguish a closed entrance. Reserve the proprietor's position as interior and keep every door/landing position distinct from map transitions. A trader remains stationary inside their shop at night, and ordinary PC/NPC ejection uses the same site geometry on active and inactive maps. Use distinct localized warning and shop-hours error results alongside existing hostility messages.

### 4.2. Daily restock

1. Extract reusable stock generation from `HumanoidBlueprint.Create` so new traders and daily restock use the same stock executors, item pools, quantities, quality, materials and enchantments. Preserve generation of initial personal equipment and gold.
2. At the 06:00 update, refresh every living merchant on every map, including the active map and innkeeper. Opt merchants into restocking through their trader blueprints or a registered restock definition, since other humanoids, including players, can implement `Trader` for ordinary transactions. Replace the complete unequipped sale inventory, including unsold items and items sold by players, with a new assortment generated using the merchant's blueprint. New items receive new IDs. Keep equipment, identity, stats and other NPC state.
3. Top up the merchant's gold to its starting blueprint reserve when the balance is lower, and keep earnings above that reserve. Expose the reserve through trader blueprint data. The bank's party stash is independent of trader stock and remains intact. The banker has no goods to generate; dead traders are not refreshed or recreated.
4. Generate the replacement stock before removing the old items. Use normal inventory/gold APIs and event/capture conventions. Process each daily boundary once, even during a multi-day rest. Persist schedule progress as needed.
5. Refresh active trade screens after a restock, including the inn's trading interface which can remain open at 06:00. Stale selections referring to replaced items should fail cleanly without taking the customer's gold.

## 5. Creature and bandit population rules

1. Give each `TileMap` a serializable rule list containing the character type or registered spawn definition and minimum/maximum population. Maps without respawning inhabitants have empty lists. Use stable type/state names and save the ranges separately from the observed population.
2. Use the existing ranges in `MapPopulator` for creation and daily replenishment. Roll an inclusive random target for each rule on every eligible respawn.

| # | Map type | Natural respawn rules |
|---|---|---|
| 1 | Forest | 4-6 wolves, 4-6 bunnies, 1-2 bandits |
| 2 | Cavern | 7-12 giant rats, 2-3 wolves |
| 3 | Lindernix | Empty (named NPCs, traders, guards, citizens remain persistent) |
| 4 | Castle dungeon | Empty (guards remain persistent) |

3. Register natural population membership explicitly during generation and scheduled spawning, recording the home map/rule on the character's captured state and restoring it in saves and replicas. Count only living inhabitants currently on the map who belong to its natural rule. A summoned wolf, for example, does not meet a natural wolf target. Use `CreatureBlueprint` for creatures and the registered `HumanoidBlueprint` and existing name generation for bandits. Membership stays with the character even if it moves within the map, and no separate growing list of dead resident IDs is required.
4. At 06:00 spawn `max(0, target - livingNaturalResidents)`. Survivors keep their positions and state and any excess remains present. A map with a newly rolled target of five wolves, two natural survivors and a summoned wolf receives three natural wolves. If a later target rolls four with five natural survivors, nothing is added.
5. Reuse the existing valid placement logic in `MapPopulator`. Choose reachable, walkable, unoccupied positions away from exits, arrivals and doors. Preserve prey distance from both surviving and newly placed predators. Extract recurrent population placement from one-time generation of loot, mineral veins and authored NPCs. If valid tiles are limited, spawn the feasible quantity and leave the deficit until another scheduled event.
6. Skip the party's map before rolling targets or spawning. On arrival no extra respawn occurs. New inhabitants on inactive maps are immediately placed and synchronized with fresh IDs. They join the normal turn queue through `World.ChangeMap` when the party eventually arrives. Persist rules even after every natural creature of a species has died.

## 6. Party rest

### 6.1. Interaction and payment

1. Replace the innkeeper conversation's immediate rest action with a whole-hour selector. Minimum four hours, default eight and maximum 24 (section 8). Follow existing modal/numeric input patterns such as `GoldAmountScreen`. Show duration, wake-up time, price per character, total party cost and expected recovery. Update `RestChoiceDescriptor`, the localized price argument and existing conversation choice text to display the hourly price. Preview the consequence of waking on the next day and recompute preview time if continuous turns pass while the selector is open.
2. Extend `RestAction` with duration and the existing innkeeper target. Validate actual world state on execution, since another player may have moved or spent gold while the selector was open. The innkeeper must exist and serve the requester, and every character in `World.Players` must be alive and placed inside the defined inn interior. Exclude the doorway. Disconnected characters still need to be inside, and dead characters require resurrection before resting.
3. Each character pays `3 * durationHours` gold from their own purse. First check duration, every party position and every character's funds. If a character is outside or lacks gold, reject the entire rest with a localized result identifying the reason and affected member. Rejection leaves time, gold and recovered resources unchanged.
4. Allow full-resource characters to rest and remove the old `RestNotNeededResult` restriction. The requester chooses the duration for the whole party without further confirmations. On acceptance, debit all character purses once and transfer the combined fee to the innkeeper before advancing time.

### 6.2. Time advancement and wake-up

1. Handle accepted rest as a special round interruption in both time systems. `TimeAdvancingAction` allows a continuous-time party rest to execute before an ordinary tick regardless of which player requested it. This prevents earlier party members from taking ordinary hunger damage in the tick that starts sleep. Suspend normal action processing and clear queued party actions, including other pending rest requests. Reuse server version boundaries and request resolution to discard requests selected before sleep, and cancel movement paths through the client session.
2. Advance `CurrentRound` by `hours * 60 * 5`, or 300 rounds per hour. Preserve the sub-minute remainder and count the rest as the elapsed time of the interrupted round. Give the turn processor/time systems an explicit accepted-rest interruption signal so both loops stop immediately without calling their usual `Pass`/`EndTurn`/round-completion path afterward. Reset unfinished turn states directly through the game's turn APIs. This avoids extra elapsed rounds and hunger charges, especially when the requester is mid-round during turn-based play.
3. Execute every crossed schedule boundary, including inactive-map restocking and population replenishment with the active-map exception. Skip ordinary NPC movement/combat and player actions. Existing round-based effects such as campfire expiration and town crier waits advance. Expire active-map inhabitants through the usual hooks. Inactive-map timed objects retain the existing expiration-on-arrival behavior.
4. Rest consumes no food and causes no starvation damage, even if a party member is hungry. Skip ordinary `PlayerCharacter.EndTurn` hunger effects during the elapsed sleeping rounds. Resume existing hunger handling with normal turns after waking.
5. Restore each party character's HP and four mana resources using existing resource APIs. Recovery per resource is `min(missing, ceil(maximum * min(hours, 8) / 8))`, rounding upward to a whole point. Cap every resource at its maximum.

| # | Hours | Price per character | Maximum recovery of each resource |
|---|---:|---:|---:|
| 1 | 4 | 12 gold | 50% |
| 2 | 6 | 18 gold | 75% |
| 3 | 8 | 24 gold | 100% |
| 4 | 12 | 36 gold | 100% |

6. Wake up in turn-based mode, even if the request began in continuous time. Reset the turn queue with the requester first, followed by other party members and the NPCs in their existing respective orders. Start the requester's turn without playing an action. This also prevents an away character's automatically passed turn from consuming food before the wake-up result is sent. Use time-mode transition conventions without invoking the old time system's ordinary `Next` processing. Stop the server tick clock and retain the configured continuous speed for later resumption.
7. Emit a concise party rest event with duration, individual fees and wake-up time, plus the ordinary resource and gold events. Apply the complete result to all clients in the normal state update. Extend `GameServer.Advance`'s valid-action version boundary on every successful rest, including when the world was already turn-based. Clear old queued request IDs through the ordinary resolution mechanism and publish the wake state before handling subsequent action requests. Local sessions receive the same engine interruption semantics. Close the selector on success or report rejection to the requesting player through the existing result presentation. Refresh the rest event presenter, conversation descriptor and `ErrorTexts` mappings. Present aggregate sleep results without flooding the log with world-wide stock and spawn messages.


## 7. Implementation order and verification

### 7.1. Implementation phases

1. **Clock and scheduling.** Integrate shared elapsed-round advancement into `World`, `TurnProcessor` and `ContinuousTime`, with tests for boundary and interruption behavior. Reuse `CurrentRound` in progress snapshots/messages and hashes. Keep GameRules independent of Demo's specific inhabitants and premises.
2. **Map names and clock.** Give each generated map a stable naming identity, such as Lindernix, Castle Dungeon, Northern Forest and Northern Cavern, derived from map kind and overworld direction. Resolve localized names in Application. Replace the generic MAP title. Implement a common clock slot in `MarginContainer` (the existing bordered-screen implementation), anchored a constant distance from the top-right corner. Reserve title space for the five clock characters so localization and title length do not move the clock or cause overlap. Use the same placement across in-game bordered screens. Refresh from the current session's world on initial draw, minute change, map change and resync. Redraw header clock cells without rebuilding the entire border or terrain every tick.
3. **Map state and off-map synchronization.** Extend `MapState`, `StateCapture`, `StateRestore` and entity state with map identity, premises and population rules/membership. At a world-wide schedule boundary, track which inactive maps were affected. Carry their IDs through the engine update (using the existing event/update context or an equivalent affected-map collection). Extend `SyncScope` and `StateChangeTracker` so the server captures them along with the normal active/previous-map scope. Include the affected map IDs explicitly in `StateUpdate`'s verification scope even if only trader inventory or gold changed and there is no positional map delta. `WorldReplica` must use the same set when applying and hashing the update. Update `MapChange`, tracked changes, network ID registration and `StateHash` as needed, including newly captured persistent map definitions. Send new entity definitions ahead of inventory/placement references. Force hash verification on server and client for updates that cover inactive-map changes, even in continuous time while the client is catching up, since those maps may be absent from the next update's scope. Ordinary ticks keep their current map scope and verification frequency.
4. **Business hours and stock.** Implement definitions, door variants, warning, visitor ejection, service refusal, stale screen closure and opening hours display. Extract trader stock generation and gold reserve, and add the common daily restock.
5. **Natural populations.** Extract shared spawn logic from `MapPopulator`, define rules, persist membership and implement daily inactive-map replenishment. Ensure map generation's one-time loot, resource nodes and authored NPC placement keep their existing behavior.
6. **Party rest.** Implement selector, server-side action validation, per-character payment and restoration, engine interruption, shared scheduler advancement, hunger exemption and wake-up in turn-based mode. Exercise the actual inn conversation and multiplayer entry points.
7. **Day/night visibility.** Implement the accepted design in section 9, including lighting data, geometric FOV filtering, shared party and NPC vision, source and phase cache invalidation, and the derived glyph palette. Tune the visual constants through actual in-game screenshots at day and night. Verify game logic and multiplayer before final visual adjustments.
8. **Save format and documentation.** Persist the necessary state in new saves. Support of pre-feature saves is outside scope. Update `docs/Architecture.md` when implemented and follow `docs/Localization/Guide.md` and the Spanish glossary. New player-facing text goes in both en and es Fluent resources. Add tile/map identities, event presenters, action-result mappings and text-limit tests where applicable.

### 7.2. Verification

1. Time tests cover zero to four rounds with no minute change, the fifth round advancing one minute, party/NPC count independence, both modes, travel interruption, free/invalid actions, pauses, speed changes, midnight and exact 06:00/19:00/20:00 boundaries. Multi-boundary and multi-day advancement must work. Saving/loading exactly on a boundary must not replay the event.
2. Business tests cover Lindernix room/entrance geometry, closing hours including the bank, 19:00 warning, ejection of several players/NPCs including doorway occupants, occupied exterior landing tile, residents staying, pathfinding and service refusal, reopening, all-day inn, dead/missing traders, stale actions and service screens, hover and map-board opening hours.
3. Stock tests cover daily blueprint generation, removal of unsold/player-sold goods, retention of equipped gear and merchant identity, minimum cash top-up and higher balance preservation, innkeeper restock, dead merchants, party stash preservation, active/inactive maps, multiple daily boundaries and stale selections.
4. Population tests cover random targets, partial/full depletion, natural versus summoned membership, survivors and excess population, bandits, excluded NPCs, blocked placement, active-map skip and no catch-up on arrival. Test the next eligible 06:00 and later turn queue construction. Verify one-time initial loot/resource generation.
5. Rest tests cover four-hour minimum, exact elapsed rounds, per-character payment, insufficient funds on a non-requester, proportional/full recovery, healthy members, one member outside/on the doorway, dead/disconnected members, no food consumption, skipped NPC turns, all crossed schedule boundaries, stale/duplicate requests and wake-up in turn-based mode. Rejected actions leave the entire party and clock unchanged.
6. Multiplayer tests cover host, guest and dedicated server state updates, inactive map stock and spawn applied at 06:00 without visiting, mandatory hash verification even when only an inactive trader's inventory changes or later updates are queued, later arrival, active-map respawn exclusion, guest rest in both time modes, saving and reconnecting after time advancement. Verify older action requests are discarded after every successful rest, and new requests execute normally. Check that a full-world daily update fits the existing framing and outgoing-queue limits using actual generated content, that repeated stock turnover does not produce unbounded per-update payloads, and that ordinary ticks retain their cheap synchronization path. Use compact deltas and the existing snapshot/ID mechanisms as appropriate.
7. Application headless tests cover localized map names, fixed clock placement, title fits across languages/screen sizes, minute/map/resync refreshes, rest selector, hourly conversation fee, warning and closure messages, trade refresh and nighttime presentation. During implementation, run `dotnet test src/ConsoleRoguelike.sln` per CLAUDE.md and validate the header, doors and lighting visuals using the prescribed runtime testing modes.
8. Complete an end-to-end gameplay check in a new world. Visit a daytime business, wait for its warning and closure, confirm ejection, verify the inn stays open, rest overnight with the whole party, and observe the next day's new stock and inactive-map creatures after travelling. Repeat across midnight and confirm saved progress and reconnecting clients agree. Review daylight, nighttime, torchlight, city lamps and the inn visually, including animated tiles and visible versus explored terrain. Update `docs/Architecture.md` and record any remaining visual-balance tuning after the implementation is verified.

## 8. Decision record and implementation defaults

| # | Decision | Resolution |
|---|---|---|
| 1 | Q1 - Clock rate | 1 minute per 5 rounds, existing speeds |
| 2 | Q2 - Header | Actual map name and consistently positioned HH:mm |
| 3 | Q3 - Daily event | Restock and respawn at 06:00 each day |
| 4 | Q4 - Inactive maps | Update immediately on the actual boundary |
| 5 | Q5 - Businesses | All except inn close, including bank; traders refuse trade |
| 6 | Q6 - Stock | Reroll unequipped goods, player-sold goods disappear |
| 7 | Q7 - Trader cash | Top up to starting reserve |
| 8 | Q8 - Target | Roll a new target within the range each eligible respawn |
| 9 | Q9 - Eligibility | Natural creatures and bandits; other NPCs persistent |
| 10 | Q10 - Safety | Skip active map, count natural residents only |
| 11 | Q11 - Duration | Whole hours, at least 4 |
| 12 | Q12 - Membership | Every party character must be inside |
| 13 | Q13 - Fee | 3 gold per hour from each character, all must afford it |
| 14 | Q14 - Wake-up | Turn-based mode |
| 15 | Q15 - Recovery | Proportional, full at 8 hours, healthy party may rest |
| 16 | Q16 - Sleep effects | Clock and timed effects advance, AI and hunger skipped |
| 17 | Q17 - Old saves | No migration |
| 18 | Day/night lighting | Accepted, including outdoor vision effects and tile-based visual lighting |

Use the following implementation defaults for details the user left open. They are intended to be straightforward to adjust without changing the feature design.

1. Start day 1 at 08:00. The header displays HH:mm.
2. Rest selector defaults to eight hours and allows 4-24 hours inclusive. Four hours is the confirmed minimum and 24 hours is the retained implementation upper limit.
3. Every party character is required literally. A dead character must first be resurrected, and disconnected characters must physically be inside.
4. An active-map skipped respawn stays skipped for that day, with the next opportunity the following 06:00.
5. Keep assigned shop residents/proprietors inside and evict visitors. Existing daytime trading distance rules continue to apply.
6. Interpret the common clock position as a fixed offset from the top-right corner of the visible game screen's border (the map border on the main screen), independent of title length. The renderer check confirmed a single clock keeps nested panel headers clear. Procedural map names use their direction relative to Lindernix.
7. Round partial recovery up to whole resource points. Eight hours or more fully restores each affected resource.
8. Make the rest requester the first character to act at wake-up. Other players and NPCs retain their relative ordering during the new round.
9. Use the lighting rules, initial radii and palette in section 9 as the starting implementation values. Tune visibility and readability after running the game. No additional design approval is required to begin.

## 9. Day/night lighting and visibility

Implement the approved deterministic, tile-based lighting design. Quantitative values are initial tuning defaults for the first implementation.

### 9.1. Rules and visual effects

1. Use the world clock for environmental lighting. Daylight is 06:00-20:00 and night is 20:00-06:00, aligned with business hours. Outside tiles in Lindernix and forests use full daylight during the day and a darker, slightly cooler palette at night. Authored indoor regions such as houses, shops and the inn keep their indoor lighting. Caverns and the castle dungeon retain their existing lighting throughout the day.
2. During nighttime, apply a two-tile range penalty for unlit outdoor tiles, with a minimum resulting range of one. A character with the present base vision range of six sees unlit tiles up to four tiles away, while illuminated tiles remain visible up to the normal range if line of sight exists. Preserve VisionRange bonuses from Perception, equipment and enchantments.
3. Lamps, hearths and campfires illuminate local areas at night. Streetlamps illuminate their own tile and the eight adjacent tiles. Hearths have a radius of three tiles and campfires five. Equipped torches with positive condition (which already provide +1 vision range) become mobile light sources with a six-tile radius. A character with base vision six and an equipped torch has a five-tile dark vision range and six tiles of illuminated vision. Nearby party members benefit from the same lit tiles. Walls and closed doors obstruct emitted light as well as sight. Torch condition continues to follow its existing equipment/crafting rules.
4. Use the same actual visibility for players and NPCs, so nighttime also reduces enemy detection in dark areas. Species-specific night vision can be added through configurable traits later. Existing AI and targeting checks use the resulting visibility.
5. Preserve Hidden/Explored/Visible semantics. Currently visible unlit terrain and inhabitants receive a dimmer palette, illuminated areas use normal or warmer colors, explored tiles remain visually distinct as memory and hidden tiles stay concealed. The clock and other UI retain their usual colors. Use the current glyphs and base palette, with an initial unlit nighttime RGB multiplier of (0.55, 0.65, 0.85) and a subtle warm multiplier of (1.0, 0.95, 0.85) for artificial lighting. Use the brightest applicable illumination if sources overlap, preserving readable character slot colors, shop doors, loot and exit glyphs. Existing explored tile rendering uses a black background and reduced alpha, so keep that distinction and avoid double-dimming the explored glyphs. Refine the numerical palette after inspecting the game.

### 9.2. Integration with existing architecture

1. Add ambient-light regime and authored lit indoor regions to map data. Reuse generic light-source definitions for static tiles, `Campfire` and equipped `Torch`, with Demo supplying their radii. Derive illumination from map state, equipment, positions, time and terrain on the server and replicas. Build authored indoor regions using the premises geometry and existing house/keep definitions. For rooms with a door, treat the room's interior as lit and allow light from actual lamps/hearths to spread through unblocked terrain. A lit room is not a light source that can illuminate remote outdoor tiles. Light only affects its own map.
2. Reuse `TileMapFieldOfView` symmetric shadowcasting to compute geometric visibility within the character's normal vision range. On nighttime outdoor maps, retain geometric-visible tiles that are within the reduced dark range or illuminated by a light source/indoor region. Use the same rounded range convention as existing FOV. Compute light-source areas with wall-obstructed FOV as well. Final visible tiles always require geometric line of sight from the observer. This handles looking outside from within a lit inn and seeing a distant lit area through darkness. Use the base geometric calculation for emission, avoiding dependence of source illumination on observer-specific effective vision.
3. Centralize the filtered result in `World.UpdateVisibility` and `World.GetFieldOfView`. Extend `VisibilityInputs` and FOV cache keys with lighting phase and changes caused by relevant moving sources, equipment changes, expired light sources and terrain updates. Player discoveries, shared party vision, per-character `World.CanSee` targeting and NPC detection all use the same rules. Dawn/dusk must refresh visibility even for stationary characters.
4. Cache the current map's light sources and covered tiles by positions, terrain/vision blockers, active light equipment and phase. Reuse the map-wide result for all observers and the map renderer. In Application's `MapScreen`, apply lighting as a derived glyph tint using existing identities as base colors. Include illumination in the terrain redraw cache and use it consistently for terrain, animated tiles, inhabitants, visible item piles and exit markers. Animated cells currently redraw independently of the terrain, so keep the presentation-time tint with the animated cell and reapply it on each frame. Preserve shared identity colors and alpha (tint a rendered glyph copy). Update palette and visibility at phase/source changes while keeping routine clock-only and unchanged-light updates cheap.
5. On load and synchronized updates, replicas recompute the same illumination from authoritative time, terrain, map definitions and light-source state. Include persistent light definitions in map/entity capture, restoration and verification as appropriate. The common scheduler handles phase changes.
6. Tests cover stationary dawn/dusk transitions, lit indoor rooms, unchanged underground lighting, torch/lamp/campfire reach, obstruction by walls and closing doors, shared vision, NPC detection, ranged targeting and cache invalidation when a light moves or expires. Verify the palette in daylight, darkness, lit areas and remembered terrain, with matching results across clients.

### 9.3. Initial lighting configuration

1. Day/night changes at 06:00 and 20:00 initially. Gradual dawn/dusk can follow later.
2. Two-tile unlit outdoor vision penalty, normal range for illuminated targets.
3. Streetlamp radius 1 (including diagonals), hearth radius 3, campfire radius 5, torch radius 6. Retain the torch's existing +1 vision bonus.
4. Cavern and dungeon lighting stays constant. A future underground lighting pass could make torches and other light sources important there too.

## 10. Additional features and extensibility

1. Opening hours on door hover and the city map board are included.
2. The rest-until-morning shortcut is deferred.
3. The one-hour advance closing warning is included.
4. Day/night lighting is included in section 9.
5. Map-specific spawn schedules, rare roaming encounters and trader-specific restock frequencies are future possibilities. Keep the rules and common scheduler extensible. All current daily respawn/restock rules use the same 06:00 process.

## 11. Three-player network verification

`ThreePlayerWorldTimeTests` uses the production host's combined transport arrangement with one in-memory host client and two TCP guests connected over loopback. The manual server tick clock makes time boundaries repeatable while actions, snapshots and state updates travel through the ordinary network protocol.

1. All three players progress together from 19:59 to 20:00 and agree on the open inn, locked shops, ejected visitor and nighttime lighting. A guest's purchase at a closed shop and a rest request while another party member is outside are rejected. The outside guest walks to the inn through network actions, the party rests ten hours through dawn, and each player pays, heals and preserves food. Stock replacement and natural wolf and bandit replenishment reach all clients. The group resumes turn-based and continuous play without resynchronization.
2. The 19:00 warning identifies only players occupying a closing business.
3. A rest request is rejected when a guest lacks the necessary gold. A shorter affordable rest crosses midnight and applies proportional recovery and individual fees.
4. At 06:00, when the party occupies the northern forest, wolves remain depleted there. The southern forest replenishes and the inactive city's stock is replaced. All three replicas agree with the server, including map metadata, placements, inventories, visibility and progress.
