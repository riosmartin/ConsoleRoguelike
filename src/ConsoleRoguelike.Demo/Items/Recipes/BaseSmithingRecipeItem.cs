using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Recipes;

/// <summary>
/// The recipes that the blacksmith trades.
/// </summary>
public abstract class BaseSmithingRecipeItem : BaseRecipeItem
{
    public BaseSmithingRecipeItem(Guid id,
                                  ItemCondition condition,
                                  ItemQuality quality,
                                  int baseValue,
                                  Recipe recipe) : base(id, condition, quality, baseValue, recipe)
    {

    }
}
