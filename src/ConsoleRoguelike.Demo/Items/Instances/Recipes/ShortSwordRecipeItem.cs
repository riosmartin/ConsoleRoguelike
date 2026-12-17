using ConsoleRoguelike.Demo.Crafting.Recipes;
using ConsoleRoguelike.Demo.Items.Recipes;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Recipes;

public class ShortSwordRecipeItem : BaseSmithingRecipeItem
{
    public ShortSwordRecipeItem(Guid id,
                                ItemCondition condition,
                                ItemQuality quality) : base(id, condition, quality, 60, new ShortSwordRecipe())
    {

    }
}
