# Plan – Crafting

**Status: finished.** Every phase in [§12](#12-phases) is completed and tested, including runs of the real game, and the test suite passed on 2026-12-17. The result is described in [Architecture.md](../../Architecture.md) (§4.10, §5.5, §6.6). Every decision is in [§14](#14-decisions), and what changed while implementing is in [§16](#16-changes-while-implementing).

Paths are relative to `src/`. See [Architecture.md](../../Architecture.md) for the existing systems. References:

| # | Prefix | Meaning |
|---|---|---|
| 1 | F | Something found in the current game ([§2](#2-what-the-game-has-today)) |
| 2 | P | An implementation phase ([§12](#12-phases)) |
| 3 | Q | A question, with its decision ([§14](#14-decisions)) |
| 4 | I | An idea ([§15](#15-ideas)) |
| 5 | A | A detail decided without asking, to veto if it's wrong ([§14](#14-decisions)) |

## 1. Summary

A recipe is a list of requirements, what it costs and what it makes. There are only two kinds of requirement:

| # | Kind | Asks for | Example | Used up |
|---|---|---|---|---|
| 1 | Ingredient | An amount of a type of item, or of any item of a group | 1 Raw Meat, 4 of any vegetable | Yes |
| 2 | Source | A capability, without saying what gives it | Fire, water, anvil | It depends on who gives it |

The second one is the answer to "water source" and "fire source": **recipes ask for a capability, and tiles, items, abilities and things on the map declare which ones they give.** Cooked Meat asks for fire. The hearth, a campfire, a torch and Spark each say that they give fire. A new way of making fire later (a brazier, a lava tile) works with every recipe without changing any of them.

There are three levels of "many ways to craft it":

| # | Level | Example | To add another way |
|---|---|---|---|
| 1 | Many providers of a source | Water from a river, the fountain or a water flask | The new provider declares the source |
| 2 | Groups of ingredients | Any of the six vegetables | The new item implements the group's interface |
| 3 | Many recipes for a product | A wand from an inert wand, or from wood and a crystal | A new recipe |

How it plays:

1. [C] opens the crafting screen, with every recipe by category. [R] hides the unknown ones, and [V] shows only the craftable ones (Q29).
2. The details show what will be made, each requirement with what the character has and which items will be used, and the cost.
3. [F] crafts one and takes the turn. The screen stays open.
4. Recipes are known from the start, through skills, or by reading a recipe item.

## 2. What the game has today

### What can be reused

| # | What exists | How crafting uses it |
|---|---|---|
| 1 | `Hearth`, `Anvil` and `Water` tiles | The first stations, without changing the map |
| 2 | Crafting skill, `CraftingPower` stat, and comments saying that Dexterity and Intelligence add a % to it | The quality of what is crafted (§7) |
| 3 | `SkillRequirement`, which nothing uses | The skills that unlock a recipe |
| 4 | `UsableOnSelfItem`, `UsableOnTileItem` | Reading recipes, placing campfires |
| 5 | Marker interfaces (`Berry`, `FoodIngredient`) | Groups of ingredients |
| 6 | Abilities: stateless classes found by scanning and sent as value objects | Recipes work the same way |
| 7 | `ListScreen`, `ListDetailsScreen` and detail writers | The crafting screen |
| 8 | `ItemPool` | Recipe stock for each trader |
| 9 | `ItemCategory.Tool`, which nothing uses | Torch and campfire kit |

### What gets in the way

| # | Finding | Consequence | Handled in |
|---|---|---|---|
| F1 | **Skills never advance during a game.** `AlterBaseSkill` is only called by `CharacterDraft`, with 30 points to share at creation. | Skill unlocks only work at creation, and a threshold above 30 can't be reached. | Its own plan (Q1) |
| F2 | **Ranged weapons can't be fired.** No action calls `GetRangedAttacks`, there is no ammunition, and throwing isn't implemented. | Crafted arrows would do nothing. | Q17 |
| F3 | **Scrolls can't be used.** The only one is `BlankScroll`, and `BaseScroll` isn't usable. | "Scrolls with their spells" needs usable scrolls first. | Q17 |
| F4 | **Stations are only in Lindernix.** It has 487 water tiles, 6 hearths and 1 anvil. The forests, caverns and castle have none. | Crafting outside the city needs carried sources. | §5 |
| F5 | **No world starts with an Empty Flask.** They only come from drinking potions. | Blue Potion would depend on having drunk one. | P1 |
| F6 | **Ingredients are scarce and never come back.** Traders don't restock and animals don't respawn. In 12 generated worlds the traders had 12 to 24 vegetables, 2 to 8 blue berries, 2 to 5 raw meat and 1 or 2 inert wands in total. | With 4 vegetables per stew, a whole party gets 3 to 6 stews from the shops. | Q16 |
| F7 | **The wand would be a money machine.** Buying an Inert Wand (50) and selling a Wand of Sparks (150) is profitable from 25 Bartering, which can be had at creation, and from 5 with the best quality bonus. | With 1 Red Mana (Q20) it repeats with every inert wand. | Balance, later (§7) |
| F8 | **Walking into anything attackable attacks it** (the last branch of `WalkCommand`). | A campfire would be destroyed by bumping into it. | §5.3 |
| F9 | **The creation shop and some traders stock by type.** | A hop that is a `FoodIngredient` is sold in both without further changes, and a water flask deriving from `BasePotion` would be sold as a potion. | §11 |
| F10 | **Saves need every captured value.** `StateReader` throws for a missing one. | Saves from before crafting won't load. | They are deleted (Q10) |
| F11 | **`DefaultFont.png` is full**: its 304 cells end with the water frames. | New glyphs need a taller image, so the plan reuses existing ones. | §11 |
| F12 | **Fire and water are never both within reach.** In Lindernix the closest hearth is 7 tiles from water, and no walkable tile touches both, diagonals included. | Meat Stew would always need something carried. | Water is added in the inn (§5.5, Q28) |

## 3. Architecture

| # | Project | Gets |
|---|---|---|
| 1 | GameRules | What a recipe, a requirement and a source are, the planner, `CraftAction`, the known recipes of a player |
| 2 | Demo | The recipes, groups, recipe items, tools, campfire and where they are found |
| 3 | Application | The screen, identities, texts and presenters |
| 4 | Multiplayer | No changes, only tests |

```mermaid
graph TD
    Screen[CraftingScreen] -->|shows| Planner[CraftingPlanner]
    Screen -->|submits| Action[CraftAction]
    Action -->|checks sources with| Planner
    Planner --> Recipe[Recipe and its requirements]
    Planner --> Inventory[The player's items]
    Planner --> Sources[CraftingSources]
    Sources --> Tiles[Tiles around the player]
    Sources --> Inhabitants[Providers around the player]
    Sources --> Items[Providers carried]
    Sources --> Abilities[Abilities of the player]
```

The planner is a pure function that the screen and the action share, as the trade screens share `CalculateBuyPrice` with their actions, so the screen can't promise something different from what the rules do.

## 4. Recipes

The sketches show the shape, not the final code. In `GameRules/Crafting/`:

```csharp
public interface Recipe
{
    public RecipeCategory Category { get; }
    public bool IsKnownFromStart { get; }
    public IReadOnlyList<SkillRequirement> UnlockedBy { get; }
    public IReadOnlyList<CraftingRequirement> Requirements { get; }
    public Dictionary<CharacterResource, int> Costs { get; }
    public CharacterSkill? QualitySkill { get; }
    public CharacterAttribute QualityAttribute { get; }
    public Type ProductType { get; }         //To show it before it can be created
    public List<Item> CreateProducts(Humanoid crafter, IReadOnlyList<Item> ingredients);
}

public interface CraftingRequirement
{
}

public class IngredientRequirement : CraftingRequirement
{
    public Type ItemType { get; }            //A concrete item, or the interface or base class of a group
    public int Amount { get; }
    public bool IsSameType { get; }          //All of one concrete type, as the ingots of a sword
    public bool AffectsQuality { get; }      //False for containers, like the flask of a potion
}

public class SourceRequirement : CraftingRequirement
{
    public CraftingSource Source { get; }
    public bool AllowsCarried { get; }       //False to fill a flask: not from another flask
}
```

A recipe in Demo, on a `BaseRecipe` with the usual defaults:

```csharp
public class BluePotionRecipe : BaseRecipe
{
    public BluePotionRecipe() : base(RecipeCategory.Alchemy,
                                     typeof(BluePotion),
                                     new CraftingRequirement[]
                                     {
                                         new IngredientRequirement(typeof(BlueBerry), 3),
                                         new IngredientRequirement(typeof(EmptyFlask), 1, affectsQuality: false),
                                         new SourceRequirement(CraftingSource.Water),
                                     })
    {

    }
}
```

1. **Recipes are classes, not JSON**, like abilities, items and blueprints. `WorldGenerator` finds them by scanning into a `CraftingRecipes` registry in `WorldProperties`. They have a parameterless constructor and no state.
2. **A recipe is compared by its type and travels as a value object**, like an ability. A `Type` itself can't be captured (`StateValues` throws), so lists of recipes hold instances.
3. **Groups are marker interfaces**: `Vegetable` on Cabbage, Carrot, Potato, Onion, Tomato and Garlic. A group's name ("Any vegetable") comes from a new type-keyed `IngredientGroups.json`.
4. **The requirements of a recipe don't overlap**: no item fits two of them. A content test checks it, which keeps the planner a simple loop.
5. **What is made is always an item.** A campfire is crafted as a kit and then placed, so crafting never needs a target tile.
6. **The costs of a recipe are fixed.** "Red Mana" is a cost and not a source, because `GetActionCosts(performer)` doesn't know the world. What a provider costs is paid when it is used (§5.4).
7. **A product made of a material takes it from the recipe's ingredients.** `BaseMetalIngot` has a `Metal` and two classes, `IronIngot` and `SteelIngot`. It isn't a `MadeOfMaterial`, or blueprints would create wooden ingots. The ingots of one craft are all of the same metal, with `IsSameType`.
8. **`RecipeCategory`**: Survival, Food, Drinks, Alchemy, Wands, Scrolls, Swords, Axes, BluntWeapons, Daggers, Bows, Crossbows, HeavyArmor, LightArmor, Jewelry. The screen hides the ones without recipes to show.

## 5. Fire, water and other sources

```csharp
public enum CraftingSource { Fire, Water, Anvil }

//Implemented by items, tile inhabitants and abilities
public interface CraftingSourceProvider
{
    public bool Provides(CraftingSource source);
    public bool IsSpentByUse { get; }
    public Dictionary<CharacterResource, int> CraftingCosts { get; }
    public void OnUsedForCrafting(Humanoid user, World world, EventBag eventBag);
}
```

Tiles can't implement interfaces, so they declare their sources in a `Provides(source)` extension in `Tile.cs`, next to `IsWalkable` and `BlocksVision`.

### 5.1 Who gives what

| # | Source | Tiles | On the map | Carried | Ability | When used |
|---|---|---|---|---|---|---|
| 1 | Fire | Hearth | Campfire | Torch | Spark | The torch loses 10 condition and is removed at 0. Spark costs what casting it costs, 1 Red Mana today (Q22). |
| 2 | Water | Water (river, moat, fountain) | – | Water Flask | – | The flask becomes an Empty Flask |
| 3 | Anvil | Anvil | – | – | – | Nothing |

A well is just a new tile that provides water. A cooking pot or a cutting tool would each be a new value of the enum, when a recipe needs one (Q23).

### 5.2 Where they count and which one is used

"Nearby" is **the player's tile and the 8 around it**, diagonals included (Q3), with `PointExtensions.NeighborDirections`. In Lindernix that reaches the 6 hearths, the anvil and 282 water tiles, and none of them through the corner of two walls. Piles on the floor, the bank and other players' inventories don't count (Q7). Using the traders' stations is free, also while wanted (Q21).

When several providers give the same source, the first of these is used and the screen names it:

| # | Order | Example | Why |
|---|---|---|---|
| 1 | A tile nearby | River, hearth | Free and endless |
| 2 | Something on the map | Campfire | Free while it lasts |
| 3 | A carried item that isn't spent | None yet | Free |
| 4 | A carried item that is spent | Torch, Water Flask | Mana is for fighting, and doesn't regenerate |
| 5 | An ability | Spark | The last resort |

1. An equipped item can be a source, so a torch works from the hand.
2. An item being used as an ingredient can't also be a source of the same craft.
3. A Water Flask gives its empty flask back after crafting, so it isn't also the potion's empty flask.

### 5.3 Campfire

`CampfireKit` is a `UsableOnTileItem` that places a `Campfire`, a `Restorable` inhabitant with the round when it expires.

1. It is placed on one of the 8 tiles around the user: walkable, free, not a door or a transition, and not next to an exit.
2. It blocks the way but not the vision. Walking into it only says that it is in the way, through a new `WalkCommand` branch before the attack (F8).
3. Attacking it on purpose ([F]) puts it out (Q26). Like every attack it has to be orthogonal, so a diagonal one needs a step first. It is the first attackable thing that isn't a character, so:
   1. `ReceiveAttack` returns `AttackResultType.Negated`, which nothing uses yet. With a hit, on-hit effects apply and the log says "On Hit : You dealt an extra 5 Magical damage".
   2. `MeleeAttackEventPresenter` writes no damage line for a negated attack, or the log says "You attacked Campfire for 0 Damage", once for each weapon. The put out event writes its own line.
   3. An attack on one already removed returns `Ignored`, for the second weapon.
4. **It lasts 300 rounds** (Q18), however much it is used. In continuous time that is 150 seconds with today's tick, and less when the tick is shortened.

Inhabitants have no turns, so expiring is new:

| # | Piece | What it does |
|---|---|---|
| 1 | `ExpiringInhabitant` (GameRules) | An inhabitant with an `ExpiresAtRound` |
| 2 | End of a round | `TurnProcessor.EndTurn` and `ContinuousTime.Next` remove the expired ones of the current map, with `InhabitantExpiredEvent` for the map's mirror |
| 3 | `World.ChangeMap` | Removes the expired ones of the destination before placing the party. `SetMap` reloads the mirror, so it needs no event. |

Only the current map is ever touched, because it is the only one that is synchronized. `CurrentRound` is the world's, so a campfire left behind is gone if the party returns 300 rounds later.

### 5.4 Spark

`SparkAbility` implements `CraftingSourceProvider` (I9). The search looks at `CharacterAbilities.GetAllAbilities()` for the providers that the player has enough skill for, as in the Skills screen.

1. It isn't cast: there is no target, damage or `SparkAbilityEvent`. It costs the same as casting it: its `CraftingCosts` are its `AbilityCosts`, so balancing one balances both, and the turn is the craft's.
2. It only provides fire if its mana is there **besides** the recipe's cost. `Validate` runs before the engine pays that cost and `Perform` after, so the search is told whether it was already paid.

### 5.5 Water in the inn (Q28)

A `Water` tile at (98, 38) of `Lindernix.json`, east of the inn's hearth at (97, 38):

```
   x 96  97  98  99  100
y 37  #   #   #   #   #
y 38  #   H   ~   .   .
y 39  #   *   *   T   T
y 40  #   .   .   .   .
```

1. The two tiles marked * reach both the fire and the water.
2. It is the river's tile, so it is animated, needs no new glyph and nobody can step on it (A8).
3. Nothing is closed by it: with it, the tests of the level, of the city and of world generation pass.

## 6. Crafting

### 6.1 Planner

`CraftingPlanner.CreatePlan(crafter, recipe, world, preference)` returns, for each requirement, whether it is met, how much there is, and the chosen items or provider.

1. Ingredients come only from the crafter's inventory and **are never equipped items**.
2. They are the cheapest by `Value`, which already counts material, condition and quality, then by id so it is always the same choice. [E] switches to the most valuable.
3. With `IsSameType`, the type is chosen first with the same preference, among those with enough items. GameRules doesn't need to know about metals.

### 6.2 Action

`CraftAction(Recipe recipe, List<Item> ingredients)`. It sends the exact items that the screen showed, and the sources are found again when it is performed.

| # | Member | Behavior |
|---|---|---|
| 1 | `ConsumesTurn` | True |
| 2 | `GetActionCosts` | The recipe's costs, already checked and paid by the engine |
| 3 | `Validate` | The performer is a player, still has each ingredient (an ally can steal one) and every source is still there (the campfire can expire or be put out, an ally can steal the torch) |
| 4 | `Perform` | Creates the products from the ingredients, removes these, pays `CraftingCosts` and calls `OnUsedForCrafting` on the providers, signs and adds the products, adds `CharacterCraftedItemsEvent` |

As only unmodified clients matter, it doesn't check that the recipe is known or that the items fit it: the screen can't send anything else. The failures that can happen use `ItemNotFoundResult` and a new `CraftingSourceNotFoundResult`, with its text in `ErrorTexts`.

### 6.3 Time and multiplayer

| # | Situation | What happens |
|---|---|---|
| 1 | Turn-based | One craft, one turn. Outside the turn it is refused like any action. |
| 2 | Continuous | It is queued for the next tick. The screen shows "Queued". |
| 3 | [F] held | One craft per press, like Tab. Key repeats would use up every ingredient. |
| 4 | Someone changes the inventory or the surroundings | `OnWorldUpdated` refreshes the screen, keeping the selection. |
| 5 | The hero dies or the party travels | The screen closes and the held keys are ignored, as in the inventory. |
| 6 | Opening it | It cancels a queued step, as looting does, so the hero doesn't walk away from the station. |
| 7 | Two players at one station | Both can craft. |
| 8 | The campfire expires with a craft queued | The action is invalid and the log says that the source is missing, unless something else provides it. |

## 7. Quality, signatures and balance

### Quality

It isn't random, so the screen shows the exact result before crafting.

```
bonus % = CraftingPower × 0.25 × (1 + attribute / 100) + QualitySkill × 0.5     (0 to 100)
quality = average quality of the ingredients × (1 + bonus / 100)                (up to 100)
condition = average condition of the ingredients
```

1. The attribute is Dexterity, or Intelligence for potions, wands and scrolls, as the leveling handlers' comments say.
2. The 0.5% per level is what the texts of the skills already promise ("+0.5% Crafting quality for swords").
3. Containers don't count (`AffectsQuality`). Otherwise the flask left by a potion, always 100/100, would improve any potion.
4. Wands are crafted with 100 condition, which is their 10 charges.
5. Crafted items have no enchantment.

### Signatures (I11)

`Item` gets a `CrafterName`, null for what wasn't crafted, set by `CraftAction` and captured by `BaseItem`. The details of every screen show "Crafted by Ana" under the item's properties. The lists and the names don't change (A5).

### Balance, later

Prices and costs are out of this work (Q8, Q20): existing values don't change, and the new ones are placeholders. For when you balance it:

| # | Recipe | Value in → out | Best profit from buying, crafting and selling | Closed by |
|---|---|---|---|---|
| 1 | Wand of Sparks | 50 → 150 | +110 gold, possible from 5 Bartering with the best quality bonus and from 25 without any | Inert Wand at 100 |
| 2 | Cooked Meat | 15 → 30 | +7 gold, from 80 Bartering | Cooked Meat at 24 |

A wand for 1 Red Mana also gives 10 casts of Spark for the mana of 1.

## 8. Learning recipes

A player knows a recipe when any of these is true:

| # | Way | Stored |
|---|---|---|
| 1 | `IsKnownFromStart` | No |
| 2 | It has `UnlockedBy` and the **base** skills reach all of it | No, it is calculated |
| 3 | It was learned by reading its item | Yes, in `PlayerCharacter` |

Calculating the first two has advantages over storing them:

1. The points moved back and forth during creation need nothing.
2. A recipe added in a later version is known by who already qualifies.
3. The leveling handlers don't change. They don't have access to the registry anyway.
4. Skill advancement (F1) will unlock recipes without knowing about crafting.

Base skills are used so that a recipe doesn't disappear with a ring (Q11), although abilities do use the bonus. Reading a recipe teaches it whatever the skills are (Q14). `PlayerCharacter` captures the learned recipes sorted by type name, so every copy hashes the same.

### Recipe items

A new `ItemCategory.Recipe`, and one class for each recipe that isn't known from the start (Q27), as `SparkWand` is for `SparkAbility`:

```csharp
public class BluePotionRecipeItem : BaseAlchemyRecipeItem
{
    public BluePotionRecipeItem(Guid id, ItemCondition condition, ItemQuality quality)
        : base(id, condition, quality, 80, new BluePotionRecipe())
    {

    }
}
```

1. One class for each keeps the constructor that blueprints and content tests require, and the inventory stacks and names them by type. A single class with a recipe parameter breaks all three.
2. `BaseRecipeItem` is a `BaseUsableOnSelfItem`: [F] in the inventory reads it, it takes the turn, `AfterUsed` removes it, and `CharacterLearnedRecipeEvent` is logged.
3. Reading a known one fails with `RecipeAlreadyKnownResult` and doesn't consume it. Its details say "Already learned" in every screen that shows them, also when a skill unlocked it (I2).
4. It teaches only who reads it (Q12).

| # | Where | What | How |
|---|---|---|---|
| 1 | Alchemist | Alchemy recipes | `BaseAlchemyRecipeItem` and its `ItemPool` |
| 2 | Innkeeper | Food and drink recipes | `BaseCookingRecipeItem` |
| 3 | Blacksmith | Smithing recipes | `BaseSmithingRecipeItem` |
| 4 | Magic merchant | Wand and scroll recipes | `BaseMagicRecipeItem` |
| 5 | Bandits | Any, rarely | A `BlueprintExecutor` in `BanditBlueprint` |
| 6 | Caverns | Any, 1 in each | `MapPopulator` leaves it on the floor |

As stock never comes back, each trader starts with a copy of each of its recipes for every player, from `world.Players`. Each trader also buys its kind.

### New recipes (I1)

`RootScreen` keeps the recipes that the hero knew and compares them in `OnWorldUpdated`, so it doesn't depend on how they were learned:

1. A new one is marked "New" in the list until it is selected. The mark is only of the screen and isn't saved (A2).
2. One unlocked by a skill is also written in the log. Reading already writes its own line.
3. **The skill message won't be seen until skill advancement exists** (F1).

## 9. First content

The examples from your request are in bold. The new values are placeholders.

| # | Recipe | Category | Ingredients | Sources | Cost | Known by | Phase |
|---|---|---|---|---|---|---|---|
| 1 | **Cooked Meat** | Food | 1 Raw Meat | Fire | – | Start | P1 |
| 2 | Water Flask | Survival | 1 Empty Flask | Water, not carried | – | Start | P1 |
| 3 | **Meat Stew** | Food | 1 Raw Meat, 4 of any vegetable | Fire, water | – | The innkeeper's recipe | P2 |
| 4 | **Blue Potion** | Alchemy | 3 Blue Berries, 1 Empty Flask | Water | – | The alchemist's recipe | P2 |
| 5 | **Beer** | Drinks | 1 Hop, 1 Yeast | Water | – | The innkeeper's recipe | P2 |
| 6 | Campfire Kit | Survival | 2 Wood Logs | – | – | Start | P3 |
| 7 | Torch | Survival | 2 Wood Logs | Fire | – | Start | P3 |
| 8 | Short Sword | Swords | 2 ingots | Anvil | – | Swords 5 or its recipe | P4 |
| 9 | Long Sword | Swords | 3 ingots | Anvil | – | Swords 15 or its recipe | P4 |
| 10 | Great Sword | Swords | 5 ingots | Anvil | – | Swords 25 or its recipe | P4 |
| 11 | **Wand of Sparks** | Wands | 1 Inert Wand | – | 1 Red Mana | Red Magic 10 or its recipe | P4 |

Arrows and spell scrolls wait for ranged combat and usable scrolls (Q17), and their recipes aren't registered, so they don't appear as unknown either. Until skills advance (F1), the thresholds have to stay at 25 or less.

| # | New item | Value | Category | Found at | Phase |
|---|---|---|---|---|---|
| 1 | Water Flask | 12 | Misc | Crafted | P1 |
| 2 | Hop | 8 | Food ingredient | Pantry | P2 |
| 3 | Yeast | 6 | Food ingredient | Pantry | P2 |
| 4 | Wood Log | 5 | Misc | Forests, armory | P3 |
| 5 | Torch | 12 | Tool, off hand, +1 vision | Crafted, armory | P3 |
| 6 | Campfire Kit | 15 | Tool | Crafted | P3 |
| 7 | Iron Ingot, Steel Ingot | 20, 30 | Misc | Armory, rarely in caverns | P4 |

### Stock (Q16)

| # | Where | Today | With crafting | Phase |
|---|---|---|---|---|
| 1 | Pantry | 30 to 45 ingredients | 90 to 135 | P1 |
| 2 | Apothecary | 10 random berries, no empty flasks | Also 10 empty flasks and 10 blue berries guaranteed | P1 |
| 3 | Forests | No items | 8 to 12 Wood Logs on the floor of each | P3 |
| 4 | Armory | Weapons and armor | Also 10 Wood Logs, 3 Torches, 10 Iron and 3 Steel Ingots | P3, P4 |

Restocking and gathering will have plans of their own.

## 10. The screen

It is built like the Skills screen: a `CraftingListScreen` (98 wide) and a `ListDetailsScreen` (49×41, 46 for text). The list is drawn narrower here, the details at their real width:

```
┌───────────────── Crafting ─────────────────┬────────────────── Details ───────────────────┐
│  Recipes                                   │                                              │
│────────────────────────────────────────────│                  Meat Stew                   │
│- Survival                              3/3 │                                              │
│├   x Water Flask                           │        A thick stew that keeps hunger        │
│├   x Campfire Kit                          │            away for a long while.            │
│└   x Torch                                 │                                              │
│- Food                                  2/2 │                    Makes                     │
│├   √ Cooked Meat                           │ 1 Meat Stew                                  │
│└ > √ Meat Stew                         New │   Food restored                           69 │
│- Drinks                                0/1 │   Quality             63 (+8% from crafting) │
│└   ? Beer                                  │                                              │
│+ Alchemy                               0/1 │                   Requires                   │
│+ Wands                                 0/1 │ √ Raw Meat                             2 / 1 │
│+ Swords                                0/3 │     uses: Raw Meat                           │
│                                            │ √ Any vegetable                        6 / 4 │
│                                            │     uses: Garlic x2, Onion x2                │
│                                            │ √ Fire                  Torch, -10 condition │
│                                            │ √ Water                 Water Flask, emptied │
│                                            │                                              │
│                                            │                   Cost: *                    │
│                                            │                                              │
│                                            │                  [F] Craft                   │
│                                            │          [E] Ingredients: cheapest           │
│                                            │           [R] Hide unknown recipes           │
│                                            │            [V] Only craftable: off           │
│        5 recipes known, 2 craftable        │                                              │
└────────────────────────────────────────────┴──────────────────────────────────────────────┘
```

The * of the cost is the yellow turn symbol in the game (glyph 274), and the requirements are green or red.

### Keys

| # | Key | Where | Does |
|---|---|---|---|
| 1 | C | Map | Opens it. The key is free in the game, and is added to the keys that a dead hero can't use. |
| 2 | C, Esc | Crafting | Closes it |
| 3 | W/S, A/D, Space, arrows | Crafting | Move, collapse and expand, from `ListScreen` |
| 4 | F | Crafting | Crafts one, as [F] uses and casts |
| 5 | E | Crafting | Cheapest or most valuable ingredients |
| 6 | R | Crafting | Shows or hides the unknown recipes (Q15, Q29). They start shown. |
| 7 | V | Crafting | Shows only what can be crafted now, or everything (Q25, Q29). It starts off. Both choices last while the game's screens do (A3). |

### What it shows

1. **List**: every category with recipes to show, expanded, with known/total. A known recipe has √ (glyph 251) if it can be crafted now, in white, or x if not, in gray. An unknown one has ? in dark gray.
2. **Makes**: the product with its material, its main property and the resulting quality. With something missing, the product's name and description only.
3. **Requires**: for an ingredient, what there is / what is needed and which items will be used. For a source, the provider ("River, nearby", "Torch, -10 condition", "Spark, 1 Red Mana") or, if missing, what would work ("Needs: hearth, campfire, torch, Spark").
4. **Cost**: the turn and the resources, the providers' included, with `CreateResourceCostString`.
5. **Action**: [F], "Queued", or the first thing that is missing.
6. **Unknown recipe**: the product and what it requires, then how to learn it ("Swords 15, or read its recipe") instead of the action (Q24). [F] does nothing.
7. **Category selected**: its description and how many of its recipes are known and craftable.
8. **Nothing to show**: a line saying so, never an empty panel.
9. **Only craftable**: the list follows the world, so a recipe leaves it when its last ingredient is used or the fire is gone. If it was the selected one, nothing becomes selected, so the next [F] can't craft a different recipe (A9).

The preview doesn't show the random resistance of jewelry, which is only rolled when it is created.

### In the other screens

| # | Screen | Addition | Idea |
|---|---|---|---|
| 1 | Inventory | "Used in: Meat Stew, Cooked Meat", with the known recipes that take the item as an ingredient or use it as a source. Up to 3 lines, then "and N more". | I4 |
| 2 | Every one with item details | "Already learned" on a known recipe item | I2 |
| 3 | Every one with item details | "Crafted by Ana" | I11 |

## 11. Changes by area

| # | Area | Changes |
|---|---|---|
| 1 | GameRules `Crafting/` | `Recipe`, `RecipeCategory`, `CraftingRequirement` and its two kinds, `CraftingSource`, `CraftingSourceProvider`, `CraftingSources` (the search), `CraftingRecipes` (the registry), `CraftingPlanner`, `CraftingPlan`, `CraftingQuality` |
| 2 | GameRules, existing | `Tile.cs` (sources), `PlayerCharacter` (learned recipes, `KnowsRecipe`), `WorldProperties` (registry), `ItemCategory.Recipe` (at the end), `Item.CrafterName` (`BaseItem`, `GoldPouch`), `ExpiringInhabitant` with `World`, `TurnProcessor` and `ContinuousTime`, `CraftAction`, the new results and events |
| 3 | Demo | `Crafting/Recipes/`, the `Vegetable` group in `Items/`, the items of §9, recipe items, `Campfire`, their `ItemPool`s, trader stock and `Buys`, `SparkAbility` as a provider, `WorldGenerator`, `MapPopulator` |
| 4 | Demo, stock by type (F9) | Only Hop and Yeast are sold at creation, as food ingredients are (A10). Water Flask is a `BaseItem`, not a potion. `BlueprintExecutor.Execute` becomes virtual, for an executor with a copy for each player. |
| 5 | Application screens | `Screens/Crafting/`, `RootScreen` (creation, routing, refresh, closing, new recipes), `DefaultState` ([C]), `WalkCommand` (campfire), `MeleeAttackEventPresenter` (negated attacks), the item detail writers of I2, I4 and I11 |
| 6 | Application identities | New `Recipes.json`, `RecipeCategories.json`, `CraftingSources.json`, `IngredientGroups.json`. Entries in `Items`, `ItemCategories` and `TileInhabitants`. `ItemIdentityProvider.Get(Type)`, as requirements have no instance. |
| 7 | Application events | Presenters of crafted, learned, campfire placed, put out and expired. `ErrorTexts` for the new results. |
| 8 | Texts | Every text in `en` and `es`, the limits in `TextLimitsTests`, the new words in the glossary |
| 9 | Multiplayer | Nothing. The protocol stays at 6: old saves are deleted, and one left over says that it can't be loaded by this version (Q10). |
| 10 | Test fixtures | The 9 test files that create a `WorldProperties` |
| 11 | Level | The water of the inn in `Lindernix.json` (§5.5) |
| 12 | Docs | `Architecture.md` and `Testing.md`, with each phase |

Names of recipe classes end in `Recipe` and of their items in `RecipeItem`. Identities and the network use simple class names, so they can't be called like the product.

### Glyphs

The font is full (F11), so these reuse its glyphs:

| # | Element | Glyph | Colour |
|---|---|---|---|
| 1 | Recipe item category | 20 (¶, only the banner tile uses it) | 235, 215, 160 |
| 2 | Fire | 275 | 255, 120, 30, as the hearth |
| 3 | Water | 290 | 0, 212, 217, as the water |
| 4 | Anvil | 194 | 175, 175, 185, as the anvil |
| 5 | Campfire | 275 | 255, 170, 40 |
| 6 | Recipe categories | Survival 275, Food 258, Drinks and Alchemy 257, Wands 265, Scrolls 256, the others as their skill or item category | The same as those |

### Proposed Spanish words

| # | English | Spanish |
|---|---|---|
| 1 | Recipe | Receta |
| 2 | Campfire / Campfire Kit | Fogata / Kit de fogata |
| 3 | Torch | Antorcha |
| 4 | Water Flask | Frasco de agua |
| 5 | Hop / Yeast | Lúpulo / Levadura |
| 6 | Wood Log | Leño |
| 7 | Iron Ingot / Steel Ingot | Lingote de hierro / Lingote de acero |
| 8 | Any vegetable | Cualquier verdura |
| 9 | Crafted by Ana | Crafteado por Ana |
| 10 | Already learned | Ya aprendida |
| 11 | Used in | Se usa en |

## 12. Phases

All four are this work, in this order (A1). Each one leaves a playable game, with its tests, texts and docs.

| # | Phase | Contents | Done when | Status |
|---|---|---|---|---|
| P1 | The system and its screen | Recipes, requirements, tile and carried sources, planner, action, quality, signatures, screen with unknown recipes, Cooked Meat, Water Flask, the stock of pantry and apothecary, the inn's water | Both can be crafted in Lindernix, alone and with another player | **Completed** |
| P2 | Learning | Learned recipes, recipe items, traders, finds, unlocks by skill, Meat Stew, Blue Potion, Beer, I1, I2, I4 | A bought recipe is read, and a stew is cooked in the inn without carrying fire or water, saved and loaded | **Completed** |
| P3 | Fire anywhere | Wood, torch, kit, campfire with its expiry, Spark as fire | Meat is cooked in a forest with each of the three, and a campfire expires in both time modes | **Completed** |
| P4 | Smithing and magic | Ingots, swords, wand | A character created with Swords 15 forges a long sword | **Completed** |

How each "Done when" was checked:

| # | Phase | Real game | Automated |
|---|---|---|---|
| 1 | P1 | Both crafted, alone | Both crafted in Lindernix through a server with two players, in both time modes |
| 2 | P2 | A stew cooked in the inn from a bought recipe. Saving and loading, with another learned recipe. | The stew bought, read, cooked, saved and loaded |
| 3 | P3 | Meat cooked in a forest with each of the three | A campfire expiring in both time modes |
| 4 | P4 | A short sword forged, with Swords 15 | A long sword forged by a created character with Swords 15 |

Skill advancement, balance and enchanting are outside this work.

## 13. Tests

| # | Project | What |
|---|---|---|
| 1 | GameRules | Planner: amounts, groups, choice, equipped items, diagonals, order of the providers, an item that can't be both ingredient and source, a provider's mana besides the recipe's |
| 2 | GameRules | `CraftAction`: each failure of §6.2, costs, events, turn, signature. Quality at its limits. The three ways of knowing a recipe. |
| 3 | GameRules | Expiry: at round 300 and not before, in both time modes, after travelling back |
| 4 | Demo content | Every recipe: parameterless constructor, no overlapping requirements, a way to be known, every source has a provider, every product can be created |
| 5 | Demo | Recipe items, campfire placement and putting it out (also with two weapons and on-hit effects), Spark as fire, the inn's fire and water within reach, every station of Lindernix can be reached |
| 6 | Application | [C], [R], [V], navigation, details, one craft per press, refresh, closing, "New", the additions to the other screens, identities, text limits in both languages |
| 7 | Multiplayer | Crafting, reading and expiry in both time modes, a stolen ingredient, saving and loading |
| 8 | Hidden window | Once for each phase |
| 9 | Full window | Once in P1 for the layout, once in P3 for the campfire |

### Already checked for this plan

With a throwaway prototype on a copy of the source, outside the repository:

1. An action carrying a recipe and items, its event, and a list of learned recipes in the player work through the real server with two clients in both time modes: the copies stay in sync and the list survives the JSON of saves.
2. A `Type` can't be captured, and a state without the new value fails to restore (F10).
3. The numbers of F4, F5, F6, F12 and §5.2 come from generated worlds, and those of F7 and §7 from the real price functions.
4. An inhabitant that expires by rounds stays in sync in both time modes, also when it expires while the party is in another map.

5. Attacking a stand-in campfire in the real screens, with two weapons and on-hit effects, removes it without errors and shows the log lines that §5.3 avoids.
6. With the inn's water, items lying in the forests and equipment like the torch, the tests of the level, the city, world generation and content pass.

Not checked: how the numbers feel when playing.

## 14. Decisions

### Decided

| # | Topic | Decision |
|---|---|---|
| Q1 | Skill advancement | A plan of its own |
| Q2 | Time to craft | 1 turn |
| Q3 | Nearby | The 8 tiles around, and the player's own |
| Q4 | Failing | Never, skill changes the quality |
| Q5 | Meat Stew | Ingredients, fire and water. No cauldron or pot. |
| Q6 | Choosing ingredients | Automatic, cheapest or most valuable with [E] |
| Q7 | Where ingredients are | Only the inventory |
| Q8 | Prices and profit | Not now, balanced later |
| Q9 | Quality formula | The one of §7 |
| Q10 | Old saves | They are deleted. The protocol doesn't change. |
| Q11 | Skill bonuses | Don't unlock recipes, only base skill does |
| Q12 | Who learns | Who reads |
| Q13 | Known from the start | Cooked Meat and Survival |
| Q14 | Reading without the skill | Unlocks the recipe |
| Q15 | Unknown recipes | Shown, with a toggle |
| Q16 | Finite ingredients | More stock now, restocking and gathering later |
| Q17 | Arrows and spell scrolls | Left out until their systems work |
| Q18 | Campfire | Lasts 300 rounds |
| Q19 | Wear | Only the torch |
| Q20 | Wand of Sparks | 1 Red Mana for now |
| Q21 | Traders' stations | Free |
| Q22 | Spark as fire | Costs the same as casting it |
| Q23 | Cooking pot and cutting tool | Left out until a recipe needs them |
| Q24 | Details of unknown recipes | Everything, and how to learn it |
| Q25 | Craftable filter | Kept, with a toggle |
| Q26 | Putting out a campfire | By attacking it explicitly |
| Q27 | Recipe items of skill recipes | Yes, every recipe not known from the start has one |
| Q28 | Stew in Lindernix | Water is added next to the inn's hearth |
| Q29 | Keys of the toggles | [R] shows and hides unknown recipes, [V] shows only craftable ones |

### Details decided without asking

| # | Topic | Detail |
|---|---|---|
| A1 | Scope | P1 to P4 in one piece of work, in order |
| A2 | "New" mark | Also for recipes learned by reading. It lasts until selected and isn't saved. |
| A3 | Filters | Only craftable starts off and unknown recipes start shown |
| A4 | "Used in" | Only known recipes, so it doesn't repeat the whole list |
| A5 | Signature | Every crafted item has it, in the details only. What it turns into (empty flask, inert wand) loses it. |
| A6 | "Learned" for Spark | Enough skill to cast it, equipment bonus included, as it is an ability and not a recipe |
| A7 | Stock and new values | The amounts and values of §9, as placeholders |
| A8 | The inn's water | The existing Water tile, at (98, 38) |
| A9 | Selection with the craftable filter | A recipe that leaves the list doesn't pass its selection to another |
| A10 | Creation shop | Of the new items, only Hop and Yeast, by its existing rule |
| A11 | Who buys the new items | The armory: ingots, logs, torches and kits. The apothecary: water flasks. The pantry: hops and yeast. |

## 15. Ideas

| # | Idea | Decision | Where |
|---|---|---|---|
| I1 | "New recipe" in the log and in the list | **Included** | §8, P2 |
| I2 | "Already learned" in the details of a known recipe item | **Included** | §8, §10, P2 |
| I3 | The Skills screen lists what each skill unlocks | No | – |
| I4 | "Used in" in the details of an inventory item | **Included** | §10, P2 |
| I5 | Warn of danger in the crafting screen | No | – |
| I6 | Craft several in a row | No | – |
| I7 | Gathering | A future stage | – |
| I8 | Deconstruction and repairing | Repairing in the future | – |
| I9 | Spark as a fire source | **Included** | §5.4, P3 |
| I10 | Allies lend their tools | No | – |
| I11 | Signature items | **Included** | §7, P1 |
| I12 | Better stations add quality | Not yet | – |
| I13 | Dishes with buffs | In the future, with the buffs | – |
| I14 | Enchanting as recipes | A possibility, not in this work | Below |
| I15 | Discovering by combining | No | – |

### Future: enchanting (I14)

Enchanting could work in a similar way. **It isn't part of this work**, and nothing is built for it now.

1. Its requirements would be the same: ingredients, sources (an altar would be a new one) and mana as a cost.
2. It would be learned the same way, with skills and recipe items.
3. The difference is the result: it changes an item that the player picks instead of creating one. It needs a target in the action and in the screen, `CanBeAppliedTo` to list the valid items, and `SetEnchantment`, which refuses an item already enchanted.

## 16. Changes while implementing

| # | Change | Why |
|---|---|---|
| 1 | `Vegetable` is in `Demo/Items`, instead of a `Crafting/Groups` folder | It is where `Berry` and `FoodIngredient` are |
| 2 | An ingredient that isn't enough yet can still be shown as a source | Otherwise, lacking one log would also hide the fire that it could have given |
| 3 | Unknown recipes use `AnsiBlackBright` | `DarkGray` is lighter than `Gray`, so they stood out more than the known ones |
| 4 | A cavern has ingots 25% of the times, and 5% of the bandits a recipe | The plan only said "rarely" |
| 5 | Q29's answer said "showing and hiding known recipes", and [R] shows and hides the **unknown** ones | Read as a slip, as Q15 and Q29 are about the unknown ones. Confirmed. |
| 6 | In Spanish, a queued craft is "En cola" and the torch's wear is "de estado" | The glossary's words |
| 7 | The new stock makes each synchronization in Lindernix about 25% more expensive | Measured afterwards: 499 to 623 entities, and capture plus hash from 19.4 to 24.3 ms (median, Release), on the server and again on each client. Recovered afterwards by step 7 of [MovementPerformance](MovementPerformance.md), which has the measurements. |
