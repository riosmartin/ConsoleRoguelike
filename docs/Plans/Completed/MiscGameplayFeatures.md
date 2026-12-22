# Plan - Miscellaneous gameplay and interface improvements

**Status:** Implemented. Session-only log history and a read-only keyboard settings screen were confirmed on 2026-12-19. Ranged weapon projectiles were added on 2026-12-20.

Implement nine ability shortcuts, scrollable gameplay logs, removal of Wood as an equipment material, automatic turn-based combat, a keyboard settings screen, and projectile abilities starting with Ice Bolt. The proposals below build on the existing Application, GameRules, Demo and Multiplayer projects.

## 1. Ability hotkeys and main screen layout

### Recommended layout

The game uses a 160 × 45 character-cell screen. The main map and inhabitant panel occupy the upper area, and the log has six interior rows. Divide the bottom area into a wide log on the left and a 3 × 3 ability panel on the right, aligned with the inhabitant panel. Preserve the map dimensions and the six visible log rows.

~~~text
┌──────────────────────────────────────────────┬─────────────────────────────┐
│                                              │ Hero / target information   │
│                     Map                      │                             │
│                                              │                             │
├─ Log ────────────────────────────────────────┼─ Abilities ─────────────────┤
│ - You cast Ice Bolt.                         │ 1 ✦      2 *      3         │
│ - The wolf takes 24 damage.                  │ Spark    Ice Bolt  Empty    │
│                                              │ 4        5        6         │
│                                              │ Empty    Empty    Empty     │
│                                              │ 7        8        9         │
│                            PgUp / PgDn       │ Empty    Empty    Empty     │
└──────────────────────────────────────────────┴─────────────────────────────┘
~~~

This is schematic. Allocate approximately 32–36 cells of outer width for the ability panel, with three equal columns and two interior rows per slot. Each slot shows its number and ability glyph on the first line and a localized, clipped name on the second. Use the existing game font and identity colors. Keep empty slots numbered, dim unavailable abilities, show remaining cooldown in the slot when applicable, and provide the full name and availability reason on hover. Visually distinguish the selected slot while targeting.

The existing margin and border style should carry over to both panels. The grid is suitable for the available bottom area because all nine slots remain visible without reducing map height. A single row would take considerably more log width once names are included.

### Binding and use

1. Recognize the top-row numbers 1–9 in the main gameplay view. Each slot can be assigned any unlocked active skill ability, including self-, tile- and item-target abilities. Passive unlocks and recipes are excluded.
2. In the Skills screen, selecting an ability and pressing a number assigns it to that slot. Display the assigned number in the ability's details, add a localized binding hint, and provide an explicit clear-binding action. Replacing an occupied slot is allowed. Moving an ability to a different slot clears its previous assignment.
3. In the main view, pressing an assigned number uses the same casting flow as F in Skills. Self-target abilities submit immediately, tile-target abilities enter the existing targeting state, and item-target abilities open the item target inventory. Clicking an occupied slot can use the same flow. Empty slots do nothing.
4. Use the existing action validation, skill requirement, resource, cooldown and stealth-toggle behavior. Display localized feedback for an unavailable assigned ability. Use one activation per physical key press and respect input blocking, dead heroes and modal screens.
5. Store nine stable ability identifiers in local settings, associated with the current hero ID. Restore them when the same character is loaded or reconnects. Resolve identifiers through the world's ability catalog. Retain bindings for temporarily unavailable abilities and handle missing content safely. New characters start with empty slots.
6. Refresh the panel when abilities are assigned, skills/resources/cooldowns change, the world updates, or the active targeting state changes.

### Implementation

1. Application: add an ability slot screen to 'Screens/Main/MainScreen.cs' alongside 'LogScreen.cs'. Reuse 'MarginContainer' and the existing map input routing.
2. Application: extend 'Screens/Skills/SkillsScreen.cs', its list/details writers, and 'RootScreen.cs'. Extract the shared ability activation and eligibility handling from the current Skills F shortcut and the three RootScreen casting callbacks.
3. Application: extend 'Localization/GameSettings.cs' and its JSON representation while preserving language settings and accepting existing language-only files. Use stable ability identifiers and hero IDs instead of display names or object references.
4. Presentation: extend ability identities with optional glyph/color data, provide a fallback glyph, and add the English and Spanish binding, status and hover text.

## 2. Scrollable gameplay log

