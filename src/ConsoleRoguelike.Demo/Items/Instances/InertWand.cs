using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class InertWand : BaseItem
{
    public InertWand(ItemCondition condition, ItemQuality quality) : base(Guid.NewGuid(), ItemCategory.Misc, condition, quality, 0.1f, 50)
    {

    }
}