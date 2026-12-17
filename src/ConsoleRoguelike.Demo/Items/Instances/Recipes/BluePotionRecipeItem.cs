using ConsoleRoguelike.Demo.Crafting.Recipes;
using ConsoleRoguelike.Demo.Items.Recipes;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Recipes;

public class BluePotionRecipeItem : BaseAlchemyRecipeItem
{
    public BluePotionRecipeItem(Guid id,
                                ItemCondition condition,
                                ItemQuality quality) : base(id, condition, quality, 80, new BluePotionRecipe())
    {

    }
}
