using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Wands;

public class InertWand : BaseItem
{
    public InertWand(Guid id,
                     ItemCondition condition,
                     ItemQuality quality) : base(id, ItemCategory.Misc, condition, quality, 0.1f, 50)
    {

    }
}