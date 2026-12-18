# Plan – Gathering

**Status – Implemented and verified on 2026-12-18.** The decisions were confirmed on 2026-12-18 and are recorded in section 9. The implementation checklist in section 8 tracks progress. Gathering, mineral processing, cooked fish, Bob's shop and forest rivers are all in scope.

## 1. How gathering plays

1. The player approaches a tree, mineral vein or fishing spot. Pressing **[H] Gather** enters a tile-targeting mode like the existing attack mode. **[G]** continues to pick up items from the ground.
2. Hovering over a resource node shows its name, the resource it yields, the best usable tool in the player's inventory, its condition cost and the approximate quality of the yield. Clicking the node submits the gathering action. Escape or pressing [H] again cancels targeting.
3. Gathering requires an orthogonally adjacent tile, in keeping with melee reach, walking and the existing `Point.IsAdjacent` method. Fishing is done from the bank or a bridge.
4. A successful action takes one turn, creates one resource item in the player's inventory and reduces the selected tool's condition by the cost in the table below. A separate 50% roll determines whether the node disappears. Surviving nodes can be gathered again, with a new quality and depletion roll on each use.
5. A failed action (wrong tool, insufficient condition, empty tile, out of reach or node already depleted by another player) reports the reason without consuming the turn or damaging anything.

| # | Activity | Resource node | Required carried tool | Yield | Condition cost |
| --- | --- | --- | --- | --- | --- |
| 1 | Mining | Copper, tin, coal or iron vein | Pickaxe | One unit of the corresponding raw mineral | 1 |
| 2 | Fishing | Small or big fishing spot | Fishing rod | One Small Fish or Big Fish | 1 |
| 3 | Woodcutting | Tree | Any axe | One Wood Log, higher quality | 1 |
| 4 | Woodcutting | Tree | Any sword or dagger | One Wood Log, low quality | 5 |

Having the tool in the inventory is sufficient, including a weapon currently equipped. A tool needs at least the condition it will spend. The last usable point may be spent and leave the item at zero condition. Tools remain in the inventory when exhausted and another usable tool is required for further gathering. Repairing and gathering skills will be implemented in a later stage. Gathering itself requires no additional skill, mana, stamina or equipment slot.

Each successful use is guaranteed to yield an item. With a 50% depletion probability per use, a fresh node yields two items on average. Some disappear on the first use and others last considerably longer. This produces the requested uncertainty using the same rule for every resource. Depleted nodes stay gone for the lifetime of the world. Respawning will be implemented in a later stage.

## 2. Existing systems to build on

| # | Existing code | Relevance |
| --- | --- | --- |
| 1 | `GameRules/Items/BaseItem`, `ItemQuality`, `ItemCondition` | Items already have quality and condition in the 0–100 range. `AlterCondition` also notifies equipment that its condition changed. |
| 2 | `Demo/Items/Materials/Material`, `MadeOfMaterial`, `MaterialItemBlueprint` | Wood, iron and steel are already material variants. Extend them with bronze. The material-aware item constructors and blueprints can create different tool grades. |
| 3 | `Demo/Items/Weapons/BaseAxe`, `BaseSword`, `BaseDagger` | Axes are already a distinct weapon family. Sword and dagger eligibility needs an explicit slashing capability because combat uses physical damage for all ordinary melee weapons. |
| 4 | `Demo/Items/Instances/WoodLog`, `BaseMetalIngot`, `IronIngot`, `SteelIngot` | Wood logs are already ingredients for torches and campfires. Sword recipes use ingots and take the equipment material from them. Add bronze ingots and processing recipes for the three forgeable metals. |
| 5 | `Demo/Inhabitants/MapBoards/MapBoard`, `Campfires/Campfire` | Both are persistent non-character inhabitants. They demonstrate state capture, identities and removing a map object. |
| 6 | `GameRules/Characters/Actions/CraftAction`, `Application/Screens/Main/States/AttackState` | The action validates and performs a turn on the authoritative world. The screen already has tile targeting and a preview of action availability. |
| 7 | `Demo/Worlds/MapGenerators/ForestMapGenerator`, `CavernMapGenerator`, `MapPopulator`, `OverworldGenerator` | The forests and their linked caverns are procedurally generated and populated in distinct steps. There are eight forests and eight caverns in a generated world. |
| 8 | `Demo/Characters/BaseTrader`, `BaseTraderBlueprint`, `ItemPool`, `MapLoader` | Bob can use the normal stationary trader, conversations, randomly generated stock and placement from the Lindernix Ogmo level. |
| 9 | `Demo/Worlds/StarterCharacters`, `CharacterDraft` | The character creation shop already sells axes and other weapons. Add dedicated gathering tool offers and account for material restrictions in its seeded item construction. |
| 10 | `Demo/Crafting/Recipes/CookedMeatRecipe`, `BaseFoodIngredient`, `BaseFoodBasic` | The existing food recipe and ingredient-group patterns support a shared cooked fish recipe and raw edible fish. |