1. Replace the ShiftUp-only rendering in Application 'Screens/Main/LogScreen.cs' with a rolling history of the most recent 100 messages. Store complete formatted messages, preserving their colors and arrival order. A wrapped message counts as a single history entry.
2. Render a six-row window into the history. Wrap long messages to the reduced panel width using the existing colored text utilities. Redraw when the scroll offset or history changes.
3. Mouse wheel over the log scrolls by visible lines. Page Up and Page Down scroll by a page, and End returns to the newest entry. Show a scroll indicator and a count of entries received while browsing older messages. Include these shortcuts in Keyboard settings. Wheel handling over the map keeps its existing behavior.
4. When at the bottom, follow new messages automatically. When reading earlier entries, anchor the viewport to the current content as new events arrive. Clamp the offset if old entries are evicted.
5. Keep history while opening menus, changing maps and receiving multiplayer updates. Each client sees its existing localized gameplay messages and error results. History belongs to the current game session, with a fresh history when starting or loading a session.
6. Keep all current callers of PrintMessage working, including event presenters, connection notices and action errors.

## 3. Remove Wood from the material system

The Demo Material enum currently contains Wood, Bronze, Iron and Steel. Material affects equipment value, damage, resistance and gathering bonuses. Wood is also used in starter equipment, trader/citizen/bandit generation and some tests.

1. Remove Wood from 'Demo/Items/Materials/Material.cs', its multiplier and gathering bonus, Application 'Files/Identities/Materials.json', and the corresponding English/Spanish material templates.
2. Preserve existing numeric values of remaining enum members (Iron = 1, Steel = 2, Bronze = 3), since state values can be represented by names or numbers.
3. Proposed substitution: Bronze for generated Wood equipment, including starter fishing rods and hand axes. Keep pickaxes Iron. Merge previous Wood generation weights into Bronze for citizen, bandit and trader material tables. Update ItemGenerator sword factories to Bronze and review all other material generation paths.
4. Review tools, staves and bows for presentation consistency. Their ordinary handles/shafts can still be wooden as part of the item's construction. The material choice represents the equipment grade.
5. Migrate legacy equipment state containing Wood or its old numeric value to Bronze before enum/object restoration. Inspect 'GameRules/States/StateValues.cs' and Multiplayer save/state serialization for the narrowest material-specific migration point. Keep existing item IDs, condition, quality, enchantments and other state. Account for any stored derived value affected by the previous material multiplier.
6. Update existing tests that construct Wood items, assert generation distributions or test localized material names. Review early-game damage, prices and gathering values because Bronze's 0.75 multiplier and +5 gathering bonus replace Wood's 0.5 multiplier and +0.

## 4. Automatically enter turn-based mode when attacked

Time mode is shared by the entire party and is managed by GameRules 'Engine/GameEngine.cs', 'Engine/Time/ContinuousTime.cs' and 'TurnBasedTime.cs'. The server already synchronizes world time mode and clears queued actions on entry to turn-based time.

1. Proposed trigger: a living player receives an attack from another character in continuous time. Hits, misses, dodges and fully resisted attacks qualify since the player is under attack. Self-inflicted attacks, attacks against already-dead targets, and environmental damage without an attacker do not qualify. Friendly fire between players qualifies.
2. Record the attack interruption in 'Events/EventBag.cs' at the common 'Characters/BaseCharacter.cs' ReceiveAttack path, after confirming that an attack is applicable. This covers melee, ranged, thrown items, magic and future projectile attacks.
3. Have ContinuousTime observe the interruption after the current action has completed and its turn has been finalized. Stop advancing the tick as soon as practical. Transition using the existing engine time-mode lifecycle. Check how MovePlayersFirst and round advancement interact mid-round so actors neither gain duplicate turns nor lose required end-turn processing. Stop before another NPC action and wait for the next living player's turn.
4. Add an automatic-change reason to TimeModeChangedEvent or a dedicated event. The existing event requires a non-null ChangedBy player, so update its serialization and presenter as appropriate. Show a localized message such as "Combat started. Time switched to turn-based." Only one such switch is generated for a multi-hit or area attack.
5. Apply this on the authoritative engine for single player, host and dedicated server. All clients receive the same mode change, including players viewing other screens. Existing queued movement/action cancellation must work as it does for manual switching. A lethal first attack still switches if other players remain alive; handle the all-dead case using the existing game-over flow.
6. Players can return to continuous time manually with Tab or the existing button. The next qualifying attack switches the party back.

## 5. Keyboard settings

### Screen

Add a "Keyboard settings" option to the Esc pause menu, accessible to single players, hosts and guests. Use the existing ListScreen and ListDetailsScreen components from 'Screens/Lists' and the screen lifecycle of Skills and Inventory. Increase the pause menu height and adjust save/leave/confirmation positions to accommodate the new button.

~~~text
┌─ Keyboard settings ────────────┬─ Details ──────────────────────────┐
│ Move north [W]                 │ Crafting                           │
│ Move south [S]                 │                                    │
│ Move west [A]                  │ Key  C                             │
│ Move east [D]                  │ Open the crafting screen.          │
│ Crafting [C]                 ▸ │                                    │
│ Stealing [T]                   │                                    │
│ ...                            │                                    │
└────────────────────────────────┴────────────────────────────────────┘
~~~

