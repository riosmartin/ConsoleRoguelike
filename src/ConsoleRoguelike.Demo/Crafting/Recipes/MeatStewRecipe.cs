using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class MeatStewRecipe : BaseRecipe
{
    public MeatStewRecipe() : base(RecipeCategory.Food,
                                   typeof(MeatStew),
                                   new CraftingRequirement[]
                                   {
                                       new IngredientRequirement(typeof(RawMeat), 1),
                                       new IngredientRequirement(typeof(Vegetable), 4),
                                       new SourceRequirement(CraftingSource.Fire),
                                       new SourceRequirement(CraftingSource.Water),
                                   })
    {

    }
}