## 3. Resource nodes and gathering rules

### 3.1 Resource node inhabitants

Introduce a `ResourceNode` contract under `GameRules/Gathering` extending `TileInhabitant`. It describes how a node accepts a tool and creates its resource. Keep resource-specific content in Demo, including the tree, copper, tin, coal and iron veins, and the two fishing spots. A small gathering-tool capability provides a gathering activity, material quality contribution and wear cost. The capability can be implemented by existing weapon families as well as dedicated tools.

| # | Inhabitant | Underlying tile | Behavior when depleted |
| --- | --- | --- | --- |
| 1 | Tree | `ForestFloor` | Removes the obstacle and vision blocker, exposing walkable ground. |
| 2 | Copper vein | `CavernWall` | Exposes the original solid rock wall. |
| 3 | Tin vein | `CavernWall` | Exposes the original solid rock wall. |
| 4 | Coal vein | `CavernWall` | Exposes the original solid rock wall. |
| 5 | Iron vein | `CavernWall` | Exposes the original solid rock wall. |
| 6 | Small fishing spot | `Water` | Exposes the original river water. |
| 7 | Big fishing spot | `Water` | Exposes the original river water. |

Each node is a stationary inhabitant with its own ID and identity. Nodes can follow the existing `Restorable` pattern with their ID and type sufficient to reconstruct their fixed properties. There is no need for a stored remaining yield count when depletion is rolled on each gathering action. Trees block vision and occupy their tile. Veins and fish can be placed on existing non-walkable terrain, as `TileMap.AddInhabitant` permits this. Nodes disallow items beneath them.

Nodes are unattackable and immune to ordinary attacks, including abilities that deal damage. Their only depletion mechanism is gathering. Bumping into one displays a short gathering hint. Resource nodes implement `CanBeAttacked` accordingly, and `WalkCommand` needs an explicit case for them before its attackable fallback. Gatherable vegetation behaves as a physical obstacle until successfully harvested to depletion.

### 3.2 Action flow

Add a single `GatherAction` implementing `CharacterAction`, with the target position and intended node ID and selected tool ID. Using IDs as action parameters allows an exhausted node or a missing tool to be handled as an ordinary invalid action even if it has already disappeared from the server's entity collection.

1. Resolve the performer, current map and target tile. Check reach and that the intended resource node still occupies the target.
2. Resolve the selected tool in the performer's current inventory. Check that it is suitable for the node and has enough condition for its wear cost.
3. During `Perform`, compute the yield quality, construct the resource with a new ID and add it to the inventory with full condition. Apply wear through `Item.AlterCondition`.
4. Roll the 50% chance once. On depletion call `TileMap.RemoveInhabitant`; otherwise leave the same node instance in place.
5. Emit a gathering event containing the performer, resource, tool, target and whether the node survived. The application can present the gain and remaining tool condition in a single localized log message.

Tool selection and quality calculation should be shared between the action and the UI preview. The preview is deterministic and can display a quality range. The actual quality and depletion rolls occur only when the action is performed. This keeps local, hosted and dedicated games consistent and handles two players targeting the same node in continuous time. The server executes their actions in order, so a later action succeeds only if the node survived and the tool remains available.

### 3.3 Tool selection

Automatic selection chooses among compatible tools with enough condition, preferring axes over other slashing weapons, then higher expected yield quality, then higher remaining condition. Ties use the inventory order. Showing the actual selected item before the click lets the player know which piece of equipment will wear. The action holds that choice and rechecks it when performed.

All axes, swords and daggers qualify through `BaseAxe`, `BaseSword` and `BaseDagger`. Axes use the dedicated woodcutting quality and wear rules. Swords and daggers use the improvised woodcutting quality and wear rules. Add the gathering capability at the family level, so future slashing weapons can opt in without modifying the gathering action. Staffs, maces and ranged weapons have no such capability.

## 4. Tools, quality and resource items

### 4.1 Tool variants

