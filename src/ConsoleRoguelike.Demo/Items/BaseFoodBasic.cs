using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items;

/// <summary>
/// Cooked or processed food, worth a little more than the ingredients alone.
/// </summary>
public abstract class BaseFoodBasic : BaseFood
{
    public BaseFoodBasic(Guid id,
                         ItemCondition condition,
                         ItemQuality quality,
                         float weight,
                         int baseValue,
                         int spCost,
                         int baseFoodValue) : base(id, ItemCategory.ConsumableFoodBasic, condition, quality, weight, baseValue, spCost, baseFoodValue)
    {

    }
}
