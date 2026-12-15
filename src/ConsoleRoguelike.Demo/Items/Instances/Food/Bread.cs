using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class Bread : BaseFoodBasic
{
    public Bread(Guid id,
                 ItemCondition condition,
                 ItemQuality quality) : base(id, condition, quality, 0.2f, 20, 25, 8)
    {

    }
}
