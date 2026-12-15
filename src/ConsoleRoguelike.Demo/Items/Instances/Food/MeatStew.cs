using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class MeatStew : BaseDish
{
    public MeatStew(Guid id,
                    ItemCondition condition,
                    ItemQuality quality) : base(id, condition, quality, 0.5f, 60, 25, 40)
    {

    }
}
