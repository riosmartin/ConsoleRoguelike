using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items;

/// <summary>
/// The best food.
/// </summary>
public abstract class BaseDish : BaseFood
{
    public BaseDish(Guid id,
                    ItemCondition condition,
                    ItemQuality quality,
                    float weight,
                    int baseValue,
                    int spCost,
                    int baseFoodValue) : base(id, ItemCategory.ConsumableDish, condition, quality, weight, baseValue, spCost, baseFoodValue)
    {

    }
}
