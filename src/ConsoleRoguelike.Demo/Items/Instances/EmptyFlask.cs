using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class EmptyFlask : BaseItem
{
    public EmptyFlask(Guid id,
                      ItemCondition condition,
                      ItemQuality quality) : base(id, ItemCategory.Misc, condition, quality, 0.05f, 10)
    {

    }
}