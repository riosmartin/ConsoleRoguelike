using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BaseScroll : BaseItem
{
    public BaseScroll(Guid id,
                      ItemCategory category,
                      ItemCondition condition,
                      ItemQuality quality,
                      int baseValue) : base(id, category, condition, quality, 0.05f, baseValue)
    {

    }
}
