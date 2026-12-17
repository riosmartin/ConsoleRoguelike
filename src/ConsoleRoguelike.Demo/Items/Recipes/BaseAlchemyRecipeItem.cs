using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Recipes;

/// <summary>
/// The recipes that the alchemist trades.
/// </summary>
public abstract class BaseAlchemyRecipeItem : BaseRecipeItem
{
    public BaseAlchemyRecipeItem(Guid id,
                                 ItemCondition condition,
                                 ItemQuality quality,
                                 int baseValue,
                                 Recipe recipe) : base(id, condition, quality, baseValue, recipe)
    {

    }
}