1. Add `Pickaxe` and `FishingRod` as ordinary `ItemCategory.Tool` items with the material, condition and quality constructor pattern. Existing material blueprints can generate them and the inventory can show their material and quality. No equipment slot is required.
2. Pickaxes can be iron or steel. Fishing rods can be wood, iron or steel, representing the grade of the rod's working components. Existing axes and eligible slashing weapons retain their material and weapon properties and also support the new bronze equipment material.
3. Bob stocks both new tools and suitable axes, including an affordable hand axe. Ensure a basic usable variant of each tool exists in every generated shop, so random stock never prevents gathering altogether.
4. Add pickaxes and fishing rods to `StarterCharacters.StockQuantity` and create their entry-level material variants in its existing seeded offer generator. The current material-aware starter constructor defaults to wood for every item, so give the starter pickaxe iron and the starter rod wood. Starter axes already exist. Both new tools should be available at full condition, quality 50, within the character creation budget.

### 4.2 Gathering quality formula

Use one formula for every activity, with an additional restriction for improvised woodcutting. The quality of the tool has the largest effect, the material gives a smaller bonus, and a random roll creates a narrow spread. The existing 0–100 quality range fits crafting and trading directly.

```text
Material bonus = 0 for wood, 5 for bronze, 10 for iron, 20 for steel
Base yield quality = 10 + 0.65 * tool quality + material bonus
Yield quality = clamp(round(Base yield quality + random(-5, 5)), 1, 100)
For axe-gathered wood, minimum yield quality = 30
For other slashing weapons, yield quality = clamp(round(Yield quality * 0.25), 1, 25)
```

The explicit woodcutting ranges guarantee that even a poor axe produces better wood than the best improvised cutting weapon. Condition determines whether a tool can be used, while quality and material determine the output. This also allows a worn exceptional tool to produce exceptional resources until it is exhausted.

| # | Tool | Tool quality | Resource quality range |
| --- | --- | --- | --- |
| 1 | Wooden fishing rod | 50 | 38–48 |
| 2 | Iron pickaxe | 50 | 48–58 |
| 3 | Steel axe | 80 | 77–87 |
| 4 | Steel sword | 80 | 19–22 |

The original wood, iron and steel values and woodcutting quality ranges are agreed. Bronze's proposed bonus is 5, between wood and iron. Gathering uses `Rng.Int` for the small variation and `Rng.Bool` for depletion. Separate the rolls so tool grade affects quality and has no effect on the fixed depletion chance or wear amount.

### 4.3 Resource items and relation to crafting

| # | Resource | Representation |
| --- | --- | --- |
| 1 | Wood | Reuse `WoodLog` with the gathered quality. Existing wood recipes work directly. |
| 2 | Copper | `CopperOre`, a quality-bearing mineral item. |
| 3 | Tin | `TinOre`, a quality-bearing mineral item. |
| 4 | Coal | `Coal`, a quality-bearing raw mineral resource used in steelmaking. |
| 5 | Iron | `IronOre`, a quality-bearing mineral item. |
| 6 | Small Fish | New `BaseFoodIngredient` item, relatively light with a smaller food and sale value. |
| 7 | Big Fish | New `BaseFoodIngredient` item, heavier with greater food and sale value. |

### 4.4 Mineral processing and bronze equipment

Add a `BronzeIngot` deriving from `BaseMetalIngot` and reuse `IronIngot` and `SteelIngot`. The equipment material enum contains Wood, Bronze, Iron and Steel. Copper, tin and coal exist solely as raw mineral ingredients, and the ingot item types are Bronze Ingot, Iron Ingot and Steel Ingot.

| # | Recipe | Ingredients | Product |
| --- | --- | --- | --- |
| 1 | Bronze Ingot | 1 Copper Ore + 1 Tin Ore | 1 Bronze Ingot |
| 2 | Iron Ingot | 2 Iron Ore | 1 Iron Ingot |
| 3 | Steel Ingot | 2 Iron Ingots + 2 Coal | 1 Steel Ingot |

The user confirmed the iron recipe uses two iron ores. Each bronze or iron ingot uses two raw minerals. Steel uses two iron ingots and two coal, equivalent to four iron ores and two coal from raw minerals.

