using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Ammunition;

public class Bolt : BaseItem
{
    public Bolt(Guid id, ItemCondition condition, ItemQuality quality) : base(id, ItemCategory.Ammunition, condition, quality, 0.04f, 2)
    {

    }
}
