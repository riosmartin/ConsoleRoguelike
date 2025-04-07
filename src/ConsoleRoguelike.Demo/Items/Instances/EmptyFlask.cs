using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class EmptyFlask : BaseItem
{
    public EmptyFlask() : base(Guid.NewGuid(), ItemCategory.Misc, new ItemCondition(100), new ItemQuality(100), 0.05f, 10)
    {

    }
}