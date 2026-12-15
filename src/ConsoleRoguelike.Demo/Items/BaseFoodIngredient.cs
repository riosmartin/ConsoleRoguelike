using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items;

/// <summary>
/// Food as it is found, worth less than the prepared one.
/// </summary>
public abstract class BaseFoodIngredient : BaseFood, FoodIngredient
{
    public BaseFoodIngredient(Guid id,
                              ItemCondition condition,
                              ItemQuality quality,
                              float weight,
                              int baseValue,
                              int spCost,
                              int baseFoodValue) : base(id, ItemCategory.ConsumableFoodIngredient, condition, quality, weight, baseValue, spCost, baseFoodValue)
    {

    }
}