1. Implement the three recipes using the existing `BaseRecipe` and `IngredientRequirement` patterns, with a new ingot recipe category. The proposed default is that all three are known from the start, require the existing Anvil and Fire crafting sources and consume their listed ingredients. Lindernix already has a cobbled floor at `(43, 44)` between the blacksmith's hearth and anvil, so the existing stations can supply both capabilities. Verify this using the normal crafting source checks. Carried fire sources work through existing crafting rules.
2. Use the existing crafting quality and condition calculations for the resulting ingot. All ingredients contribute to quality, including coal in the steel recipe, so gathering quality matters throughout the processing chain and subsequent equipment crafting. Crafting skill/stat bonuses function as they do in other recipes.
3. Add `Material.Bronze` to the enum, material multiplier, identities and localization. Propose a multiplier of `0.75` between wood (`0.5`) and iron (`1.0`), with steel at `1.5`. This makes bronze an intermediate equipment material while retaining the approved gathering quality balance. Add bronze to existing material tables that randomly select weapon/armor materials, with some of the common wood weight transferred to bronze. Preserve guard equipment distributions and starter defaults where they intentionally specify one material. Bronze ingots automatically qualify for the existing sword recipes through `BaseMetalIngot`.
4. Group the four raw minerals for trader stock and purchase rules separately from the `MetalIngots` pool. Bob's shop sells all four and all three ingot types. Existing blacksmith purchasing and crafting logic can accept bronze ingots through the ingot pool.
5. Set ore and ingot base values with the ingredient costs and existing buy/sell calculations in mind. Check the metal-processing recipes against the trader economy, so upgrading ores through repeated trading does not accidentally create unlimited gold. Steel requires substantially more inputs than the other ingots.

### 4.5 Fish and cooking

1. Implement Small Fish and Big Fish as edible raw `BaseFoodIngredient` items through a shared fish ingredient group. Both retain gathered quality and have distinct food, weight and sale values.
2. Add a `CookedFish` item derived from `BaseFoodBasic` and a recipe known from the start under Food. Use a Fire crafting source and one fish of either size as the ingredient. The proposed initial yield is one Cooked Fish per raw fish, applying the existing crafting quality calculation. This follows `CookedMeatRecipe` and lets the player cook their catch over an existing hearth, campfire or other available source.
3. Add the fish ingredient group identity and both item and recipe identities/localization. The existing `ItemPool.FoodIngredients` automatically includes the two raw fish items, so the pantry and character creation stock will offer them. `BaseFoodBasic` also makes cooked fish available through existing basic food stock rules. Fish-specific dishes will be added in a later stage.

## 5. World generation

### 5.1 Trees in forests

`ForestMapGenerator` currently generates tree terrain at three densities based on two value noises, uses tree terrain for closed map borders, and fills disconnected walkable areas with tree terrain. Preserve the existing distribution of clearings, woods and thickets.

1. Replace interior tree tiles with Tree inhabitants on `ForestFloor`. During terrain construction, keep a set of pending tree positions, treating them as obstacles in the generator's region checks. Materialize them when building the final map, before choosing transitions or populating characters. This keeps trees out of boulder clusters and paths used for exits.
2. Use a permanent dense-underbrush tile for the closed forest boundary and for any isolated areas that need filling. Give it appropriate movement and vision blocking. A distinct boundary tile is important because a player could otherwise harvest the world's outer fence of trees and change the established map topology. Open borders stay fully open except their corners.
3. Preserve the base generator's connected-walkable-area guarantee by accounting for pending tree positions. Each tree node should have an orthogonally adjacent accessible forest tile. Thin out inaccessible clusters or adjust the pending tree positions before finalization. Once a tree disappears, it creates additional walkable ground.
4. Ensure `TransitionPlacer`, pathfinding, NPC spawn selection, sight and generation tests consider occupancy. Runtime pathfinding already treats occupied tiles as blocked, and `World.UpdateVisibility` already accounts for vision-blocking inhabitants. Generation helpers that inspect tile walkability alone need to reflect the new representation.
5. Retire the old tree terrain from generated maps, update `OldMapGenerator` and any remaining code/test references. Existing glyph 157 can move to the Tree inhabitant identity. Preserve numeric tile values used by Ogmo and saves.

The existing forest density tests target roughly 5.4–6.2% interior tree coverage. On 128×64 forests this represents hundreds of nodes per forest and thousands of potential logs across a world. This keeps the original look, and the log price, tool wear, trader gold and actual harvesting demand should be considered when balancing abundance.

### 5.2 Rivers and bridges

Generate rivers as part of `ForestMapGenerator`, with a single 40% chance per forest. If selected, generate one or more short, independent rivers entirely within that map. Use the agreed distribution of one river 70% of the time, two 25% of the time and three 5% of the time among river-bearing forests, scaled down on the smallest supported maps. The overall chance remains 40% for a forest to contain water.

