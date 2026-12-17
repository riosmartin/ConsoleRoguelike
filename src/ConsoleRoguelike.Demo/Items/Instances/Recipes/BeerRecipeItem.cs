using ConsoleRoguelike.Demo.Crafting.Recipes;
using ConsoleRoguelike.Demo.Items.Recipes;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Recipes;

public class BeerRecipeItem : BaseCookingRecipeItem
{
    public BeerRecipeItem(Guid id,
                          ItemCondition condition,
                          ItemQuality quality) : base(id, condition, quality, 40, new BeerRecipe())
    {

    }
}
