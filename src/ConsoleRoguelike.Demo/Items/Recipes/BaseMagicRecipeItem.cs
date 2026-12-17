using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Recipes;

/// <summary>
/// The recipes that the magic merchant trades.
/// </summary>
public abstract class BaseMagicRecipeItem : BaseRecipeItem
{
    public BaseMagicRecipeItem(Guid id,
                               ItemCondition condition,
                               ItemQuality quality,
                               int baseValue,
                               Recipe recipe) : base(id, condition, quality, baseValue, recipe)
    {

    }
}
