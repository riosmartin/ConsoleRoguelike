using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Ammunition;

public class Arrow : BaseItem
{
    public Arrow(Guid id, ItemCondition condition, ItemQuality quality) : base(id, ItemCategory.Ammunition, condition, quality, 0.02f, 1)
    {

    }
}
