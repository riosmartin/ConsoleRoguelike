using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class Coal : BaseItem, RawMineral
{
    public Coal(Guid id, ItemCondition condition, ItemQuality quality)
        : base(id, ItemCategory.Misc, condition, quality, 0.5f, 5)
    {
    }
}
