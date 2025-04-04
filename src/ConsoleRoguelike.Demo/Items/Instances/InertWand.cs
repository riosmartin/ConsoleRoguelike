using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class InertWand : BaseItem
{
    public InertWand(int currentCondition, int quality) : base(Guid.NewGuid(), ItemCategory.Misc, new ResourceI(currentCondition, 100), quality, 0.1f, 50)
    {

    }
}