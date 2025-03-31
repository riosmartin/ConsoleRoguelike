using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class EmptyFlask : BaseItem
{
    public EmptyFlask(int currentCondition, int quality) : base(Guid.NewGuid(), ItemCategory.Misc, new ResourceI(currentCondition, 100), 0.1f, quality, 5)
    {

    }
}