1. Organize actions into Movement, Combat and abilities, Interaction, Screens, Time and View/log controls. Each action row shows its localized name and actual key in brackets. The details show name, key(s), explanation and any relevant context.
2. Build a central gameplay keybinding catalog used by both the screen and the actual input handlers in MainScreen and DefaultState. Include W/A/S/D movement, Space pass, I inventory, G pickup, Q skills, C crafting, T stealing, F attack, H gathering, Shift look, +/− zoom, Esc pause, Tab time mode, F1/F2 speed, 1–9 ability slots, and the new log navigation controls. Check for other bindings handled outside DefaultState, including join-request keys where relevant for the host.
3. Use stable action IDs and localized labels/descriptions. Represent left/right Shift as alternatives for one action and show localized human-readable key names.
4. The screen is a reference for existing gameplay keybindings, with ability assignments configurable in Skills.
5. Route the screen in RootScreen, return to the pause menu on Esc, and ensure held-key suppression still prevents accidental actions upon returning to the main map.

## 6. Projectiles and Ice Bolt

### Shared projectile rules

1. Add a projectile-capable variation of TileTargetAbility in GameRules, exposing its projectile rules and impact behavior.
2. Add a reusable integer Bresenham line trace in GameRules or Shared, including the target cell and excluding the caster's origin from collision checks. Handle horizontal, vertical, steep, shallow and reversed lines deterministically. Respect the existing straight-line Distance and range conventions.
3. Use a single projectile trace implementation for targeting preview and authoritative action resolution. Return the traversed cells, first collision (terrain or inhabitant), impact position, and enough information to distinguish a clear, blocked, out-of-range or unknown path.
4. Define projectile blocking separately from vision. Proposed initial blockers are solid terrain (walls and closed doors), solid blocking inhabitants and any intervening living character, including allies. Items on the ground do not block. Review terrain and inhabitant types and corner behavior; recommend preventing diagonal passage through two touching solid blockers.
5. A projectile stops at the first blocker. A character struck receives its attack even if another character was originally targeted; terrain stops the projectile without damaging a target behind it. Empty visible tiles are valid aim points. The range and visibility checks still apply, and costs/cooldowns are spent once on a valid cast, including when a projectile hits an obstacle.
6. Keep the existing intended-target check in CastTileTargetAbilityAction for an explicitly selected occupant. A stale target fails under the current rules. Recompute the path using authoritative world state when executing the action so moving intervening characters and changing doors affect the actual impact.
7. Proposed implementation resolves the complete projectile trajectory in one action, with travel represented by an event animation. No additional world ticks or moving projectile entities are required for Ice Bolt. Future persistent projectiles can extend this if needed. Bows and crossbows use the same shared trajectory, as confirmed on 2026-12-20.

### Targeting and presentation

1. Extend Application 'Screens/Main/States/TileTargetAbilityState.cs' so the path is displayed while aiming a projectile ability. Reuse MapScreen's coordinate conversions, camera, zoom and existing target cursor.
2. Draw subtle cyan path markers on clear cells, a distinct red or orange marker on the first blocker, and a different cursor at the intended destination if the projectile cannot reach it. Use both glyph and color to distinguish the blocker. Stop drawing the travel path at the collision.
3. Use the player's available map/inhabitant knowledge for preview. Hidden or unexplored cells should be shown as uncertain, without exposing hidden enemies or terrain. The actual projectile is resolved from authoritative data.
4. Update the preview on mouse movement, world updates, camera movement and zoom changes. Clear it on cancellation, casting, changing screens, map transitions or leaving projectile targeting. Prevent invalid clicks from submitting out-of-range or otherwise invalid casts.
5. Emit a projectile event with the resolved trajectory, caster, impact location and attack outcome. Add a matching presenter to animate a glyph along the trajectory before showing the impact and damage log. Carry the coordinates in the event, since targets may move or die during the action. Follow the event ordering of SparkAbilityEvent and existing ranged combat presenters.
6. Respect existing continuous-time presentation synchronization and visibility filtering. Clients must animate the same resolved path where visible.

### Ranged weapon projectiles

1. The existing F attack targeting state displays the same trajectory and collision indicators when wielding a bow or crossbow. The displayed attack prediction uses the first reachable attackable inhabitant and the actual distance to the impact.
2. A valid shot costs one compatible arrow or bolt and consumes a turn. Visible empty tiles may be aimed at. Terrain and nonattackable obstacles stop a shot, and an intervening attackable inhabitant receives the normal ranged attack resolution.
3. The server recomputes the path at execution and synchronizes a RangedProjectileEvent before any RangedAttackEvent. NPCs choose ranged attacks when the intended target has a clear trajectory.
4. Arrows and bolts use glyph 249 of the existing game font, a small centered dot colored pale gold. The projectile travels one cell every 65 milliseconds using the shared flight presentation, followed by the existing ranged impact animation.