1. Use a seeded wandering path made of orthogonally connected positions, with an approximate length of 12–35 tiles and width of 1–2 tiles on regular 128×64 forests. Scale dimensions to smaller maps. Keep a margin of at least two tiles from every map edge and avoid contact with another river. Rivers can represent small streams with local springs and pools as their ends.
2. Build rivers before finalizing trees and boulders. Clear any overlapping pending obstacles on the channel and reserve banks where needed. Use the existing `Water` tile, which is non-walkable and provides a water crafting source.
3. Include at least one small bridge per river, using existing `Bridge` tiles. Choose a straight cross-section near the middle, with a complete span from one accessible bank to the other. Reserve the landing tiles and avoid trees or boulders on them. Add a second bridge if the river is long enough to benefit from it.
4. Validate that the water/bridge layout leaves one connected land region, keeps every open border intact, has reachable banks and permits a cavern entrance to be placed. Try another layout if necessary, with a bounded fallback to a shorter valid river if the forest was selected for river generation. This matters for the 20×20 minimum forest size as well as regular maps.
5. After the final forest map is created, place fishing spots on water positions touching reachable dry ground or bridge tiles. Prevent nodes on bridges. Start with one spot per roughly six exposed water tiles, a minimum of one spot per river and a 75% small / 25% big fish weighting. Make both sizes visually distinct and preserve navigability after harvesting. Use the generator's seeded random source for all positions and types.

The river geometry is terrain while fish are removable inhabitants. The river continues providing a crafting water source after its fish have been exhausted. Since only the forest generation path adds fishing spots, Lindernix's moat, river, fountain and other city water remain free of fish. No river reaches a neighboring map. A small river ratio of 40% per forest means an average of 3.2 river-bearing forests in the eight-forest overworld, with natural variation in any individual world.

### 5.3 Mineral veins in caverns

The current overworld uses `CavernMapGenerator` for the underground maps. Add a resource placement step there or in `MapPopulator.PopulateCavern`, after exits have been established and before creature placement.

1. Find interior `CavernWall` tiles adjoining reachable `CavernFloor` positions. Exclude the outer border and any positions that could interfere with entrance and landing tiles.
2. Place veins as inhabitants on these wall tiles. This makes the veins mineable from the tunnel while leaving its existing narrow passages traversable. Removing a vein reveals rock and avoids changing tunnel geometry.
3. Use the same rule for future cave generators. Keep the castle dungeon and city free of veins.
4. Start with the agreed density of about 8–16 veins per regular cavern, distributed along tunnels. For the expanded set of four minerals, the proposed starting weights are 25% copper, 25% tin, 35% iron and 15% coal, with at least one of each where the map size permits it. Equal copper and tin weights match the bronze recipe, with more iron than coal available for both iron and steel recipes. A few adjacent veins are reasonable, while scattered deposits reward exploring. Adjust counts to avoid saturating smaller maps.

`MapPopulator` currently places 8–12 loose logs in every forest and occasionally places loose ingots in a cavern. Remove both placement steps and their obsolete blueprints/constants. Naturally spawned wood and minerals come from gathering nodes. Retain the cavern's recipe loot. Bob supplies raw resources and finished ingots for players who prefer trading.

## 6. Bob's General Store in Lindernix

The city already has four shop premises marked for rent. Use the vacant premises north of the main avenue and closest to the west gate, at map board position `(15, 28)`. The Ogmo level has wooden floors, counters, a double-door entrance and a rental sign at `(17, 32)` there. Bob's position `(15, 27)` between the counters is reachable for conversation from an adjacent floor tile.

1. Add `GeneralTrader` deriving from `BaseTrader`, a `GeneralTraderBlueprint` and a conversation using the existing trade and farewell choices. Bob is a citizen, stays at his shop, uses the normal trader combat and service rules, and is created by the level loader like Rickard and Crystalys.
2. Stock guaranteed pickaxes, fishing rods and axes with material variants and quality/condition. Proposed stock for a party is 4–6 pickaxes, 4–6 rods, 4–6 axes, 15–25 logs, 8–12 units of each raw mineral (copper ore, tin ore, coal and iron ore), a small supply of each bronze, iron and steel ingot, and 4–6 torches. Start with usable condition and affordable entry-level prices. Apply the existing `ItemBlueprint` and `BlueprintExecutor` patterns to guarantee the required categories. Bob buys gathering tools, wood, raw minerals, ingots and torches using `Buys` and the current trading prices. The pantry buys fish through its normal food pool.
3. Update `Lindernix.json` with Bob's humanoid entity and a shop sign replacing the rental sign. Update the Ogmo project entity options as well, so the map can still be edited normally.
4. Add `CityPlace.GeneralStore`, update `Lindernix.BoardPlaces` and its localized identity. Move the `(15, 28)` marker out of `PremisesForRent`, keeping the other three rental markers. Append or assign the number carefully so the map still fits its legend.
5. Add a Town Crier choice and page about Bob, with directions, what he sells and the availability of gathering supplies. The existing Equipment conversation can include this additional merchant and its introductory text can mention tools. Add a new `CrierAnnouncement` associated with `GeneralTrader` in `AnnounceBehavior._subjects`, following the existing merchant announcements and their localized identities.
6. Replace all 105 tree terrain tiles in the current Lindernix level with appropriate decoration, for example flowers, hedges and grass in the park/backyards, and suitable lamps or flowers along streets. Preserve paths, doors, entrances and the look of the park. Review the city in the game and on its map board. There are no gatherable trees in Lindernix.

