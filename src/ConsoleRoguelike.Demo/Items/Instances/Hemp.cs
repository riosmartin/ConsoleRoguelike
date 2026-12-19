using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class Hemp : BaseItem
{
    public Hemp(Guid id, ItemCondition condition, ItemQuality quality)
        : base(id, ItemCategory.Misc, condition, quality, 0.4f, 5) { }
}