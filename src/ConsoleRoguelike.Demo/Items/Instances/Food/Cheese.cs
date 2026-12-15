using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class Cheese : BaseFoodBasic
{
    public Cheese(Guid id,
                  ItemCondition condition,
                  ItemQuality quality) : base(id, condition, quality, 0.2f, 20, 25, 8)
    {

    }
}