Bob uses the same finite inventory and gold as other traders. Trader restocking is deferred. Players can also purchase gathering tools at character creation, so Bob has a role in replacement tools and material purchases. Tool scarcity and the number of resources that can be acquired before depletion should be balanced around that, especially in multiplayer. The existing blacksmith trade can continue handling weapons, logs and ingots.

## 7. User interface, persistence and multiplayer

1. Implement `GatherState` following `AttackState` and the tile-use states. Extend `DefaultState` with the chosen key, including its living-player key check. A hover preview should show the node, yield, compatible tool, wear and possible quality range, or the reason gathering is unavailable. Reuse `StartTargetCursor` and the click/escape behavior. The resulting UI should work in turn-based and continuous time, including a stale hovered tile and a node removed by a different player.
2. Introduce the necessary `ActionResult` types and error presentation for gathering, reusing `OutOfRangeResult`, `NotEnoughConditionResult` and other existing results where suitable. A successful event presenter can report what was collected and whether the node is exhausted. Update the controls/help text and the node information shown when examining a tile.
3. Add item, material, tile inhabitant, city place, signpost and conversation identities where required. Reuse the old tree glyph, the existing river/bridge glyphs, and distinct readable glyphs and colors for fish and minerals. All player-facing text must be in both English and Spanish Fluent files under `Application/Files/Localization`, following the localization guide and glossary. Add new terms to the glossary as appropriate.
4. Use normal `Restorable` state capture for new items, material variants and inhabitants. The existing serializer discovers game types, and the multiplayer replica already synchronizes inhabitant removal and item state changes. Test that a depleted tree is removed from the displayed map and from the server's snapshots, and that its floor is traversable. Test water and wall nodes similarly. Check that the steady-state entity count and snapshot sizes are reasonable with hundreds of trees per forest.
5. This feature starts with new worlds. Compatibility with pre-gathering saves is outside the implementation scope. Preserve numeric tile values used by the Ogmo map while replacing the former Tree terrain. New worlds must save and load normally, including tool wear, crafted ingots, fish, trader stock and depleted nodes.

## 8. Implementation checklist

**Progress – 7 of 7 implementation phases complete (36 of 36 tasks).** Check each task when its implementation and associated verification are complete. Mark the phase complete once all of its tasks are checked. Update this section as work progresses.

### P1. Gathering rules and tools

- [x] **P1.1** Introduce the common resource node and gathering tool capabilities, all seven node types, their raw resource items and the two new dedicated tools.
- [x] **P1.2** Implement the gathering capabilities of every axe, sword and dagger family. Preserve the existing combat behavior of these weapons.
- [x] **P1.3** Implement automatic selection and the agreed quality formula for existing materials. Wear costs are 1 for dedicated tools/axes and 5 for swords/daggers. The bronze bonus is added in P5.2.
- [x] **P1.4** Implement `GatherAction`, including orthogonal reach, inventory and condition checks, adding the item, independent quality and depletion rolls, and a gathering event. Exhausted tools remain in the inventory. Exhausted nodes stay removed.
- [x] **P1.5** Give resource nodes unattackable behavior and handle bumping into them without performing combat.
- [x] **P1.6** Verify all valid and invalid tool/target combinations, selection priorities, insufficient condition, exact wear, 50% depletion, quality ranges and gathering's one-turn duration.

### P2. Gathering input and presentation

- [x] **P2.1** Add the [H] gathering state, cursor, hover preview, cancellation and living-player key handling.
- [x] **P2.2** Add action errors and localized gathering events, tool and node examination information.
- [x] **P2.3** Add identities, glyphs, colors, English and Spanish texts for tools, nodes and raw resources, following the localization guide and glossary.
- [x] **P2.4** Verify targeting, cancellation, wrong-tool feedback, depleted tool replacement, automatically selected equipped weapon wear, and both time modes.

### P3. Forest terrain and trees

