using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class EmptyFlask : BaseItem
{
    public EmptyFlask() : base(Guid.NewGuid(), ItemCategory.Misc, new ResourceI(100, 100), 100, 0.05f, 10)
    {

    }
}