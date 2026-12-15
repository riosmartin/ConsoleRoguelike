using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BaseDrink : BaseFood
{
    public BaseDrink(Guid id,
                     ItemCondition condition,
                     ItemQuality quality,
                     float weight,
                     int baseValue,
                     int spCost,
                     int baseFoodValue) : base(id, ItemCategory.ConsumableDrink, condition, quality, weight, baseValue, spCost, baseFoodValue)
    {

    }
}