- [x] **P3.1** Replace interior tree terrain with Tree inhabitants on forest floor, keeping the terrain and obstacle generation connected.
- [x] **P3.2** Add non-gatherable dense underbrush for closed borders and isolated areas. Update obsolete tree tile references and identities.
- [x] **P3.3** Verify the approved forest density, tree accessibility, open borders, NPC spawn placement, pathfinding and sight. Update affected generator/AI tests.
- [x] **P3.4** Verify a depleted tree exposes walkable floor and updates visibility, and remove loose logs from forest population.

### P4. Rivers, bridges and fish

- [x] **P4.1** Implement the seeded 40% per-forest river selection and agreed 70/25/5 river count distribution, short interior streams and suitable bridges.
- [x] **P4.2** Generate reachable small and big fishing spots with the agreed density and weighting, excluding city water and bridge tiles.
- [x] **P4.3** Verify water and bridges stay within forest interiors with connected land, accessible banks and valid cavern entrances. Check multiple seeds and minimum map sizes and measure the forest river occurrence rate across a suitably large seeded sample.
- [x] **P4.4** Add the edible fish ingredient group, Cooked Fish and the fire-based cooking recipe, with localization.
- [x] **P4.5** Verify both raw fish as food and as ingredients, correct cooking outputs/quality, depletion revealing water, and forest water's continuing crafting-source behavior.

### P5. Mineral veins, smelting and bronze

- [x] **P5.1** Place the four mineral vein types on cave/cavern walls with the agreed total density and proposed mineral weights. Remove loose ingots from cavern population.
- [x] **P5.2** Add `Material.Bronze`, its proposed equipment multiplier and gathering quality bonus, material identity/localization and relevant random material tables.
- [x] **P5.3** Add Bronze Ingot and the three mineral processing recipes in section 4.4, the ingot recipe category and all associated identities and localization.
- [x] **P5.4** Integrate bronze with existing material-based equipment, ingot groups, sword recipes, presentations and trading values.
- [x] **P5.5** Verify exact recipe inputs and outputs, crafting station availability, inherited quality, bronze equipment properties and suitable base values for the raw minerals and all three ingots.
- [x] **P5.6** Verify all veins can be gathered from the connected cave/cavern floor, depletion exposes solid rock, and no mineral nodes spawn in the city or castle dungeon.

### P6. Bob, character creation and city updates

- [x] **P6.1** Add GeneralTrader, blueprint, conversation and buying rules. Guarantee tools, all raw mineral types, wood logs, all ingot types and torches in his initial stock.
- [x] **P6.2** Add pickaxe and rod offers to the seeded starter shop and verify that an affordable axe, pickaxe and rod can be bought at creation.
- [x] **P6.3** Place Bob and his sign in the west-gate shop, update the Ogmo project, city map board legend and rental markers.
- [x] **P6.4** Add Town Crier dialogue, announcements and directions to Bob, with the associated identities and localization.
- [x] **P6.5** Replace all city tree terrain with suitable decoration while preserving paths, park, entrances and city water.
- [x] **P6.6** Verify initial stock, buy/sell flow, prices and seeded starter offers, dialogue, signage, map markers and the absence of gathering nodes from Lindernix.

### P7. Persistence and integration

- [x] **P7.1** Round-trip a new world containing worn tools, gathered resources, crafted ingots and bronze equipment, cooked fish, surviving nodes, removed nodes and Bob's changed stock.
- [x] **P7.2** Exercise two players gathering the same node, a stale target and a tool becoming unavailable while targeting. Verify that the authoritative results replicate correctly in both time modes.
- [x] **P7.3** Check content state registration, new type identities, English/Spanish localization coverage and world snapshot sizes with the added inhabitants.
- [x] **P7.4** Run the involved GameRules, Demo, Application and Multiplayer tests. Use the hidden-window method for any normal real-game checks and the full window where visual verification requires it, following `CLAUDE.md`. Observe its timeouts and run limits.
- [x] **P7.5** Verify the visuals and complete gathering/trading/crafting flow in the game, including the forest rivers and city map board. Update `docs/Architecture.md` and any affected controls documentation and record the final verification results in this plan.

Existing map generation, crafting, trader, content state, localization and targeting tests provide useful places for focused additions. Run the involved tests at the end of each phase and leave the full-suite regression run to the user, as specified in `CLAUDE.md`.

## 9. Decisions from the design discussion

These retain the original question numbers for reference. The approved rules supersede the initial draft proposals.

