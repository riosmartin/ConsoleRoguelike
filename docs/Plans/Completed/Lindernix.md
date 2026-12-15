# Plan – Lindernix, the city and its traders

**Status: finished.** Every stage in [§13](#13-implementation-and-tests) is implemented, reviewed and tested. The result is described in [Architecture.md](../../Architecture.md), and the Spanish words are in the [glossary](../../Localization/Glossary.md).

The decisions are in [§14](#14-decisions-made), by the number of their question. A later decision replaces an earlier one where it says so, and the sections always have the current one. "Today" in this plan is how the game was before implementing it.

Code paths are relative to `src/`. See [Architecture.md](../../Architecture.md) for the existing systems.

## 1. Summary

| # | Feature | Status | Section |
|---|---|---|---|
| 1 | Walled city with the castle, river, park, houses and farm | Done | §2, §3 |
| 2 | Five traders, with stock drawn from every item of their kind | Done | §4, §5 |
| 3 | Tougher traders, with capacity for all their items | Done | §5 |
| 4 | Food in four categories: ingredients, basic, dishes and drinks | Done | §4, §6 |
| 5 | Traders only buy what they trade | Done | §7 |
| 6 | Guards that spawn outdoors, patrol, hold posts and hunt hostile players | Done | §8 |
| 7 | Persistent crime | Done | §8 |
| 8 | Citizens walking around the park and the city | Done | §9 |
| 9 | Inn, with Marla | Done | §10 |
| 10 | Bank with the party's shared stash, with Aldric | Done | §10 |
| 11 | Map board in the plaza | Done | §10 |
| 12 | Town crier, with sparse announcements | Done | §10 |
| 13 | Animated water | Done | §3 |
| 14 | Trade stand code deleted | Done | §5 |
| 15 | [E] and [Shift+E] to choose the slot, and two-handed weapons | Done | §6 |
| 16 | Bartering in both buying and selling | Done | §7 |
| 17 | Turns without a fixed limit | Done | §13 |
| 18 | Items that are gone can't be used again | Done | §12 |

## 2. The map

The approved layout, with what the new features add on top of it, is the level of the game: `ConsoleRoguelike.Demo/Files/Ogmo/Levels/Lindernix.json`. Walls, streets, water and buildings are as approved.

### Places

| # | Place | Position | Steps from the start | Notes |
|---|---|---|---|---|
| 1 | Rickard's armory | 48, 42 | 47 | |
| 2 | Ilvana's apothecary | 48, 27 | 46 | |
| 3 | Arbolo's emporium | 79, 27 | 83 | |
| 4 | Crystalys' pantry | 80, 42 | 85 | |
| 5 | Voldo's jewellery | 104, 27 | 108 | |
| 6 | Castle entrance | 63, 8 | 81 | Arrival at 63, 9 |
| 7 | Inn, in premises 11 | 105, 42 (Marla) | | Tables, hearth, beds, barrels |
| 8 | Bank, in premises 9 | 79, 54 (Aldric) | | Safe at 74, 56, vault at 84, 56 |
| 9 | Map board | 63, 28 | | In the central plaza, north of the fountain, facing the castle's bridge |
| 10 | Town crier | 63, 38 | | In the central plaza, south of the fountain |
| 11 | Premises 6, 7, 8 and 10 | | | Still for rent |

The hero starts at 8, 34, inside the west gate.

### Guard posts

| # | Post | Positions |
|---|---|---|
| 1 | West gate | 6, 32 and 6, 36 |
| 2 | East gate | 119, 32 and 119, 36 |
| 3 | North gate | 89, 6 and 94, 6 |
| 4 | South gate | 60, 57 and 67, 57 |
| 5 | Drawbridge | 61, 21 and 66, 21 |

### Signposts

| # | Position | `SignpostMessage` | Text in §11 |
|---|---|---|---|
| 1 | 50, 36 | `RickardsArmory` | 9 |
| 2 | 50, 32 | `IlvanasApothecary` | 10 |
| 3 | 77, 32 | `ArbolosEmporium` | 11 |
| 4 | 77, 36 | `CrystalysPantry` | 12 |
| 5 | 106, 32 | `VoldosJewellery` | 13 |
| 6 | 103, 36 | `LindernixInn` (`PremisesForRent` until stage 4) | 17 |
| 7 | 17, 32 | `PremisesForRent` | 14 |
| 8 | 17, 36 | `PremisesForRent` | 14 |
| 9 | 50, 49 | `PremisesForRent` | 14 |
| 10 | 77, 49 | `BankOfLindernix` (`PremisesForRent` until stage 4) | 18 |
| 11 | 106, 49 | `PremisesForRent` | 14 |
| 12 | 60, 24 | `LindernixCastle` | 15 |
| 13 | 8, 32 | `WelcomeToLindernix` | 16 |

### Furniture added to the approved layout

These change the approved layout, the rest of the tiles are as in it.

| # | Where | Tile | Positions | Stage |
|---|---|---|---|---|
| 1 | Inn | `Table` | 99, 39; 100, 39; 110, 39; 111, 39 | 4 |
| 2 | Inn | `Bed` | 114, 43; 114, 44; 112, 44 | 4 |
| 3 | Inn | `Hearth` | 97, 38 | 4 |
| 4 | Inn | `Barrel` | 102, 44; 103, 44 | 4 |
| 5 | Bank | `Banner` | 75, 51; 84, 51 | 4 |
| 6 | Bank | `Safe` | 74, 56 | 4 |

### How the entities are placed

| # | Entity | Placed by | Notes |
|---|---|---|---|
| 1 | Traders, crier | `Humanoid` entities of the level | Rickard keeps the id `4aeaf7a4-3399-4762-bb89-84d878259039`. Marla, Aldric and Tobias arrive in stage 4 |
| 2 | Signposts | `Signpost` entities of the level | |
| 3 | Map board, bank vault | New `MapBoard` and `BankVault` entities of the level and of `MapLoader` | They stand on walkable tiles |
| 4 | Guards at posts | `MapPopulator`, at the positions above | Random male names |
| 5 | Patrolling guards | `MapPopulator`, on random outdoor tiles | `StonePath`, `SlightRoad2`, `DirtRoad`, `GrassFloor` and `Bridge`, with its current distances to arrivals |
| 6 | Citizens | `MapPopulator`, in the houses | Each one saves its house as its home |

### Houses and destinations of the walks

| # | Place | Position | Used by |
|---|---|---|---|
| 1 | House 1 | inside 10–14, 7–10, door at 12, 11 | Citizens |
| 2 | House 2 | inside 18–23, 8–10, door at 20, 11 | Citizens |
| 3 | House 3 | inside 10–14, 17–19, door at 12, 16 | Citizens |
| 4 | House 4 | inside 18–23, 17–21, door at 20, 16 | Citizens |
| 5 | Residential street | 20, 13 | Patrols, citizens |
| 6 | Plaza | 64, 29 | Patrols, citizens |
| 7 | Park | 106, 9 | Patrols, citizens |
| 8 | South street | 60, 47 | Patrols, citizens |
| 9 | West gate | 9, 34 | Patrols |
| 10 | East gate | 117, 34 | Patrols |
| 11 | North gate | 91, 7 | Patrols |
| 12 | South gate | 63, 56 | Patrols |
| 13 | Castle courtyard | 63, 17 | Patrols |

A patrol walks to a random destination of the list, waits a little and chooses another.

### Rules the layout follows

Checked by script, with the additions too:

1. Every walkable tile can be reached from the start, with traders, signposts, the board, the crier and the guards at their posts counted as obstacles.
2. Every trader is enclosed in its own building and can be talked to from the front of its counter.
3. None of those obstacles is next to a door.
4. Every border tile that isn't a corner leads to a forest, except the 8 river tiles.

## 3. Tiles

### Changes to existing tiles

| # | Tile | Today | Change |
|---|---|---|---|
| 1 | `GrassFloor` | Not walkable | **Walkable.** It is the city's grass, so there is no `Lawn` tile. It takes the look of the approved map: glyph 292; 48, 135, 42 |
| 2 | `Water` | Walkable | Not walkable, still see-through, animated |
| 3 | `WoodenWall` | Walkable, without identity | Not walkable, with an identity. It already blocks vision |
| 4 | `WoodenDoor` | Without identity | Identity. This closes the open item in Architecture.md §9.4 |

Two tests (`AttackBehaviorTests`, `BanditTests`) use grass as an obstacle that can be seen over. With `Water` in its place they pass.

### New tiles

There are 31. Their values follow the rows of the Ogmo tileset, so no existing value changes.

| # | Tile | Value | Text | Glyph | Colour | Walkable | Blocks vision | English | Spanish |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `BrickWall` | 19 | `%` | 219 | 140, 68, 48 | no | yes | Brick Wall | Pared de ladrillo |
| 2 | `CastleWall` | 20 | `&` | 219 | 150, 152, 168 | no | yes | Castle Wall | Muralla del castillo |
| 3 | `Battlement` | 21 | `M` | 178 | 176, 178, 194 | no | yes | Battlement | Almena |
| 4 | `WoodenFloor` | 80 | `-` | 196 | 74, 50, 30 | yes | no | Wooden Floor | Piso de madera |
| 5 | `Bridge` | 81 | `H` | 240 | 150, 105, 55 | yes | no | Bridge | Puente |
| 6 | `RedFlowers` | 82 | `*` | 42 | 225, 80, 120 | yes | no | Flowers | Flores |
| 7 | `YellowFlowers` | 83 | `+` | 42 | 225, 200, 70 | yes | no | Flowers | Flores |
| 8 | `Rug` | 84 | `r` | 177 | 105, 30, 45 | yes | no | Rug | Alfombra |
| 9 | `Crops` | 85 | `v` | 231 | 150, 170, 50 | yes | no | Crops | Cultivos |
| 10 | `DirtRoad` | 86 | `,` | 293 | 150, 115, 75 | yes | no | Dirt Road | Camino de tierra |
| 11 | `CobbledFloor` | 87 | `_` | 250 | 125, 125, 135 | yes | no | Cobbled Floor | Piso empedrado |
| 12 | `Hedge` | 96 | `h` | 177 | 35, 160, 60 | no | no | Hedge | Cerco vivo |
| 13 | `LampPost` | 97 | `i` | 15 | 255, 215, 100 | no | no | Lamp Post | Farol |
| 14 | `Counter` | 98 | `=` | 205 | 190, 130, 65 | no | no | Counter | Mostrador |
| 15 | `Table` | 99 | `t` | 289 | 160, 110, 60 | no | no | Table | Mesa |
| 16 | `Barrel` | 100 | `o` | 9 | 160, 110, 60 | no | no | Barrel | Barril |
| 17 | `Bed` | 101 | `b` | 22 | 170, 60, 70 | no | no | Bed | Cama |
| 18 | `Anvil` | 102 | `A` | 194 | 175, 175, 185 | no | no | Anvil | Yunque |
| 19 | `Hearth` | 103 | `f` | 275 | 255, 120, 30 | no | no | Hearth | Hogar |
| 20 | `Cauldron` | 104 | `u` | 233 | 100, 225, 130 | no | no | Cauldron | Caldero |
| 21 | `Statue` | 105 | `S` | 234 | 200, 205, 215 | no | no | Statue | Estatua |
| 22 | `Banner` | 106 | `B` | 20 | 200, 45, 55 | no | no | Banner | Estandarte |
| 23 | `WeaponDisplay` | 107 | `/` | 261 | 180, 190, 205 | no | no | Weapon Display | Exhibidor de armas |
| 24 | `ArmorDisplay` | 108 | `a` | 284 | 180, 190, 205 | no | no | Armor Display | Exhibidor de armaduras |
| 25 | `PotionShelf` | 109 | `p` | 257 | 120, 210, 160 | no | no | Potion Shelf | Estante de pociones |
| 26 | `WandDisplay` | 110 | `w` | 265 | 175, 120, 255 | no | no | Wand Display | Exhibidor de varitas |
| 27 | `ScrollShelf` | 111 | `s` | 256 | 215, 195, 150 | no | no | Scroll Shelf | Estante de pergaminos |
| 28 | `FoodDisplay` | 112 | `d` | 258 | 230, 120, 70 | no | no | Food Display | Exhibidor de comida |
| 29 | `JewelDisplay` | 113 | `j` | 268 | 255, 220, 120 | no | no | Jewel Display | Exhibidor de joyas |
| 30 | `Crystal` | 114 | `c` | 4 | 100, 220, 255 | no | no | Crystal | Cristal |
| 31 | `Safe` | 115 | `$` | 281 | 255, 210, 80 | no | no | Safe | Caja fuerte |

Each needs its identity, its name in both languages and the glossary, and its cell in `MapTiles.png` and in the copy embedded in `ConsoleRoguelike.ogmo`.

### Legend of the existing tiles and the entities

The approved layout was written as text with these characters and the ones of the new tiles, without the additions of §2.

| # | Text | Meaning |
|---|---|---|
| 1 | `.` | `GrassFloor` |
| 2 | `:` | `StonePath` |
| 3 | `~` | `Water` |
| 4 | `;` | `SlightRoad2` |
| 5 | `x` | `TiledFloor` |
| 6 | `D` | `Door` |
| 7 | `#` | `StoneWall` |
| 8 | `W` | `WoodenWall` (new identity: glyph 219, colour 125, 82, 40, "Pared de madera") |
| 9 | `n` | `WoodenDoor` (new identity: glyph 295, colour 170, 120, 50, "Puerta de madera") |
| 10 | `T` | `Tree` |
| 11 | `^` | `Boulder` |
| 12 | `>` | `CastleEntrance` |
| 13 | `1` | Rickard, on the floor of the shop |
| 14 | `2` | Ilvana, on the floor of the shop |
| 15 | `3` | Arbolo, on the floor of the shop |
| 16 | `4` | Crystalys, on the floor of the shop |
| 17 | `5` | Voldo, on the floor of the shop |
| 18 | `!` | Signpost |
| 19 | `@` | The hero's start |

### Animated water

Three frames, 400 ms each.

1. `TileIdentity` gets an optional list of frames. Only `Water` uses it for now.
2. Two new glyphs, 302 and 303, are the current wave (290) shifted 3 and 6 pixels to the right, wrapping around. **They are the last free places in the font.**
3. `MapScreen` changes the frame on a timer and redraws only those tiles. Only water in sight moves, and explored water stays still.
4. It is only presentation: turns, saves and multiplayer are unaffected.

## 4. Stock generation

### The rule

The two items that a trader is asked to have by name are Arbolo's Inert Wands and the Empty Flasks that Ilvana buys. Apart from them:

**Every pool is found by kind among all the item types of the game (`world.Properties.ItemTypes`) when the stock is created. No trader has a list of item types, and no pool excludes an item by name.** A new potion, weapon, armor, wand, scroll, food, dish, drink, berry or jewel enters its trader's stock without touching the trader. The same goes for enchantments, which are found by rarity and by what they can be applied to.

| # | Pool | A type is in it if | Today |
|---|---|---|---|
| 1 | Weapons | It is a `MeleeWeapon` or a `RangedWeapon` | 38 types |
| 2 | Armor | It is an `Armor` that isn't jewelry | 10 types |
| 3 | Potions | It derives from `BasePotion` | 5 |
| 4 | Berries | It is a `Berry`, a new interface for `BaseBerry` and `PurpleBerry`, which doesn't derive from it | 5 |
| 5 | Wands | It derives from `BaseMagicWand`, which `InertWand` doesn't | 1 |
| 6 | Scrolls | It derives from the new `BaseScroll` | 1 |
| 7 | Food ingredients | It is a `FoodIngredient`, a new interface for `BaseFoodIngredient` and, through `Berry`, the berries | Apple, Raw Meat, the six vegetables and the five berries: 13 types |
| 8 | Basic food | It derives from the new `BaseFoodBasic` | Bread, Cheese, Cooked Meat |
| 9 | Dishes | It derives from the new `BaseDish` | Meat Stew |
| 10 | Drinks | It derives from the new `BaseDrink` | Beer |
| 11 | Jewelry | It derives from `BaseJewelry` | 2 |

A test keeps each food category and its class or interface in agreement.

The odds of materials and fabrics are weighted tables, so they can't find new values by themselves. A test fails if a `Material` or a `Fabric` is missing from a trader's table.

### Stock of each trader

| # | Trader | Stock | Gold |
|---|---|---|---|
| 1 | Rickard | 8–12 plain weapons, 8–12 plain armors, 2–4 Uncommon weapons or armors, and a 50% chance of 1 Rare one | 1,500 |
| 2 | Ilvana | 15 potions and 10 berries | 600 |
| 3 | Arbolo | 5 wands, 1–2 Inert Wands, 5 scrolls | 1,000 |
| 4 | Crystalys | 30–45 food ingredients in total, berries mixed among them. Every type is as likely, so about 38% are berries. No basic food, dishes or drinks | 300 |
| 5 | Voldo | 10 pieces of jewelry, not enchanted | 1,500 |
| 6 | Marla | 10–15 drinks, 5–10 dishes and 10–15 basic foods | 500 |

Every draw is independent, so types can repeat. There is no restocking for now.

| # | Property | Values |
|---|---|---|
| 1 | Condition | 60–100 |
| 2 | Quality | 20–80 |
| 3 | Material (Rickard, Voldo) | 60% wood, 37.5% iron, 2.5% steel |
| 4 | Fabric (Rickard's light armor) | 60% cloth, 37.5% leather, 2.5% hard leather |

### How it is built

1. The stock is in the trader's inventory, bought by talking.
2. `HumanoidBlueprint` gets an optional list of stock executors, whose items are never equipped.
3. `BlueprintExecutor(blueprint, chance, min, max)` gives the counts.
4. A new `PoolItemBlueprint` picks a type from a pool and creates it with its material or fabric, if it has one.
5. The Rare item is only drawn from types that accept a Rare enchantment, because `GetRandomApplicableEnchantment` falls back to Uncommon. Today that is always armor, and it will include weapons as soon as a Rare weapon enchantment exists.

## 5. Traders

| # | Name | Class | Gender | English | Spanish | With the article | Colour |
|---|---|---|---|---|---|---|---|
| 1 | Rickard | `Blacksmith` (existing) | Male | Blacksmith | Herrero | el Herrero | 255, 85, 255 |
| 2 | Ilvana | `Alchemist` | Female | Alchemist | Alquimista | la Alquimista | 90, 255, 150 |
| 3 | Arbolo | `MagicMerchant` | Male | Magic Merchant | Comerciante de magia | el Comerciante de magia | 175, 115, 255 |
| 4 | Crystalys | `FoodVendor` | Female | Food Vendor | Comerciante de comida | la Comerciante de comida | 255, 165, 60 |
| 5 | Voldo | `Jeweller` | Male | Jeweller | **Joyero** | el Joyero | 255, 235, 90 |
| 6 | Marla | `Innkeeper` | Female | Innkeeper | Posadera | la Posadera | 255, 120, 120 |
| 7 | Aldric | `Banker` | Male | Banker | Banquero | el Banquero | 120, 160, 255 |

All have the Citizen faction, never leave their place and hit back. Each has a blueprint, an identity (glyph 288) and a conversation:

| # | Who | Choices of the first page |
|---|---|---|
| 1 | Rickard, Ilvana, Arbolo, Crystalys, Voldo | Trade, story, Bye |
| 2 | Marla | Trade, rest, story, Bye |
| 3 | Aldric | Stash, story, Bye |
| 4 | Tobias | §10 |

Every story choice is a class of its own with the existing text "Tell me your story" / "Contame tu historia".

### Toughness

"200% tougher" is three times as tough as today's Rickard, measured over 5,000 generated Rickards:

| # | Trader | HP | Average physical resistance | Physical damage to kill | Damage when hitting back |
|---|---|---|---|---|---|
| 1 | Rickard today | 100 | 56.5 | 156 | 45 |
| 2 | Only 300 HP, no personal gear | 300 | 0 | 300 (1.9 times) | 1 |
| 3 | **Chosen: 300 HP, keeping personal gear** | 300 | 56.5 | 470 (3 times) | 45 |

Without personal gear every trader would hit for 1, so each wears a personal set with Rickard's current odds. What a trader wears is never listed for sale or for stealing, and neither are there personal apples.

### Carrying capacity

The `CarryingCapacity` stat exists, but it is 0 for everyone and **nothing checks it**. Rickard's largest possible stock weighs 174, before what players sell him. Traders get a capacity of 10,000, so they are ready for when the limit is enforced.

### Trade stands

Displays are decorative tiles: they hold nothing and can't be robbed or attacked. All the items are in the trader's inventory, and the trade stand code is deleted:

| # | Where | What is removed |
|---|---|---|
| 1 | GameRules | `Trades/TradeStand.cs` |
| 2 | Demo | `Trading/WeaponRack.cs`, the trade stands in `MapLoader`, and the commented `CreateNpcs` of `WorldGenerator` that uses them |
| 3 | Ogmo | The `TradeStand` entity of `ConsoleRoguelike.ogmo`, and the 7 racks with the old level |
| 4 | Application | The two trade stand branches of `WalkCommand`, the `WeaponRack` identity and its texts |
| 5 | Tests | `TradeStandTests`, `WeaponRackTests`, `TestTradeStands`, and the cases that use stands in `CommandsTests`, `TradeActionsTests`, `TileMapTests`, `DemoContentTests`, `DemoContentStateTests` and `MessageTestWorld` |
| 6 | Docs | Their mentions in Architecture.md and Testing.md |

1. It happens in stage 2, with the new map, because the current level can't load without that code.
2. `log-trade-refused` is only used by one of those branches, so the refusal of service (§8) is built in the same stage and takes it over.
3. `WalkCommand` gets branches for the map board and the vault, or bumping into them would attack them.

## 6. Items

### Categories

`ConsumableFood` is removed, and its place in the enum is taken by the four new food categories. `ScrollBlank` goes at the end.

| # | Category | English | Spanish | Glyph | Colour | Items |
|---|---|---|---|---|---|---|
| 1 | `ConsumableFoodIngredient` | Food - Ingredient | Comida - Ingrediente | 258 | 123, 123, 123 | Apple, Raw Meat, the six vegetables, the five berries |
| 2 | `ConsumableFoodBasic` | Food - Basic | Comida - Básica | 258 | 123, 123, 123 | Bread, Cheese, Cooked Meat |
| 3 | `ConsumableDish` | Food - Dish | Comida - Plato | 258 | 123, 123, 123 | Meat Stew |
| 4 | `ConsumableDrink` | Food - Drink | Comida - Bebida | 257 | 123, 123, 123 | Beer |
| 5 | `Rotten` (existing, unused) | Rotten Matter | Restos podridos | 258 | Unchanged | Rotten Matter |
| 6 | `ScrollBlank` | Scroll - Blank | Pergamino - En blanco | 256 | 123, 123, 123 | Blank Scroll |

All grey for now. Until the colours are reviewed, the three solid foods have the same symbol and drinks have the one of potions. The name of the category tells them apart in the details.

### The tiers of food

The more it is prepared, the more it is worth. Values are base values: both food and price grow with condition and quality, as for every item.

| # | Item | Tier | Food | Value | Change |
|---|---|---|---|---|---|
| 1 | Berries | Ingredient | 1, and 3 mana (the Purple Berry restores none) | 5 | None |
| 2 | Apple | Ingredient | 5 | 15 | None |
| 3 | Raw Meat | Ingredient | 5 | 15 | None |
| 4 | Bread | Basic | 8 | 20 | Raised from 15 |
| 5 | Cheese | Basic | 8 | 20 | None |
| 6 | Cooked Meat | Basic | 15 | 30 | None |
| 7 | Beer | Drink | 5 | 20 | Raised from 10 |
| 8 | Meat Stew | Dish | 40 | 60 | None |
| 9 | Carrot | Ingredient | 4 | 10 | New |
| 10 | Potato | Ingredient | 4 | 10 | New |
| 11 | Cabbage | Ingredient | 5 | 12 | New |
| 12 | Tomato | Ingredient | 3 | 10 | New |
| 13 | Onion | Ingredient | 2 | 8 | New |
| 14 | Garlic | Ingredient | 1 | 8 | New |

A test requires the price of every basic food and drink to be higher than that of every ingredient, the price of every dish to be higher than that of every basic food, and dishes to restore the most food.

### New items

| # | Item | Category | Weight | Spanish | Description |
|---|---|---|---|---|---|
| 1 | Blank Scroll (value 20) | `ScrollBlank` | 0.05 | Pergamino en blanco | A scroll without any writing on it / Un pergamino sin nada escrito |
| 2 | Bread | `ConsumableFoodBasic` | 0.2 | Pan | A crusty loaf, baked this morning / Una hogaza crocante, horneada esta mañana |
| 3 | Cheese | `ConsumableFoodBasic` | 0.2 | Queso | A wedge of hard cheese that keeps for weeks / Una porción de queso duro que dura semanas |
| 4 | Cooked Meat | `ConsumableFoodBasic` | 0.15 | Carne cocida | A piece of meat roasted over the fire / Un trozo de carne asado al fuego |
| 5 | Beer | `ConsumableDrink` | 0.3 | Cerveza | A foamy mug of local beer / Una jarra espumosa de cerveza local |
| 6 | Meat Stew | `ConsumableDish` | 0.5 | Guiso de carne | A hot stew of meat and vegetables / Un guiso caliente de carne y verduras |
| 7 | Carrot | `ConsumableFoodIngredient` | 0.1 | Zanahoria (feminine, plural "Zanahorias") | A crunchy orange root, still with some soil on it / Una raíz naranja y crocante, todavía con algo de tierra |
| 8 | Potato | `ConsumableFoodIngredient` | 0.15 | Papa (feminine, plural "Papas") | A humble tuber that fills the belly / Un humilde tubérculo que llena la panza |
| 9 | Cabbage | `ConsumableFoodIngredient` | 0.5 | Repollo (masculine, plural "Repollos") | A big head of tightly packed green leaves / Una cabeza grande de hojas verdes y apretadas |
| 10 | Tomato | `ConsumableFoodIngredient` | 0.1 | Tomate (masculine, plural "Tomates") | A ripe and juicy red tomato / Un tomate rojo, maduro y jugoso |
| 11 | Onion | `ConsumableFoodIngredient` | 0.1 | Cebolla (feminine, plural "Cebollas") | It makes any cook cry, and any dish better / Hace llorar a quien cocina y mejora cualquier plato |
| 12 | Garlic | `ConsumableFoodIngredient` | 0.05 | Ajo (masculine, plural "Ajos") | A pungent bulb, said to keep evil things away / Un bulbo picante que, según dicen, aleja a los malos espíritus |

1. The Blank Scroll does nothing.
2. Beer and Meat Stew only restore food. Dishes will add buffs later: `Buff` is an empty class today, so that needs a buff system.
3. `BaseFood` receives its category, and Rotten Matter passes `Rotten`. `BaseFoodIngredient`, `BaseFoodBasic`, `BaseDish` and `BaseDrink` derive from it and set it. `BaseBerry` and `PurpleBerry` change theirs.
4. Cooking doesn't exist yet, so nothing turns ingredients into other food for now.
5. Drinking has its own log text ("You drank", "Tomaste"), as the food one says "ate".

### What uses the categories

| # | User | Today | Change |
|---|---|---|---|
| 1 | Rotting Feast | Accepts `ConsumableFood`, Rotten Matter included | Accepts ingredients, basic food and dishes. Not drinks, and not rotten food |
| 2 | Character creation shop | 5 of every `BaseFood`, Rotten Matter included | 2–4 of each ingredient (berries included) and basic food, drawn with the draft's seed so the server and the client agree: 16 types, 32–64 units. No dishes, drinks or rotten food. Weapons, armor, potions and wands stay, and a wooden Ring (175 gold) and Necklace (262) are added, which can also be among the enchanted offers, as the shop must offer a wide array of items |
| 3 | Identities, texts, glossary | `ConsumableFood` | The new categories |
| 4 | Tests | `BaseBerryTests`, `BaseFoodTests`, `StarterCharactersTests` | The new categories and counts |

### Jewelry in the creation shop

`BaseJewelry` rolls its magical or phantasmal resistance with the global `Rng` when it is created: 104 of 200 pairs of identical rings differed. The server rebuilds each shop from its seed, so players would receive a different ring from the one they bought. `StarterCharacters` therefore sets the resistance from the draft's seeded `Random`, and a test compares two drafts of the same seed.

### Choosing the slot

| # | The item | [E] | [Shift+E] |
|---|---|---|---|
| 1 | Has one slot and isn't two-handed (armor, necklace, Hand Crossbow) | Equips or unequips, as today | Nothing, and isn't shown |
| 2 | Is two-handed | Equips in both hands, or unequips | Nothing, and isn't shown |
| 3 | Has two slots and isn't equipped | Equips in the first: main hand or left finger | Equips in the second: off hand or right finger |
| 4 | Is in its first slot | Unequips | Moves it to the second, for 50 SP |
| 5 | Is in its second slot | Moves it to the first, for 50 SP | Unequips |

1. Equipping or moving to an occupied slot unequips what was there.
2. The details show both keys with the slot of each, in both languages: "[Shift+E] Equip: Off Hand", "[Shift+E] Equipar: Mano secundaria".
3. Either Shift key works. It is read from the screen's `Keyboard`, as in character creation, so it can be tested headless.
4. `EquipItem` moves an item that is already equipped, so it is never in two slots.
5. A stack of several items is expanded to choose one, as today.

### Two-handed weapons

There are 18 (decisions 94 and 98):

| # | Kind | Two-handed | One-handed |
|---|---|---|---|
| 1 | Great weapons | Claymore, Great Sword, Great Hammer, Great Flail, Labrys, Lochaber Axe | |
| 2 | Bows | All 5: Short, Long, Recurve, Compound, Crab | |
| 3 | Crossbows | Arbalest, Lever, Light, Windlass | Hand Crossbow, only in the main hand |
| 4 | Staves | All 3: Quarterstaff, Gnarled, Great | |
| 5 | Other melee weapons | | All, in either hand |

`BaseBow`, `BaseCrossbow` and `BaseStaff` are two-handed unless the weapon says otherwise, so new ones are too.


| # | When | What happens |
|---|---|---|
| 1 | Equipping a two-handed weapon | Both hands are unequipped, and the weapon occupies both |
| 2 | Equipping a one-handed weapon in either hand, or anything in the off hand, while holding one | The two-handed weapon is unequipped, freeing the other hand |
| 3 | Unequipping, selling, dropping, depositing or having one stolen | Both hands are free |

1. `Equipment` gets `IsTwoHanded`. The weapon is stored only in the main hand and blocks the off hand. Storing it in both would attack twice and apply its mutators twice.
2. `HumanoidBlueprint` treats the blocked hand as taken. Otherwise the next weapon of an NPC would go to the off hand and unequip its two-handed one.
3. The details say "Two-handed" / "A dos manos", and the key "[E] Equip: Both hands" / "[E] Equipar: Ambas manos".

I measured dual wielding for every melee weapon. Damage over time is the same with one or two, as each adds its SP cost. With the six great weapons two-handed, the burst of the first turn only grows for three light weapons, by a third: Cinquedea (81 to 108), Main Gauche (90 to 120) and Short Sword (111 to 148). Without it, the great weapons would have doubled theirs, up to 338.

## 7. Trading

### Traders only buy what they trade

| # | Trader | Buys |
|---|---|---|
| 1 | Rickard | Weapons and armor |
| 2 | Ilvana | Potions, berries, Empty Flasks |
| 3 | Arbolo | Wands, Inert Wands, scrolls |
| 4 | Crystalys | Food ingredients and berries |
| 5 | Voldo | Jewelry |
| 6 | Marla | Dishes, drinks and basic food |
| 7 | Aldric | Nothing |

What a trader doesn't buy is hidden in the sell screen. Nobody buys Rotten Matter.

It uses the pools of §4, so new items are accepted too. `Trader` gets `Buys(item)` and the sell screen applies it. The action doesn't validate it, as only a modified client could send something else (decision 96).

### Prices by material and fabric

Better materials and fabrics are always more valuable: wood or cloth ×0.5, iron or leather ×1, steel or hard leather ×1.5.

| # | Family | Today | Change |
|---|---|---|---|
| 1 | Melee weapons | None of the 28 scale (Broad Sword 121 / 121 / 121) | Apply the multiplier in the constructor, as armor does |
| 2 | Ranged weapons | None of the 10 scale (Arbalest 418 / 418 / 418) | The same |
| 3 | Heavy armor | All 5 scale (Gauntlets 49 / 97 / 145) | None |
| 4 | Light armor | All 5 scale (Boots 19 / 37 / 55) | None |
| 5 | Jewelry | Both scale (Necklace 225 / 450 / 675) | None |

`StarterCharacters.CreateItem` corrects weapon prices by itself today. That correction is removed, so it isn't applied twice. A test requires every type to be strictly more valuable with each better material or fabric.

### Bartering

1. **Persuasion only raises the `Bartering` stat**, which its leveling handler already does. Today `BaseHumanoid.Bartering` ignores that stat and returns the skill, so it changes to `GetStat(CharacterStat.Bartering)`. Anything else that raises the stat will then work too.
2. Both prices use the **player's** bartering. The trader's isn't used.

| # | Player's bartering | Buys at | Sells at (today always 50%) |
|---|---|---|---|
| 1 | 0 | 200% of the value | 50% |
| 2 | 40 | 180% | 60% |
| 3 | 100 | 150% | 75% |

**Prices count the bartering only from 0 to 100** (decision 99): below or above, they are those of rows 1 and 3. The stat itself isn't limited. The limit is applied in `CalculateBuyPrice` and `CalculateSellPrice`, which the screens already use, so buying to resell never profits.

## 8. Guards and crime

### Guards

| # | Kind | Count | In peace | When hostile to the players |
|---|---|---|---|---|
| 1 | Patrol | 10 | Spawn outdoors and walk long routes between the gates, plaza, park, houses and streets | Hunt them |
| 2 | Post (`SentryGuard : Guard`, which saves its post) | 10 | Stand at their post, and return to it after chasing a criminal | Leave it and hunt them |
| 3 | Castle dungeon (existing) | 10 | As today | Hunt them |

Today hostile guards only attack who they see. I measured what hunting changes on the new map, with a hero standing still at 60 random places:

| # | Measure | Today | Hunting prototype |
|---|---|---|---|
| 1 | Hero never found in 200 rounds | 17–21 of 60 | 0 of 60 |
| 2 | Found within 30 rounds | 18–20 of 60 | 56 of 60 |
| 3 | Median rounds until the first hit, when found | 38–42 | 16 |

1. Hunting guards always know where the hostile players of their map are. A new `HuntBehavior` goes between attack and roam. It keeps no state, so it works the same after loading a save.
2. Hunting took up to 57 ms a turn (95th percentile) in the prototype, against 2–7 ms. The real one shares one distance map among the guards instead of computing one each.
3. Guards hit for 69 on average and a hero has 100 HP, so **being found usually means dying in two hits**. Failed steals start a hunt too.
4. Guards and bandits get male names, to agree with "el Guardia" and "el Bandido".

### Crime

Personal hostility ends on leaving the map, and the one between factions doesn't:

| # | After attacking Rickard | Right away | After leaving and returning | After saving and loading |
|---|---|---|---|---|
| 1 | The Citizen faction is hostile to players | Yes | Yes | Yes |
| 2 | Guards are hostile | Yes | Yes | Yes, they follow the faction |
| 3 | Rickard is hostile | Yes | **No** | |

So crime already persists for guards, and what is missing is the traders:

1. While the Citizen faction is hostile to the players, every trader, the innkeeper and the banker refuse service, with the existing "doesn't want to trade with you" message. Their screens don't open, and the open ones close in `OnWorldUpdated` when the party becomes wanted, as another player can cause it. The actions don't need to check it.
2. The hostility is permanent for now. Crime will be redesigned in a later stage of the game.
3. Refusing isn't hostility. Making traders hostile would make bumping into them attack them, and make them attack any player next to them.

## 9. Citizens

1. 15 citizens living in the four houses: men (`Citizen`, "el Ciudadano") and women (`FemaleCitizen`, "la Ciudadana"), with names of their gender.
2. They stroll between their house, the park, the plaza and the streets, with pauses. They don't go into shops or stand in doors and gates.
3. They keep fleeing from whoever attacks them.
4. Their home is saved. Their current route isn't, like the rest of the AI's state.

## 10. New places

### Inn

1. Marla's conversation has Trade, Rest, her story and Bye.
2. Rest costs 50 gold per player and restores all HP and mana at once. Food doesn't change and no time passes.
3. It is a new action instead of logic in the conversation choice, because choices don't know which player chose them. It validates the gold, and that there is something to recover.

### Bank

1. The party has one stash of items and gold, without limit or fees, opened by talking to Aldric.
2. The stash is a `BankVault`, an inhabitant that takes the place of the safe at 84, 56, with its look. It can't be attacked or robbed. Being on the map, it is saved and synchronized like any other.
3. New deposit and withdraw actions, and a screen built on `ItemListScreen`, as the trading ones: [B] moves the selected items, [Q] switches between depositing and withdrawing, and [G] asks for an amount of gold in a text field, as naming a save does. `OnWorldUpdated` refreshes it, as other players share the stash.
4. It isn't part of Aldric's inventory, so killing or robbing him doesn't drop or expose it.
5. If Aldric dies, bumping into the vault opens the stash, unless the party is wanted.
6. Like purchases, deposits and withdrawals don't check distances or maps: only a modified client could do it from afar (decision 96).
7. Depositing an equipped item unequips it first.

### Map board

1. An inhabitant like a signpost. Bumping into it opens the city drawn at a reduced size, with the places numbered and a legend in the player's language.
2. It doesn't change the fog of war.

### Town crier

1. Tobias, male: `TownCrier`, "Pregonero", glyph 288 in 190, 255, 60, a Citizen whose post is 63, 38.
2. He covers the seven people who trade or give a service, and the castle. He refuses to talk to wanted players, and the board still works for them.
3. **The dialog can only show 6 choices.** I tested pages with 7 and 9: only 6 are shown. So the topics are grouped, which also leaves room for the future traders:

| # | Page | Choices |
|---|---|---|
| 1 | Home | Equipment and jewels, potions and magic, food and lodging, the bank, the castle, Bye |
| 2 | Equipment and jewels | Rickard, Voldo, Back |
| 3 | Potions and magic | Ilvana, Arbolo, Back |
| 4 | Food and lodging | Crystalys, Marla, Back |
| 5 | Each person of those groups | Back to the group, Back |
| 6 | The bank, the castle | Back |

4. The choices that go back to a group create its page when chosen, because pages that refer to each other in their static lists can't be initialized.
5. A test fails if any page of the game has more than 6 choices.
6. When attacked he runs away like a citizen: 100 HP, the citizens' gear, and the same `FleeBehavior`. He walks back to his post when he isn't hostile to anyone on the map any more, which for a player is after the party has left the map.

#### Announcements

He makes short remarks about the King (unnamed and never seen, until he is designed), the castle, the city and its people (§11, 53–72). They are kept sparse:

| # | Rule | Value |
|---|---|---|
| 1 | Who hears him | Players within 12 tiles, through walls. Only their logs get the line |
| 2 | Minimum wait | 100 rounds between two announcements |
| 3 | Chance | 10% each round after the wait, while someone can hear him |
| 4 | Repetition | Never the same line twice in a row |
| 5 | Silence | While he is fleeing, away from his post, or the party is wanted |
| 6 | The dead | Lines about someone who has died are left out |

In a simulation of a player walking between the places of the city, that gave **a line every 168 rounds**, and every 110 standing next to him. A round is two steps.

How it is built:

1. An `AnnounceBehavior` chooses the line and an `AnnounceAction` raises an event with the crier, the line and who heard it. Its presenter writes to the log only for those players.
2. The lines are an enum with its identities in a new `CrierAnnouncements.json`, as the signposts' messages are.
3. The post, the round of the last announcement and its line are saved, so loading doesn't repeat one.

## 11. Texts

Rickard keeps his conversation. All texts go in both languages, and the new words in the glossary.

| # | Text | English | Spanish |
|---|---|---|---|
| 1 | Ilvana, greeting | Welcome. I have potions for your mana, and berries if your purse is light | Te doy la bienvenida. Tengo pociones para tu maná, y bayas si andás con poco oro |
| 2 | Ilvana, story | I used to gather berries in the forests around Lindernix, until the wolves made me open a shop instead | Antes juntaba bayas en los bosques de Lindernix, hasta que los lobos me convencieron de abrir un negocio |
| 3 | Arbolo, greeting | Careful what you touch. Half of this shop can set you on fire | Cuidado con lo que tocás. La mitad de este negocio te puede prender fuego |
| 4 | Arbolo, story | A blank scroll is the most powerful one: it can still become anything | Un pergamino en blanco es el más poderoso: todavía puede ser cualquier cosa |
| 5 | Crystalys, greeting | Come in! Nobody should enter that dungeon on an empty stomach | ¡Pasá! Nadie debería entrar a esa mazmorra con el estómago vacío |
| 6 | Crystalys, story | I feed the castle guards, so nobody in this city dares to complain about my prices | Les doy de comer a los guardias del castillo, así que nadie se anima a quejarse de mis precios |
| 7 | Voldo, greeting | Look closely. Every piece here will outlive the one who wears it | Mirá bien. Cada pieza va a durar más que quien la lleve puesta |
| 8 | Voldo, story | I made rings for the castle's court. Now I make them for whoever comes back alive from below it | Hacía anillos para la corte del castillo. Ahora los hago para quien vuelva con vida de sus profundidades |
| 9 | Signpost, Rickard | Rickard's Armory - Best armor & weapons in Lindernix! | Armería de Rickard - ¡Las mejores armas y armaduras de Lindernix! |
| 10 | Signpost, Ilvana | Ilvana's Apothecary - Potions and berries | Botica de Ilvana - Pociones y bayas |
| 11 | Signpost, Arbolo | Arbolo's Emporium - Wands and scrolls | Emporio de Arbolo - Varitas y pergaminos |
| 12 | Signpost, Crystalys | Crystalys' Pantry - Food for the road | Despensa de Crystalys - Comida para el camino |
| 13 | Signpost, Voldo | Voldo's Jewellery - Rings and necklaces | Joyería de Voldo - Anillos y collares |
| 14 | Signpost, premises (now 4) | For rent - Ask at the castle | Se alquila - Consultar en el castillo |
| 15 | Signpost, castle | Lindernix Castle - Danger below | Castillo de Lindernix - Peligro bajo tierra |
| 16 | Signpost, west gate | Welcome to Lindernix - Market and castle to the east | Te damos la bienvenida a Lindernix - Mercado y castillo al este |

Approved afterwards:

| # | Text | English | Spanish |
|---|---|---|---|
| 17 | Signpost, inn | The Lindernix Inn - Beds, stew and cold beer | Posada de Lindernix - Camas, guiso y cerveza fría |
| 18 | Signpost, bank | Bank of Lindernix - What you leave is safe | Banco de Lindernix - Lo que dejás está a salvo |
| 19 | Innkeeper, greeting | Sit down by the fire. Do you need a bed, a plate or a mug? | Sentate junto al fuego. ¿Necesitás una cama, un plato o una jarra? |
| 20 | Innkeeper, story | Everyone who goes down to the dungeon sleeps here first. Some of them even come back to pay | Todos los que bajan a la mazmorra duermen acá antes. Algunos hasta vuelven a pagar |
| 21 | Banker, greeting | Your party's belongings are safe with us. Deposit or withdraw? | Las cosas de tu grupo están a salvo con nosotros. ¿Depositar o retirar? |
| 22 | Banker, story | These safes have never been opened by anyone who didn't own what was inside | Nadie abrió jamás estas cajas fuertes sin ser dueño de lo que había adentro |
| 23 | Choice, rest | I need a bed (${ $price }) | Necesito una cama (${ $price }) |
| 24 | Choice, stash | Show me our stash | Mostrame nuestro depósito |
| 25 | Map board, title | Map of Lindernix | Mapa de Lindernix |

### Texts of the town crier

I checked that they fit the dialog with the localization tests in the copy of the repository.

| # | Text | English | Spanish |
|---|---|---|---|
| 26 | Page, home | Hear ye! I know every door in Lindernix. What are you looking for? There is also a map on the north side of the fountain | ¡Atención! Conozco cada puerta de Lindernix. ¿Qué estás buscando? También hay un mapa del lado norte de la fuente |
| 27 | Page, equipment | Steel to keep you alive, or jewels to look good while you try. Who do you want to hear about? | Acero para seguir con vida, o joyas para lucirte en el intento. ¿De quién querés saber? |
| 28 | Page, magic | Potions, wands and scrolls. Handle them with care. Who do you want to hear about? | Pociones, varitas y pergaminos. Manejalos con cuidado. ¿De quién querés saber? |
| 29 | Page, food and lodging | An empty stomach kills as surely as a sword. Who do you want to hear about? | El estómago vacío mata tanto como una espada. ¿De quién querés saber? |
| 30 | Page, Rickard | Rickard is our blacksmith, and he sells weapons and armor of every kind. His armory is just west of the plaza, on the south side of the main avenue | Rickard es nuestro herrero y vende armas y armaduras de todo tipo. Su armería está al oeste de la plaza, del lado sur de la avenida principal |
| 31 | Page, Voldo | Voldo is our jeweller, and he sells rings and necklaces. Follow the main avenue east: his shop is on the north side, past the emporium of Arbolo | Voldo es nuestro joyero y vende anillos y collares. Seguí la avenida hacia el este: su joyería está del lado norte, pasando el emporio de Arbolo |
| 32 | Page, Ilvana | Ilvana is our alchemist, and she sells potions and berries. Her apothecary is just west of the plaza, on the north side of the main avenue | Ilvana es nuestra alquimista y vende pociones y bayas. Su botica está al oeste de la plaza, del lado norte de la avenida principal |
| 33 | Page, Arbolo | Arbolo sells wands and scrolls, and he buys inert wands too. His emporium is just east of the plaza, on the north side of the main avenue | Arbolo vende varitas y pergaminos, y también compra varitas inertes. Su emporio está al este de la plaza, del lado norte de la avenida principal |
| 34 | Page, Crystalys | Crystalys sells fresh ingredients: meat, fruits, vegetables and berries. Her pantry is just east of the plaza, on the south side of the main avenue | Crystalys vende ingredientes frescos: carne, frutas, verduras y bayas. Su despensa está al este de la plaza, del lado sur de la avenida principal |
| 35 | Page, Marla | Marla runs the inn. She serves dishes, drinks, bread, cheese and meat, and rents beds. Follow the main avenue east: it is across from the jewellery | Marla atiende la posada. Sirve platos, bebidas, pan, queso y carne, y alquila camas. Seguí la avenida hacia el este: está frente a la joyería |
| 36 | Page, bank | Aldric runs the bank, and he keeps a stash for your whole party. Take the south road from the plaza: the bank is behind the pantry of Crystalys | Aldric atiende el banco y guarda el depósito de todo tu grupo. Tomá el camino al sur de la plaza: el banco está detrás de la despensa de Crystalys |
| 37 | Page, castle | The castle is north of the plaza, across the drawbridge. The entrance to its dungeon is at the back of the keep, at the end of the red carpet. Go well armed | El castillo está al norte de la plaza, cruzando el puente levadizo. La entrada a su mazmorra está al fondo de la torre, al final de la alfombra roja. Andá con buenas armas |
| 38 | Choice, equipment | Where can I buy equipment or jewels? | ¿Dónde compro equipo o joyas? |
| 39 | Choice, magic | Where can I find potions or magic? | ¿Dónde consigo pociones o magia? |
| 40 | Choice, food and lodging | Where can I eat or sleep? | ¿Dónde puedo comer o dormir? |
| 41 | Choice, bank | Where is the bank? | ¿Dónde está el banco? |
| 42 | Choice, castle | Tell me about the castle | Contame del castillo |
| 43 | Choice, Rickard | Tell me about Rickard, the blacksmith | Contame de Rickard, el herrero |
| 44 | Choice, Voldo | Tell me about Voldo, the jeweller | Contame de Voldo, el joyero |
| 45 | Choice, Ilvana | Tell me about Ilvana, the alchemist | Contame de Ilvana, la alquimista |
| 46 | Choice, Arbolo | Tell me about Arbolo, the magic merchant | Contame de Arbolo, el comerciante de magia |
| 47 | Choice, Crystalys | Tell me about Crystalys, the food vendor | Contame de Crystalys, la comerciante de comida |
| 48 | Choice, Marla | Tell me about Marla, the innkeeper | Contame de Marla, la posadera |
| 49 | Choice, back to equipment | Who else sells equipment or jewels? | ¿Quién más vende equipo o joyas? |
| 50 | Choice, back to magic | Who else sells potions or magic? | ¿Quién más vende pociones o magia? |
| 51 | Choice, back to food and lodging | Who else has food or lodging? | ¿Quién más tiene comida o cama? |
| 52 | Choice, back | Let's talk about something else | Hablemos de otra cosa |

### Announcements of the town crier

The longest is 105 characters in the log, which has room for 151.

| # | About | English | Spanish |
|---|---|---|---|
| 53 | The king | His Majesty the King is not receiving visitors today! | ¡Su Majestad el Rey no recibe visitas hoy! |
| 54 | The king | Long live the King, and may his walls stand forever! | ¡Larga vida al Rey, y que sus murallas resistan por siempre! |
| 55 | The king | By order of the King, nobody shall bathe in the moat! | ¡Por orden del Rey, se prohíbe bañarse en el foso! |
| 56 | The king | The King reminds you that thieves answer to his guards! | ¡El Rey recuerda que los ladrones responden ante sus guardias! |
| 57 | The castle | The castle takes no responsibility for those lost in its dungeon! | ¡El castillo no se responsabiliza por quienes se pierdan en su mazmorra! |
| 58 | The castle | The noises under the castle are nothing to worry about! | ¡Los ruidos bajo el castillo no son motivo de preocupación! |
| 59 | The castle | Please wipe your boots before stepping on the red carpet of the keep! | ¡Límpiense las botas antes de pisar la alfombra roja de la torre! |
| 60 | The city | Another fine day in Lindernix, the jewel of these lands! | ¡Otro hermoso día en Lindernix, la joya de estas tierras! |
| 61 | The city | Wolves have been seen in the forests. Travel in company! | ¡Se vieron lobos en los bosques. Viajen en compañía! |
| 62 | The city | Fine premises for rent! Ask at the castle! | ¡Se alquilan locales excelentes! ¡Consulten en el castillo! |
| 63 | The city | Coins thrown into the fountain will not be returned! | ¡No se devuelven las monedas arrojadas a la fuente! |
| 64 | The city | The flowers of the park are to be looked at, not picked! | ¡Las flores del parque se miran y no se arrancan! |
| 65 | Guards | Greet our guards, who never sleep and rarely smile! | ¡Saluden a nuestros guardias, que nunca duermen y casi nunca sonríen! |
| 66 | Rickard | If you hear hammering at dawn, blame Rickard, not me! | ¡Si escuchan martillazos al amanecer, es culpa de Rickard y no mía! |
| 67 | Ilvana | Ilvana asks that you stop tasting the potions before paying! | ¡Ilvana pide que dejen de probar las pociones antes de pagar! |
| 68 | Arbolo | The smoke at the emporium of Arbolo is perfectly normal! | ¡El humo del emporio de Arbolo es completamente normal! |
| 69 | Crystalys | Fresh vegetables at the pantry of Crystalys! | ¡Verduras frescas en la despensa de Crystalys! |
| 70 | Voldo | Voldo swears that all his rings are free of curses! | ¡Voldo jura que ninguno de sus anillos está maldito! |
| 71 | Marla | Marla has stew on the fire and beer in the barrel! | ¡Marla tiene guiso en el fuego y cerveza en el barril! |
| 72 | Aldric | Aldric has counted every coin in the bank. Twice! | ¡Aldric contó cada moneda del banco. Dos veces! |
| 73 | The line in the log | `{ $character } announces: '{ $announcement }'` | `{ log-the-character } anuncia: '{ $announcement }'` |

### Interface

They follow from the decisions above. I checked that they fit with the localization tests in a copy of the repository.

| # | Key | English | Spanish |
|---|---|---|---|
| 74 | `inhabitant-FemaleCitizen` | `Citizen` | `Ciudadana` (feminine) |
| 75 | `inhabitant-MapBoard` | `Map Board` | `Tablero con mapa` (masculine) |
| 76 | `inhabitant-BankVault` | `Bank Vault` | `Caja fuerte del banco` (feminine) |
| 77 | `ui-equip-in` | `[E] Equip: { $bodyPart }` | `[E] Equipar: { $bodyPart }` |
| 78 | `ui-equip-in-second` | `[Shift+E] Equip: { $bodyPart }` | `[Shift+E] Equipar: { $bodyPart }` |
| 79 | `ui-move-to` | `[E] Move: { $bodyPart }` | `[E] Mover: { $bodyPart }` |
| 80 | `ui-move-to-second` | `[Shift+E] Move: { $bodyPart }` | `[Shift+E] Mover: { $bodyPart }` |
| 81 | `ui-unequip-second` | `[Shift+E] Unequip` | `[Shift+E] Desequipar` |
| 82 | `ui-equip-two-handed` | `[E] Equip: Both hands` | `[E] Equipar: Ambas manos` |
| 83 | `ui-item-two-handed` | `[Two-handed]` | `[A dos manos]` |
| 84 | `ui-map-board-armory` | `Rickard's Armory` | `Armería de Rickard` |
| 85 | `ui-map-board-apothecary` | `Ilvana's Apothecary` | `Botica de Ilvana` |
| 86 | `ui-map-board-emporium` | `Arbolo's Emporium` | `Emporio de Arbolo` |
| 87 | `ui-map-board-pantry` | `Crystalys' Pantry` | `Despensa de Crystalys` |
| 88 | `ui-map-board-jewellery` | `Voldo's Jewellery` | `Joyería de Voldo` |
| 89 | `ui-map-board-inn` | `Inn` | `Posada` |
| 90 | `ui-map-board-bank` | `Bank` | `Banco` |
| 91 | `ui-map-board-castle` | `Castle and dungeon` | `Castillo y mazmorra` |
| 92 | `ui-map-board-crier` | `Town crier` | `Pregonero` |
| 93 | `ui-map-board-park` | `Park` | `Parque` |
| 94 | `ui-map-board-premises` | `For rent` | `Se alquila` |
| 95 | `ui-deposit-title` | `DEPOSIT` | `DEPOSITAR` |
| 96 | `ui-withdraw-title` | `WITHDRAW` | `RETIRAR` |
| 97 | `ui-deposit` | `[B] Deposit` | `[B] Depositar` |
| 98 | `ui-withdraw` | `[B] Withdraw` | `[B] Retirar` |
| 99 | `ui-deposit-gold` | `[G] Deposit gold` | `[G] Depositar oro` |
| 100 | `ui-withdraw-gold` | `[G] Withdraw gold` | `[G] Retirar oro` |
| 101 | `ui-gold-amount` | `Amount of gold` | `Cantidad de oro` |
| 102 | `ui-stash-footer` | `< Your Gold : [c:r f:AnsiYellowBright]${ $heroGold }[c:u] - Stash : [c:r f:AnsiYellowBright]${ $traderGold }[c:u] >` | `< Tu oro : [c:r f:AnsiYellowBright]${ $heroGold }[c:u] - Depósito : [c:r f:AnsiYellowBright]${ $traderGold }[c:u] >` |
| 103 | `log-drink-drunk` | `You drank { log-item-with-article } and restored { $food }{ RESOURCE("Food") }` | `Tomaste { log-item-with-article } y recuperaste { $food }{ RESOURCE("Food") }` |
| 104 | `log-drink-drunk-by-character` | `{ $character } drank { log-item-with-article } and restored { $food }{ RESOURCE("Food") }` | `{ log-the-character } tomó { log-item-with-article } y recuperó { $food }{ RESOURCE("Food") }` |
| 105 | `log-drink-drunk-without-restoration` | `You drank { log-item-with-article }` | `Tomaste { log-item-with-article }` |
| 106 | `log-drink-drunk-by-character-without-restoration` | `{ $character } drank { log-item-with-article }` | `{ log-the-character } tomó { log-item-with-article }` |
| 107 | `log-talk-refused` | `{ $character } doesn't want to talk to you` | `{ log-the-character } no quiere hablar con vos` |
| 108 | `log-rested` | `You rested for ${ $price } and recovered your HP and mana` | `Descansaste por ${ $price } y recuperaste tu HP y tu maná` |
| 109 | `log-rest-not-needed` | `You don't need to rest` | `No necesitás descansar` |
| 110 | `log-item-deposited` | `You deposited { log-item-with-article }` | `Depositaste { log-item-with-article }` |
| 111 | `log-item-withdrawn` | `You withdrew { log-item-with-article }` | `Retiraste { log-item-with-article }` |
| 112 | `log-gold-deposited` | `You deposited ${ $price }` | `Depositaste ${ $price }` |
| 113 | `log-gold-withdrawn` | `You withdrew ${ $price }` | `Retiraste ${ $price }` |

## 12. Problems found

All were reproduced in a copy of the repository, except 7, which follows from the code.

| # | Problem | Resolution |
|---|---|---|
| 1 | Buying an equipped item leaves it equipped on the seller | **Fix** |
| 2 | Purchases have no distance check, and also accept buying from another map | **Not required**: only a modified client can do it |
| 3 | Weapon prices ignore the material | **Fix**, §7 |
| 4 | A failed steal from a trade stand has no consequence | **Solved**: trade stands are deleted |
| 5 | Destroying a trade stand has no consequence | **Solved**: the same |
| 6 | Guards spawn inside buildings | **Fix**: outdoor spawn and patrols, §8 |
| 7 | Killing a trader drops all its stock | **Allowed**, with tougher traders and hunting guards. The stock still drops |
| 8 | Dropping an equipped item leaves it equipped, with its bonuses, while it lies on the floor | **Fix** |
| 9 | Stealing an equipped item leaves it equipped on the victim (93 of 93 successful steals) | **Fix** |
| 10 | `TileMap.FindPath` gives up on long routes: AStarLite stops at 2,000 nodes by default. It found no path in 19 of 800 routes across the city | **Fix**, needed for patrols: raise `SearchLimit`. With it, 0 of 800 fail |
| 11 | `AttackBehavior` searches only 8 tiles around the straight line, which fails in 13% of the routes in the city because of the river and the moat | **Solved** by `HuntBehavior` and by patrols using the whole map |
| 12 | Rotting Feast accepts its own Rotten Matter, so one piece of food heals again and again, limited only by mana and cooldown (8 HP a cast in my test) | **Fix**: the `Rotten` category |
| 13 | [E] always equips in the first slot of an item, so the second ring replaces the first and the right finger can never be used | **Fix**: [E] and [Shift+E], §6 |
| 14 | An item can be equipped in two slots at once | **Fix**: equipping it in the other slot moves it, which [Shift+E] needs |
| 15 | Abilities cast on items check the target only in the UI | **Not required**: only a modified client can do it. Out of date targets are 22 |
| 16 | The dialog hides every choice after the sixth | **Avoided**: the crier's pages never have more, and a test checks it for every page |
| 17 | The fix first proposed for 13 ("first free slot") would have turned swapping weapons into dual wielding | **Solved**: the player chooses the slot |
| 18 | **The game freezes for good.** `GameEngine.Next` stops after 50 turns and `GameServer` calls it once per action, single player included. Through real clients, nobody could act again with 49 NPCs on the map, and with the city's 43 after an SP debt of more than a round | **Fix**: no fixed limit (§13) |
| 19 | Persuasion doesn't affect selling, and prices read the skill instead of the Bartering stat | **Fix**, §7 |
| 20 | Actions accept the same item several times | **Not required**: the UI never repeats items, so only a modified client can do it |
| 21 | Actions accept items the player doesn't own, and looting doesn't check the distance | **Not required** by itself: only a modified client can send those on purpose. The UI sends some by mistake, which is 22 |
| 22 | **The inventory reused items that were gone, with an unmodified client**: one potion could be drunk without end, a dropped sword was equipped from the floor and a stolen item could be used by its victim | **Fixed before stage 1** (decision 97, Architecture.md §9.3) |
| 23 | A conversation stays open when the party changes map and its speaker stays behind | **Fix**: it closes, as the trading screens do |
| 24 | Found in stage 2: border tiles of the river showed the arrow of a way out, though nobody can stand on them | **Fixed** in `TileMap.GetBorderTransition`, as rule 4 of §2 needs |
| 25 | Found in stage 2: in Spanish, the names of Arbolo and Crystalys don't fit in the character panel | **Later**, at another stage (decision 102) |

## 13. Implementation and tests

### Stages

Each stage ends with the game working and the tests passing.

| # | Stage | Content | Status |
|---|---|---|---|
| 1 | Rules and items | The freeze (18) first. Then fixes 1, 3, 8, 9, 10, 12, 13, 14, 19 and 23, bartering with its limits, [E] and [Shift+E], two-handed weapons, food categories, items and vegetables, Rotting Feast, the creation shop with its jewelry, pools, stock executors | **Finished**, approved on 2026-12-15 |
| 2 | City and traders | Tiles, animated water, `Lindernix.json` with the approved layout, `ConsoleRoguelike.ogmo`, hero start, castle exit, the five traders, selling by kind, refusal of service, deleting trade stands. The inn and the bank are still premises for rent. **The new map becomes the default here** | **Finished**, approved on 2026-12-15 |
| 3 | City life and crime | Outdoor spawn, patrols, posts, citizens, hunting, male names for guards and bandits | **Finished**, approved on 2026-12-15 |
| 4 | Services | Inn and bank with their furniture and signposts, map board, town crier and his announcements | **Finished**, approved on 2026-12-15 |
| 5 | Completion | Delete the plan's supporting pictures and layout file, remove their links, and move the plan to `Plans/Completed` | **Finished** on 2026-12-15 |

Item reuse (22) is already fixed. A screen added later that holds items gets a `RefreshItems()` called from `RootScreen.OnWorldUpdated`, as does `InventoryItemTargetScreen` when the first item usable on another exists, since nothing opens it today.

Each stage updates Architecture.md, Testing.md and the glossary, and is checked with every test and the game with the window hidden. Stages 2 and 4 also get a full-window pass for their visuals.

### Turns without a fixed limit

`GameEngine.Next` plays until a player has to choose an action, the map changes or every player is dead.

Just deleting the limit isn't enough: I tried it and two test projects hung forever, in worlds without a player to wait for. So **with no living player on the map, `Next` plays one round and returns**. In the game there always is one while the party is alive.

I tested that in a copy of the repository:

1. Every case that froze gives the turn back, up to 63 NPCs and with SP debts.
2. `Next_NoPlayerToWaitFor_StopsAfterFiftyTurns` becomes a test of one round.
3. `CityDefenseTests.GuardAndBandit_PlayingTheirTurns_FightUntilOneOfThemDies` calls `Next` until one dies.
4. Every other test of the turn loop and of the rest of the game passes.
5. Presenting 5,000 events in one frame works, so long turns aren't a problem for the screens.

### Existing tests that change

With the prototype map and walkable grass, 41 tests fail, in five classes:

| # | Class | Failing | Update |
|---|---|---|---|
| 1 | `TileExtensionsTests` | 28 | The lists of blocking tiles, and grass becomes walkable |
| 2 | `WorldGeneratorTests` | 6 | New positions and contents, river tiles as the exception |
| 3 | `MapLoaderTests` | 5 | The new level |
| 4 | `AttackBehaviorTests` | 1 | `Water` as the obstacle instead of grass |
| 5 | `BanditTests` | 1 | The same |

Bartering also changes three tests of `TradePriceTests` that pin the old sell price, and `BaseHumanoidTests.Bartering_IsThePersuasionSkill`.

`Generate_CreatesTheForestsTheirCavernsAndTheCastle` also changes: the city now has `TiledFloor` too, and when that assertion fails xUnit overflows the stack and aborts the Demo test run. The count above has it corrected. The changes to prices, toughness, food categories and the creation shop, and deleting trade stands (§5), will change more tests, not counted here.

### New tests

1. **Pools**: an item type registered only in the test appears in the stock of its trader, for every pool.
2. Counts, ranges and rarities of every stock, over many repetitions, with none of it equipped.
3. Every material and fabric has odds, and is more valuable than the worse ones, for every type.
4. One regression test for each fix that is left.
5. Traders: HP, capacity, gear never for sale, what each buys, refusing service.
6. Guards: never spawn indoors, return to their post, always find a reachable hostile player, stay within the time of a turn.
7. Citizens never stop in doors, gates or shops.
8. Inn and bank: costs, effects, the stash shared by the party and never dropped or stolen.
9. The whole city survives saving, loading and multiplayer synchronization, posts, homes and stash included.
10. The layout rules of §2.
11. Water animates only in sight and changes nothing in the world.
12. Food: categories, tiers, what Rotting Feast accepts, and the creation shop's 2–4 of each, the same for the same seed.
13. The crier reaches a page for each of the seven people and the castle, and no page of the game has more than 6 choices.
14. The crier flees and returns to his post. His announcements respect every rule of §10, reach only the players in range, and survive saving and loading.
15. Equipping: every row of the [E] and [Shift+E] table, for hands, fingers and items of one slot.
16. The server always gives the turn back to a player: with 60 NPCs, and after actions that leave an SP debt of several rounds. A world without players plays one round per call.
17. The creation shop has the same jewelry, resistance included, for the same seed.
18. Two-handed weapons: every row of their table, and NPCs created with one keep it.
19. Bartering: prices follow the stat, raised by Persuasion or by anything else, in buying and selling, between 0 and 100.
20. The bank screen follows the stash when another player changes it. The other screens with items are already tested.

### Details settled in the audit

These follow from the decisions, so they don't need an answer:

1. Resting with full HP and mana is refused without charging.
2. The bank screen only takes amounts of gold above 0 and no more than there is.
3. Hunting and patrolling guards never stop on a transition, or they would close the castle's entrance.
4. Resting and opening the stash get their branches in `DialogState`, next to Trade.
5. Architecture.md is updated for what these decisions change: the turn loop (§2.2), equipping, bartering and §9.2.
6. Actions aren't validated against modified clients (decision 96), so two earlier decisions are dropped: the bank's map check (61) and the checks of item ability targets (81). For the same reason, selling by kind (46) and refusing service (47) are applied by the screens.
7. The map board's legend, the keys of the bank screen and the texts of §11, 74 onwards are the interface of features already decided.

### Compatibility

1. **There is no compatibility with older saves.** The four save games were sent to the Recycle Bin on 2026-12-15, and the content they used (trade stands, the old map) goes away.
2. Saves made during the stages may not load in the following ones. The game already says that such a save can't be loaded by this version, without crashing.
3. Clients of other builds are already refused by the build fingerprint.

## 14. Decisions made

| # | Subject | Decision |
|---|---|---|
| 1 | Map format | Replace the level, keep the Ogmo format |
| 2 | Water | Not walkable |
| 3 | Fog of war | Unchanged |
| 4 | Stock | In the traders' inventories. Stands are decorative (deleted by 62). Capacity for all their items |
| 5 | Rickard's armor | 8–12 plain armors, as the weapons |
| 6 | Rare item | 50% chance of one |
| 7 | Materials and condition | As recommended, with quality 20–80 |
| 8 | Purple Berry | Included |
| 9 | Crystalys | Apple and Raw Meat, plus 3–5 berries (replaced by 40, 68 and 83) |
| 10 | More food | Bread, Cheese, Cooked Meat, and Raw Meat in the mix |
| 11 | Trader gold | As recommended |
| 12 | Restocking | None, until time is handled |
| 13 | Killing traders | Allowed, about 200% tougher |
| 14 | Purchase bugs | Fix the equipped item. No distance validation |
| 15 | Prices | Better materials and fabrics are more valuable |
| 16 | Genders | Rickard and Arbolo male, Ilvana and Crystalys female |
| 17 | Names and texts | As proposed, with "Joyero" instead of "Orfebre" |
| 18 | Layout | Approved as drawn, with `GrassFloor` instead of a Lawn tile |
| 19 | Map board or crier | Yes |
| 20 | Inn | Yes, selling drinks and dishes. Dish and drink categories (renamed in 40), with Beer (5) and Meat Stew (40) |
| 21 | Bank | Yes, with a shared stash |
| 22 | Scribe | No |
| 23 | Sell only what they trade | Yes |
| 24 | Citizens | Yes |
| 25 | Guard posts | Yes |
| 26 | Animated water | Yes |
| 27 | Persistent crime | Yes |
| 28 | Trade stand fixes | Not needed, stands are decorative |
| 29 | Fishing | Not for now |
| 30 | Traders' toughness | 300 HP, keeping personal gear |
| 31 | Food restored | 5 and 40 are base values |
| 32 | How guards find players | They know where hostile players are |
| 33 | Failed steals | They start a hunt |
| 34 | End of the hostility | None for now. Crime will be improved in a later stage |
| 35 | Voldo | Male |
| 36 | Innkeeper | Marla, female |
| 37 | Banker | Aldric, male |
| 38 | Citizens | 15, men and women with matching names. Male names for guards (and bandits, by 78) |
| 39 | Fabric odds | 60% / 37.5% / 2.5% |
| 40 | Crystalys | She only sells food that isn't a dish, with berries on top (replaced by 68 and 83). New categories `ConsumableFoodIngredient`, `ConsumableFoodBasic` and `ConsumableDish`, and `ConsumableFood` is removed |
| 41 | Food values | As proposed (Bread and Beer changed by 65) |
| 42 | Creation shop | Only ingredients and basic food, 2–4 of each |
| 43 | Rotting Feast | Accepts ingredients, basic food and dishes |
| 44 | Innkeeper's stock | 10–15 drinks, 5–10 dishes, 500 gold (basic food added by 84) |
| 45 | Carrying capacity | 10,000 for traders, not enforced yet |
| 46 | Items a trader doesn't trade | Refused and hidden |
| 47 | Refusing service | Every trader, the innkeeper and the banker |
| 48 | Who hunts | Every guard of the map |
| 49 | Number of guards | 10 at posts and 10 patrolling |
| 50 | Resting | 50 gold per player, all HP and mana, at once |
| 51 | Board or crier | Both: a crier who covers every trader and the castle, and a central board |
| 52 | What the board shows | The whole city, without lifting the fog |
| 53 | Where the bank is | Premises 9 |
| 54 | The stash | Items and gold, without limit or fees |
| 55 | If the banker dies | The stash opens at the safe, unless wanted |
| 56 | Grass | The look of the approved map (option A of the comparison) |
| 57 | Water animation | Three frames, 400 ms |
| 58 | New texts | As written |
| 59 | Additions to the map | Approved as drawn |
| 60 | Equipped items | Fix them all |
| 61 | Bank from afar | **Dropped by decision 96**: only a modified client could do it |
| 62 | Trade stand code | Delete it, and delete the existing save games |
| 63 | Ignore rule | **Done and committed**: `/saves/` and `*.save`. Save games stay ignored and the six source files are in the repository |
| 64 | Rotten Matter | The `Rotten` category |
| 65 | Prices | Bread and Beer at 20 |
| 66 | Berries | Ingredients, also in the creation shop |
| 67 | Drinks category | `ConsumableDrink` |
| 68 | Crystalys | Only food ingredients, with her stock numbers doubled (numbers replaced by 83) |
| 69 | Rest of the creation shop | Stays. It should provide a wide array of items to start with |
| 70 | Vegetables | Carrot, Potato, Cabbage, Tomato, Onion and Garlic |
| 71 | Look of the categories | Grey for now |
| 72 | Town crier | Tobias, male, "Pregonero" |
| 73 | Crier when attacked | Runs away, as a citizen |
| 74 | Crier and wanted players | Refuses to talk |
| 75 | Announcements | Yes, short and sparse: about the city, its people, the king, the castle... |
| 76 | Crier's position | South of the fountain |
| 77 | Crier's texts | As written |
| 78 | Bandits | Male names |
| 79 | Second ring | Fix (by choosing the slot, 82) |
| 80 | One item in two slots | Fix |
| 81 | Targets of item abilities | **Dropped by decision 96**: only a modified client could do it |
| 82 | Slot when equipping | [E] for the left slot and [Shift+E] for the right one, in hands and fingers. Items of one slot only use [E] |
| 83 | Crystalys' stock | 30–45 ingredients in total, berries mixed among them |
| 84 | Basic food | Marla also sells and buys it |
| 85 | Values of the vegetables | As proposed |
| 86 | Jewelry in the creation shop | One Ring and one Necklace, which can also be among the enchanted offers |
| 87 | Crier after running away | Walks back to his post |
| 88 | The king | An unnamed King, never seen |
| 89 | Announcements | 12 tiles, 100 rounds of wait, 10% |
| 90 | New and changed texts | As written |
| 91 | The freeze | Fix it, removing the fixed limit of 50 |
| 92 | Keys and slots | [E] is the main hand and left finger, [Shift+E] the off hand and right finger |
| 93 | The other key on an equipped item | Moves it to that slot, for 50 SP |
| 94 | Great weapons | Two-handed: they occupy both hands, unequip both when equipped, and leave when a one-handed or off hand item is equipped |
| 95 | Bartering | It affects buying and selling. Persuasion only raises Bartering and isn't used directly when trading |
| 96 | Modified clients | Not a concern, as the game is played with friends. Added to CLAUDE.md |
| 97 | Items that are gone | **Done**: fixed in the UI, without validations |
| 98 | Other two-handed weapons | Bows, staves and crossbows, except the Hand Crossbow |
| 99 | Limits of bartering | Prices count it from 0 to 100 |
| 100 | Articles of Raw Meat and Rotten Matter in English ("You ate a Raw Meat") | Not now, they will be handled at another stage |
| 101 | Review of stage 1 | Approved and finished. Go on with stage 2 |
| 102 | Spanish names that don't fit in the character panel | Not now, they will be handled at a later stage |
| 103 | Review of stage 2 | Approved and finished. Go on with stage 3 |
| 104 | Women's names that are also men's | Not a concern, they stay as they are |
| 105 | Review of stage 3 | Approved and finished. Go on with stage 4 |
| 106 | Five texts that §11 didn't have | Approved: `ui-switch-to-withdraw` ("[Q] Withdraw" / "[Q] Retirar"), `ui-switch-to-deposit` ("[Q] Deposit" / "[Q] Depositar"), `ui-gold-confirm` ("[Enter] Confirm" / "[Enter] Confirmar"), `log-items-deposited` and `log-items-withdrawn` ("You deposited 3 items" / "Depositaste 3 objetos", "You withdrew 3 items" / "Retiraste 3 objetos") |
| 107 | Bumping into the vault while Aldric lives, or being wanted | It writes that the vault is in the way, and never attacks |
| 108 | Aldric's gold | None, as the stash's gold is in the vault |
| 109 | Review of stage 4 | Approved and finished. Complete the plan |

Also decided: stock pools always come from the complete lists of items, guards patrol the city, hostile guards hunt the players, save games stay out of the repository, and the plan's supporting files were removed when it was completed.

## 15. Open questions

None. Every question up to 109 is answered in §14.
