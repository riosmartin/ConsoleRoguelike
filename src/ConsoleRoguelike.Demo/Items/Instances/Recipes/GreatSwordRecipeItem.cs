using ConsoleRoguelike.Demo.Crafting.Recipes;
using ConsoleRoguelike.Demo.Items.Recipes;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Recipes;

public class GreatSwordRecipeItem : BaseSmithingRecipeItem
{
    public GreatSwordRecipeItem(Guid id,
                                ItemCondition condition,
                                ItemQuality quality) : base(id, condition, quality, 150, new GreatSwordRecipe())
    {

    }
}