| # | Topic | Decision |
| --- | --- | --- |
| 1 | Gathering reach | All gathering actions require orthogonal adjacency. Use [H] as the proposed gathering key. |
| 2 | Tool selection | Automatically choose the best usable tool using the priorities in section 3.3. |
| 3 | Slashing weapons | Every axe, sword and dagger can cut trees. Axes have the dedicated-tool wear and quality advantage. |
| 4 | Quality | Use the original approved formula and woodcutting ranges. Include a proposed intermediate bonus for bronze. |
| 5 | Tool variants and condition | Approved tool variants and condition costs. Broken tools remain in inventory. Implement repairing later. |
| 6 | Minerals and ingots | Copper, tin, coal and iron are the initial natural minerals. Craft bronze from one copper and one tin, iron from two iron ores (confirmed), and steel from two iron ingots and two coal. Bronze becomes an equipment material alongside the existing materials. Copper, tin and coal are raw crafting resources. |
| 7 | Fish | Small and Big Fish are edible raw food ingredients. Add Cooked Fish and cooking. Fish dishes come later. |
| 8 | World resources | The proposed node densities are approved. Remove naturally spawned loose logs and ingots. All natural wood/mineral resources come from nodes. |
| 9 | Rivers | 40% per forest, with a 70/25/5 distribution of one/two/three rivers on river-bearing regular forests. Bridges and interior-only geometry approved. |
| 10 | Replenishment | Depleted resource nodes remain gone. Implement respawning later. |
| 11 | Node behavior | Resource nodes are unattackable and cannot be destroyed by damage or ordinary combat. Gathering is the depletion mechanism. |
| 12 | Traders and starting equipment | Make tools available at character creation. Bob sells tools, wood, raw minerals, ingots and torches. Trader restocking is deferred. |
| 13 | Time and progression | One turn per successful gather. Implement gathering skills later. |
| 14 | Saves | Start new worlds for this feature. Previous saves require no compatibility work. |

## 10. Implementation defaults

The user confirmed the iron recipe and authorized implementation. The remaining tuning choices are documented so they can be adjusted if desired.

| # | Detail | Default |
| --- | --- | --- |
| 1 | Gather key | [H]. |
| 2 | Bronze balance | Equipment material multiplier 0.75 and gathering quality bonus 5, between wood and iron. Dedicated tools keep the approved material variants. |
| 3 | Vein proportions | 25% copper, 25% tin, 35% iron and 15% coal within the approved total density. |
| 4 | Ingot recipes | Known from the start, Ingot category, Anvil and Fire sources, and normal crafting condition/quality rules. |
| 5 | Cooked Fish | One fish of either size creates one Cooked Fish at a fire, with the recipe known from the start. Standard food traders and character creation stock include the new food items through their existing food pools. |
| 6 | Shop stock | Quantities in section 6, guaranteed usable tool types and finite inventory/gold. Bob also buys the listed stock categories. |

## 11. Implementation notes and verification

1. Forest generation validates each river layout before committing it, including on 20×20 maps. It reconnects any protected bank or open border by clearing only the obstructing vegetation and boulders along a path. If a forest has no suitable interior exit beside a wall or tree, the entrance can use an open clearing with all its neighbors free.
2. The gather event retains the node as well as its position. Its presenter removes depleted nodes from the map screen's mirror for every player, including when someone else did the gathering.
3. Bob occupies (15, 27), between the existing counters. The shop shares the normal trade/story conversation pattern. Lindernix's 105 former tree tiles use grass, flowers and hedges, and the former rental premise is marker 12 on the board. The Ogmo tile atlas and its embedded copy now show dense underbrush in the former tree tile slot.
4. The initial bronze multiplier and gathering bonus are 0.75 and 5. The raw mineral weights and recipe defaults in section 10 are implemented. The dedicated tool variants, starter quality and agreed wear costs are implemented.
5. All identified implementation tasks have been checked. The solution builds. Focused tests passed in the four relevant projects (302 GameRules, 1166 Demo, 355 Application and 27 Multiplayer). The Demo count includes the generated-map and world-state checks. Multiplayer checks include the eight-player compressed snapshot, depleted nodes, a stolen selected tool in both time modes, and the changed shop stock after a save/load. A follow-up run of the 104 affected Demo gathering/trader tests passed after the final stock rule adjustment.
6. The actual game was run with its window hidden through the application entry point. Real rendering was checked from screenshots of the forest river and its bridge, fishing, mineral veins, woodcutting, node removal, the city board and Bob's trade screen. The game obtained all three gathered resource types, bought mineral ingredients from Bob, and crafted bronze, iron, steel and cooked fish using the existing blacksmith's stations. The first visual run exposed a mirrored-map removal issue and a test-driver map-loading issue, which were corrected before successful follow-up checks.
7. The full-suite regression run is reserved for the user according to CLAUDE.md. Repairing, gathering skill progression, node respawning, trader restocking, additional fish dishes and pre-gathering save compatibility are deferred as agreed.
