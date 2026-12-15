using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Scrolls;

public class BlankScroll : BaseScroll
{
    public BlankScroll(Guid id,
                       ItemCondition condition,
                       ItemQuality quality) : base(id, ItemCategory.ScrollBlank, condition, quality, 20)
    {

    }
}
