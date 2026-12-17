using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class BeerRecipe : BaseRecipe
{
    public BeerRecipe() : base(RecipeCategory.Drinks,
                               typeof(Beer),
                               new CraftingRequirement[]
                               {
                                   new IngredientRequirement(typeof(Hop), 1),
                                   new IngredientRequirement(typeof(Yeast), 1),
                                   new SourceRequirement(CraftingSource.Water),
                               })
    {

    }
}
