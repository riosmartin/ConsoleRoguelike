using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class WoodLog : BaseItem
{
    public WoodLog(Guid id,
                   ItemCondition condition,
                   ItemQuality quality) : base(id, ItemCategory.Misc, condition, quality, 1f, 5)
    {

    }
}