### Ice Bolt

Introduce 'Demo/Skills/Abilities/RedMagic/IceBoltAbility.cs' as an active projectile ability under Red Magic.

| Property | Proposed initial value |
| --- | --- |
| Minimum Red Magic | 10 |
| Target | Visible tile within range |
| Range | 6 tiles |
| Resource cost | 3 Red Mana |
| Cooldown | 0 rounds |
| Consumes turn | Yes |
| Attack | Magic / Magical damage |
| Damage | 30 base, using Spark's existing Intelligence and Red Magic scaling |
| Impact | First character takes damage through ReceiveAttack |
| Visual | Light blue/white projectile, ice impact glyph |

1. Proposed damage formula follows Spark's scaling, with 30 × (1 + Intelligence / 20 + Red Magic / 50), truncated to integer damage. Initial accuracy follows Spark's magic attack conventions. Tune these values during playtesting. No slowing or freezing effect is assumed for the first implementation.
2. Break stealth and award Red Magic experience using the existing Spark conventions, including failed-hit handling. Use standard resource payment, ability cooldown and turn consumption from the existing action pipeline.
3. Register Ice Bolt in the world's ability creation/catalog and make it appear in Skills at level 10. Add ability identity, cast details/descriptor, icon, localized description and event text. Ensure the ability/event types are available through the existing Multiplayer type registration and serialization.
4. Test in local and network sessions, including casting from a bound hotkey, clear and blocked paths, moving blockers, killing an enemy, hitting an ally, and attacking a player in continuous time.

## 7. Implementation order

1. Central gameplay key catalog and Keyboard settings screen, including pause-menu integration.
2. Shared ability activation, local binding persistence, ability panel and scrollable log layout.
3. Wood removal, generation adjustments and old-save migration.
4. Combat interruption and authoritative time-mode switching.
5. Projectile tracing, collision rules, targeting overlay and event presentation.
6. Ice Bolt content, presentation, and integration across shortcuts, combat switching and multiplayer.
7. Localization and combined verification throughout each phase.

## 8. Verification

1. Application tests: all nine slots bind/use/clear correctly, existing Skills activation works, dead/modal/held-key behavior is preserved, settings round-trip, key catalog matches dispatched actions, and pause menu navigation works for every role.
2. Log tests: exactly 100 recent entries retained, message wrapping and colors preserved, page/wheel scrolling, following the newest entry, and viewport stability during new messages and eviction.
3. Demo and serialization tests: no new Wood equipment is generated, old items restore as Bronze, remaining enum values and item properties are preserved, and localization and content identities are complete.
4. GameRules and multiplayer tests: every attack type interrupts continuous time appropriately, including miss/dodge, multi-target, friendly fire, lethal and already-turn-based cases. Verify queue ordering, no extra NPC progression, and identical host/guest mode and waiting-player state.
5. Projectile tests: Bresenham directions, range boundaries, map boundaries, terrain, corners, intervening characters, hidden blockers, intended-target changes, resource and turn costs, and event serialization. Verify preview and resolved trajectory agree when the world is unchanged and fully known.
6. Ice Bolt tests: skill threshold, standard cast validation, damage/experience, resource payment, collision outcomes, and activation from Skills and each numbered slot.
7. Run the solution's existing automated tests, then visually inspect the main layout, keyboard settings, log scrolling and projectile path/animation in Spanish and English using the project's rendering workflow.

## 9. Decisions for review

| # | Topic | Recommendation |
| --- | --- | --- |
| 1 | Hotbar | Bottom-right 3 × 3 grid with numbers, glyphs and clipped names, bound from Skills. |
| 2 | Binding persistence | Local per-character settings, including reconnects and reloads. |
| 3 | Wood replacement | Bronze as the lowest grade for former Wood items, including existing saves. |
| 4 | Log lifetime | Latest 100 messages throughout the current session. |
| 5 | Automatic combat | Switch on any applicable attack against a player, including misses and friendly fire. Manual switch back is available. |
| 6 | Keyboard settings | Read-only gameplay keyboard reference. |
| 7 | Projectiles | Intercept at first terrain or character blocker, allow empty tile casts and friendly fire. Resolve in one action with animation. |
| 8 | Ice Bolt balance | Red Magic 10, 6 range, 3 Red Mana, 30 base scaling damage, no cooldown or extra status effect initially. |

