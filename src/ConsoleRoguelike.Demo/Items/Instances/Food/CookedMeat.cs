using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class CookedMeat : BaseFoodBasic
{
    public CookedMeat(Guid id,
                      ItemCondition condition,
                      ItemQuality quality) : base(id, condition, quality, 0.15f, 30, 25, 15)
    {

    }
}
