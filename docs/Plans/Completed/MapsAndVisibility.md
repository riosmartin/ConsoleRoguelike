# Plan – Map generators, transitions, fog of war and game over

**Status: finished.** All the phases in [§7](#7-implementation-phases) are done. The enemy AI left for later ([§8](#8-decisions)) was done in [CreaturesAndAI.md](CreaturesAndAI.md).

Paths are relative to `src/`. See [Architecture.md](../../Architecture.md) for the existing systems.

## 1. Summary

| Feature | Technique | Lives in |
|---|---|---|
| Cavern | Minimum spanning tree over scattered nodes, carved by wandering tunnels, then a narrowing pass | Demo `Worlds/MapGenerators/` |
| Castle | Binary space partition where every split line becomes a hallway | Demo `Worlds/MapGenerators/` |
| Forest | Value noise as tree density, boulder clusters, flood fill to close unreachable pockets | Demo `Worlds/MapGenerators/` |
| Transitions | `TileMap` holds a dictionary of position → (destination map, destination tile) | GameRules `Maps/`, `Worlds/` |
| Field of view | Symmetric shadowcasting; the radius is the character's `VisionRange` stat, 6 by default | GameRules `Maps/` |
| Fog of war | Per-map visibility grid; explored tiles drawn at 50% alpha | GameRules (state), Application (drawing) |
| Game over | `PlayerCharacterDiedEvent` opens a death screen with a restart button | GameRules (event), Application (screen) |

No new packages are needed.

I prototyped the three generators outside the project and ran each on 300 seeds. The figures in §4 come from those runs, and the samples show the top-left part of a generated map.

## 2. New tiles

`Tile` values double as cell indices in the Ogmo tileset (`MapTiles.png`, 16 per row), so new tiles get explicit values that follow the existing rows.

| Tile | Value | Walkable | Blocks vision | Glyph | Colour |
|---|---|---|---|---|---|
| `CavernFloor` | 14 | yes | no | 249 `∙` | 110, 85, 60 |
| `ForestFloor` | 15 | yes | no | 249 `∙` | 45, 110, 35 |
| `CavernWall` | 18 | no | yes | 219 `█` | 92, 72, 56 |
| `Boulder` | 49 | no | yes | 30 `▲` | 140, 140, 140 |
| `Passage` | 64 | yes | no | 240 `≡` | 120, 220, 255 |
| `CavernEntrance` | 65 | yes | no | 239 `∩` | 120, 220, 255 |
| `ForestEntrance` | 66 | yes | no | 6 `♠` | 120, 220, 255 |
| `CastleEntrance` | 67 | yes | no | 227 `π` | 120, 220, 255 |

- `ForestFloor` is needed because **`GrassFloor` is not walkable** today. Lindernix uses it as a border, and tests pin that rule.
- The castle reuses `StoneWall`, `Door`, `TiledFloor` (rooms) and `StonePath` (hallways).
- The entrance tiles show where a transition leads. `Passage` is used for the way back to Lindernix from the castle. The tile is only the look: the destination is stored separately (§3).
- All glyphs already exist in `DefaultFont.png`. Slots 297–303 are empty if you want to draw custom ones.
- A new `TileExtensions.BlocksVision()` returns true for `StoneWall`, `WoodenWall`, `CavernWall`, `Tree`, `Boulder`, `Door` and `WoodenDoor`. Doors are walkable but opaque, so a room is revealed when the hero steps into its doorway. This also applies to Lindernix.
- Each tile gets an entry in `Tiles.json`, and a cell in `MapTiles.png` so it can be painted in Ogmo.

## 3. Transitions

### Model

```csharp
public class MapTransition
{
    public TileMap DestinationMap { get; }
    public Point DestinationPosition { get; }
}
```

`TileMap` gets `Transitions: Dictionary<Point, MapTransition>`, `AddTransition` and `GetTransitionAt`, mirroring `ItemContainers`. A map can hold any number of them, each pointing to a different map. Both ends must be walkable tiles. A transition can also lead to another tile of its own map, working as a teleport. No map has one at the moment.

The destination is a direct reference to the map, so all maps are generated at startup and linked afterwards. If saving or lazy generation is added later, the reference would become a map id.

### Flow

1. `WalkAction.Perform` moves the character. If it is the `PlayerCharacter` and the new tile has a transition, it calls `World.ChangeMap(map, position)` and adds a `CharacterChangedMapEvent`.
2. `World.ChangeMap` removes the hero from the old map, places it on the new one and rebuilds the turn queue.
3. `CharacterChangedMapEventPresenter` calls `MapScreen.SetMap`.

### Rules

- Only the player uses transitions. NPCs walk over them as normal floor.
- Maps are kept for the whole session: items, deaths and explored tiles persist. NPCs on a map the hero has left are frozen.
- Two-way links are two transitions. The hero arrives **next to** the return transition, not on it.
- If the arrival tile is occupied, the nearest free walkable tile that isn't a transition is used.

### Existing code that would break

| Where | Problem | Fix |
|---|---|---|
| `World` / `TurnQueue` | The hero changes map in the middle of its turn. `GameEngine.ExecuteAction` uses `World.CurrentCharacter()`, so if the rebuilt queue doesn't start with the hero, an NPC would perform the hero's next action. | `ChangeMap` queues the hero first. |
| `GameEngine.Next` | NPC turns on the new map could land in the same `EventBag` as the map change. `MapScreen` would load the final state and then replay those events, and `AddItemContainer` throws on duplicates. | `Next` returns as soon as `CurrentMap` changes. The next frame continues the same turn. |
| `MapScreen.SetMap` | It reloads inhabitants but not item containers, so the old map's items would still be drawn. | Also call `LoadItemContainers`. |

## 4. Generators

The figures below were measured with caverns and castles of 100×50 and forests of 120×60. The maps of the game are now 128×64 (§4.5).

All three implement the existing, unused `MapGenerator` interface (`TileMap Generate()`). They receive width, height and a `Random` in the constructor, so a fixed seed reproduces a map in tests. A `BaseMapGenerator` holds the shared parts: filling, borders and flood fill.

### 4.1 Cavern

1. Split the map into cells of about 12×9 and put one node at a random spot in each.
2. Connect the nodes with a minimum spanning tree (Prim, with slightly randomised distances), then add about 12% of the remaining short edges as loops.
3. Carve each edge with a walker that drifts towards its target and sometimes steps sideways. Its brush is 2×2 or 3×3 and changes every few steps.
4. **Narrowing pass**: wherever a 4×4 block is fully open, put back one wall tile, only if its neighbours stay connected and nothing becomes 1 wide.

The tree guarantees that everything is connected. The last step is what keeps it tight: without it, tunnels merge where they run side by side.

| 300 seeds | Without narrowing | With narrowing |
|---|---|---|
| Floor that is 2–3 wide | 73% on average, 56% worst | 99.9% on average, 97% worst |
| Floor that is 1 wide | 0% | 0% |
| Connected maps | 300 / 300 | 300 / 300 |

*Rejected:* cellular automata, the usual choice for caves, gives wide chambers with no control over width and needs a repair step for disconnected areas. A plain drunkard's walk has the same width problem.

```
####################################################################################
####################################################################################
####################################################################################
####################################################################################
####..########################################################....##################
####..#########################........#.....################.....################..
####...#######################...............################....###############....
####...###############...#####...####........##########........#################....
####...###############...###....##########...##########........#################...#
####.....#############...###....#########....###########...#########################
####.....#############...###....#########....#####..#......#########################
####.....#############...###...##########....#####.........#########...#############
#####...##############...###...##########...######...##....#########...#############
######..#############....##....#########...#######.....#############...#############
######..###########......##....#########...#######......#############...############
######...##########....###.....#########...########.....############....############
######...##########..#####....##########...#########....########..#........#########
######...#########...#####......#######....##########..######.................######
######...#########.....####.....#######...###########..####.........###.......######
######....########.....####.....#######....##########..####.........########..######
######....#########....######.....#####....##########....#......#...########..######
######....##########...######.......###....############..#...###...#########...#####
#######....########....##########.....##...##########..#.....###..##########...#####
#######....########...#########............#########........###....#########....####
#######....########...#######................#####.................#########....####
########....########..#####.........#..#.....#####......##........##########....####
```

### 4.2 Castle

1. Split the map recursively, **alternating** vertical and horizontal. Each split line becomes a hallway, 2 wide for the first two levels and 1 wide after that.
2. Stop when a region is too small to split (minimum room 8×6 including walls), or at random at deeper levels for size variety.
3. Every remaining region becomes a walled room.
4. Each room gets a door onto a bordering hallway. Half of them get a second door on another side when possible, which creates loops.
5. The largest rooms get pillars, so they work as halls with some cover.

Because the direction alternates, every hallway ends at its parent hallway, and every room borders one. The map is therefore connected without any corridor routing: 300 / 300 seeds, with 26 rooms on average. Layouts with fewer than 15 rooms are retried, up to 20 times.

*Rejected:* random room placement with L-shaped corridors. It leaves irregular gaps and corridors that cut through rooms, which looks like a dungeon rather than a building.

```
####################################################################################
###############,#############,##########,#########,,###############,############,###
##............#,#...........#,#........#,#.......#,,#.............#,#..........#,#..
##............#,#...........#,#........#,#.......#,,#.............+,#..........#,#..
##............#,#...........+,#........+,#.......#,,+.............#,#..........#,#..
##............#,#...........#,#........#,#.......#,,#.............#,#..........#,#..
##............#,#####+#######,#####+####,#.......#,,###############,#..........#,#..
##............#,,,,,,,,,,,,,,,,,,,,,,,,,,#.......#,,,,,,,,,,,,,,,,,,#..........#,###
##............+,##+##########,#####+####,#.......#,,###############,#..........#,,,,
##............#,#...........#,#........#,#.......#,,#.............#,#..........#,#+#
##............#,#...........#,#........#,#.......#,,#.............#,#..........#,#..
##............#,#...........+,#........#,+.......#,,#.............#,#..........#,#..
##............#,#...........#,#........#,#.......#,,#.............#,#..........#,#..
#######+#######,#############,#........#,#.......#,,#.............+,#..........#,#..
#,,,,,,,,,,,,,,,,,,,,,,,,,,,,,#........#,#.......#,,#.............#,#..........#,#..
##############,#######+######,#........#,#.......#,,#.............#,#..........#,#..
##...........#,#............#,##########,#+#######,,#.............#,#..........#,#..
##...........#,#............#,,,,,,,,,,,,,,,,,,,,,,,+.............#,#+##########,###
##...........#,#............#,#+#######,#+########,,#.............#,,,,,,,,,,,,,,,,,
##...........#,#............#,#.......#,#........#,,#.............#,###+############
##...........#,#............#,#.......#,#........#,,#.............#,#...............
##...........#,#............#,#.......#,#........#,,#.............#,#...............
##...........+,#............#,#.......#,#........#,,#.............#,#...............
##...........#,#............#,#.......#,#........#,,#.............#,#...............
##############,#+############,#####+###,##########,,#.............#,#...............
#,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,#.............#,#...............
```
`#` wall, `.` room, `,` hallway, `+` door

### 4.3 Forest

1. Compute two layers of value noise (12-tile and 5-tile scale). It is about 30 lines, so no library is needed.
2. Use the noise as tree probability: 2% in clearings, 12% in normal woods, 34% in thickets.
3. Add boulder clusters of 1–4 tiles, about one per 110 tiles.
4. Surround the map with trees.
5. Flood fill, keep the largest region, and fill the unreachable pockets with trees.

On 300 seeds, 21% of the map is blocked on average (16–28%). Before step 5 the largest region already holds 97–99.9% of the floor, so filling pockets barely changes the map.

"Cover" here means that trees and boulders block movement and sight. Hit chance isn't rolled yet, so there is no cover bonus to apply.

*Rejected:* Poisson-disc sampling spaces trees evenly, which looks like an orchard and has no clearings. Uniform random placement has the same lack of structure.

```
TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT
T......TTT...T...............T.....TT.....................T.....TTT..TT....T.......T
T.......TT.T..^^...........................................T.....TTT.T.T.T.....T..TT
TT......TT..TT.^.....................T..^.................^^.....T.....TTT..TT.T.T.T
T.....T..TT.......................^.TT............T.....T..^......T.....TT.TTT..T..T
T.T.....TTT.T.....................^^..............T.........T..............T..T.....
TT.......T.......................^^^^........................................TT.....
T.....T.....^^^^....................^....^^..^..T..T......T....T................T.T.
T....T.............^T.......T.......................T...........^T..TTT..T....T.....
T.TTT..............^^.^.......................T.T.TT..................T.T....T.TT...
TTTTT.........^^....^...........................TTT...T..........T...TT..TT^^.....T.
TTT................^^.T............T..........T....................TT.^^TT.^^TTTTTTT
TTTT......................T................T.....TTTT..T..............T..T..T...T...
T....T...............T...................T..T.......T...............T.T.........T.T.
T....T.......................T..........T.....T.TT.................^..T.......T.....
T.....................T.T..^^^..........TT.TTT..TT.......................T....T...TT
TT.T...............................T.....TT..............T......T.......T.....TT....
T.........................T..............T.......T....................T..T....T.....
T......................T.............TT...T......T...^^..........T......T.TT....T...
T.......................T.^^......T..T..........T..T.^^...............T....T..T.....
```
`T` tree, `^` boulder

### 4.4 Placing the transitions

The player can't walk past a transition without using it, so one in a narrow passage would cut the map in two. A valid spot is a floor tile next to a wall whose walkable neighbours stay connected without it. A `TransitionPlacer` picks the first spot far from a random tile, which takes it to some end of the map, and each following one as far as possible (walking distance) from those already placed.

### 4.5 World layout

| | West | Centre | East |
|---|---|---|---|
| **North** | Forest | Forest | Forest |
| **Middle** | Forest | **Lindernix** | Forest |
| **South** | Forest | Forest | Forest |

- All maps are 128×64, the castle and the caverns included. Lindernix was truncated to its top-left corner, and the blocked tiles of its borders were cleared.
- Maps of the grid are connected by their borders. The player crosses by **walking out of the map**, and arrives at the same height or column of the other side. There are no transition tiles in the borders.
- Corners, and borders without a map at the other side, reject the movement. So do the borders of the castle and the caverns, which aren't connected.
- An arrow just outside the map marks each tile in sight from which the player can walk out.
- Each forest has one entrance to its own cavern. The castle's entrance is in Lindernix, in the road at the north of the fountain.

If a border tile of Lindernix is blocked when editing the level, it just can't be crossed there, from either side.

## 5. Visibility and fog of war

### Field of view

**Symmetric shadowcasting** scans outwards in four quadrants and tracks the visible slope range per row.

- It visits each tile about once. Casting a ray to every edge tile revisits tiles and leaves gaps along walls.
- It is symmetric between floor tiles: if A sees B, B sees A. The same code can then decide fairly whether an NPC sees the hero.
- It behaves well around pillars and in tight tunnels.

`TileMap.GetFieldOfView(origin, range)` returns the visible points, computed by `TileMapFieldOfView` the same way `FindPath` uses `TileMapPathfinder`. Walls in view count as visible. It uses `Tile.BlocksVision()` and also `TileInhabitant.BlocksVision`, which exists but is unused today.

At the default zoom the viewport shows about 61×16 tiles, so the base radius of 6 fits on screen. A character with a longer range can see tiles beyond the camera, and they count as seen.

### Vision range

`CharacterStat.VisionRange` **already existed**, with its identity in `Stats.json`, but nothing read it. It is now the radius, in tiles, for every character:

- `BaseCharacter` starts it at 6 (`BaseVisionRange`) instead of 0, and `Character.VisionRange` returns the range to use.
- Items change it with the existing `StatMutator(CharacterStat.VisionRange, value)`, which already has UI text. No new mutator is needed.
- The radius used is the stat rounded down, with a minimum of 1, so a penalty can never hide adjacent tiles.
- `PerceptionSkillLevelingHandler` added a full +1 per level. It now adds 0.06 (1% of the base 6), as the skill's text says, which gives 12 at level 100.

### Line of sight rule

`World.CanSee(character, position)` checks the field of view from the character's position, using its own `VisionRange`.

- `CastTileTargetAbilityAction` and `UseItemOnTileAction` fail validation with a new `OutOfLineOfSightResult` when the performer can't see the tile. This covers Spark, wands and any later tile-targeted ability, for the hero and NPCs alike. The check runs before the ability's or item's own validation, so the result never reveals whether someone is there.
- Melee, stealing and trading need an adjacent target, which is always visible.
- Enemy AI will use the same method when it is reworked (§8, deferred). `Bandit` is not changed in this plan.

### State

Each `TileMap` keeps a grid of `TileVisibility { Hidden, Explored, Visible }`, so a map is remembered when the hero returns. `World.UpdateVisibility()` turns `Visible` into `Explored` and then marks the new field of view. It runs in `World.Initialize`, in `World.ChangeMap` and in `GameEngine` after every performed action, so equipping an item that changes `VisionRange` updates the view immediately. It does nothing once the hero is dead.

### Drawing

| State | Tile | Signposts, weapon racks | Characters, item piles |
|---|---|---|---|
| `Hidden` | empty | not drawn | not drawn |
| `Explored` | 50% alpha | 50% alpha, once seen | not drawn |
| `Visible` | as today | as today | as today |

**The 50% alpha needs an opaque cell background.** Identities build glyphs with a transparent background. I measured a glyph of colour (200, 100, 40) through the same nesting of surfaces that `MapScreen` uses:

| Glyph | Result on screen |
|---|---|
| 50% alpha on a transparent background | (25, 13, 5), only 12.5% |
| 50% alpha on a **black** background | (100, 50, 20), exactly 50% |

So `TileIdentity` and `TileInhabitantIdentity` get a `GetExploredGlyph()` that returns the identity's own colour at 50% alpha over black. `Tiles.json` needs no second colour, and any new tile works automatically.

`VoidFloor`, most of Lindernix's open ground, has an empty glyph, so it looks the same hidden or explored. That includes the main road. In those areas the fog only shows on the paths, walls, grass and trees around them. The generated maps don't use it.

### Closing information leaks

- The look-at, stealing and ability targeting states read `CurrentMap.GetInhabitantAt` on hover, which would reveal hidden characters. They use `TileMap.GetKnownInhabitantAt` instead, which follows the same rule as the drawing: anything in a visible tile, and signposts or weapon racks in explored ones.
- Clicking a tile that isn't visible can't steal from it. Abilities and items are already rejected by the rules above.
- The "X died!" message and the melee flash are skipped when they happen out of sight.

## 6. Game over

1. `PlayerCharacter.Die` does what every character does (drops its items, leaves the map, `CharacterDiedEvent`) and then adds a `PlayerCharacterDiedEvent`. `BaseCharacter.Die` becomes `virtual` for this.
2. `GameEngine.Next` stops as soon as the hero is dead and does nothing on later calls. This also fixes a crash in `TurnQueue.Current` when the hero died on its own turn while being last in the queue (always the case in Lindernix) or alone on the map. An NPC that dies because of its own action now passes the turn to the next character.
3. `PlayerCharacterDiedEventPresenter` opens a new `GameOverScreen`, a `TopLevelScreen` like the others. It tells the player that they have died and has a **Restart** button (`ButtonBox`, as in the trade screens). Enter also restarts and Esc exits.
4. Restarting generates a new world: new hero, new maps, nothing explored. `RootScreen` only raises a restart signal. `Program` handles it by creating a new world and `RootScreen`, so no state from the previous game is left behind.

**Related fix.** A character with two weapons keeps attacking after the first one kills the target. The second `MeleeAttackEvent` then comes after the death event, and its presenter looks up a character already removed from `MapScreen`, which throws. A dual-wielding enemy would crash the game instead of showing the death screen. `MeleeAttackEventPresenter` will skip the animation when the target is no longer on the map. Also, dying with an empty inventory no longer reports dropped items, which crashed the log message.

## 7. Implementation phases

Each phase leaves the game playable, includes its tests, and updates `Architecture.md` and `Testing.md`.

| # | Phase | Main tests | Status |
|---|---|---|---|
| 1 | Tiles, `BlocksVision`, identities | Walkability and vision rules. The identity tests pick up new tiles automatically. | Done |
| 2 | Field of view, `VisionRange` and fog of war, on Lindernix | Walls, pillars, doors, radius, symmetry on random maps. Equipping and unequipping a vision item, Perception levels. Hidden, explored and visible drawing. No leaks on hover. | Done |
| 3 | Line of sight for ranged actions | Spark and wands rejected through walls and beyond the vision range, for the hero and NPCs. | Done |
| 4 | Game over | Event order, engine stopped after death, death alone on a map, death by a dual-wielding attacker, screen contents, restart by button and by key. | Done |
| 5 | Transitions and the three fixes in §3 | Hero keeps its turn, frozen NPCs, occupied arrival tile, items and fog kept on return. | Done |
| 6 | The three generators | Over many seeds: one connected region, closed borders, cavern width, room count, tree density. Same seed gives the same map. | Done |
| 7 | `TransitionPlacer` and world layout, with the Lindernix shortcuts | Every map reachable from Lindernix and back. No transition splits its map. | Done (layout replaced by phase 8) |
| 8 | Connected borders and the 3×3 world (§4.5) | Crossing anywhere except the corners, in both ways. Closed outside. Arrows. One cavern per forest. | Done |

Some `MapScreenTests` that assumed the whole map is drawn were updated in phase 2.

## 8. Decisions

### Agreed

1. The new maps stay empty for now.
2. Lindernix is the centre of a 3×3 grid of maps connected by their borders. The other 8 are random forests, each with its own cavern.
3. Vision radius is 6 and belongs to the character, as `CharacterStat.VisionRange`, so items can change it.
4. Each Perception level adds 1% of the base vision range.
5. The hero's death ends the game and opens a screen that says so, with a restart button.
6. Blank tiles that make the fog hard to see, and vision reaching past the camera, are accepted as they are.

### Deferred: enemy AI

*Done later in [CreaturesAndAI.md](CreaturesAndAI.md).*

No map has enemies yet, so this is left for a later stage:

- Enemies must see a character before interacting with it (agreed), using `World.CanSee`.
- What an enemy does when it loses sight of its target, and how far away it notices one. The bandit's 7-tile notice distance is now longer than its vision range of 6.
- `Bandit` stores its target's `MapObject`. Once transitions exist, that object is stale after the hero leaves and returns, and the bandit would chase the old position. This must be fixed before bandits are placed on any map.
- `TileMap.FindPath` gives up after searching 2000 tiles (AStarLite's default `SearchLimit`) and returns no path, even if there is one. The bandit only searches nearby, but an enemy crossing one of the new maps would need a higher limit.
