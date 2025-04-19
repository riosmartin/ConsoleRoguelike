using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class EmptyFlask : BaseItem
{
    public EmptyFlask(Guid id,
                      ItemCondition itemCondition,
                      ItemQuality itemQuality) : base(id, ItemCategory.Misc, itemCondition, itemQuality, 0.05f, 10)
    {

    }
}