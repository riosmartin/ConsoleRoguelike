using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class CopperOre : BaseItem, RawMineral
{
    public CopperOre(Guid id, ItemCondition condition, ItemQuality quality)
        : base(id, ItemCategory.Misc, condition, quality, 0.5f, 6)
    {
    }
}
