using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Gathering;

namespace ConsoleRoguelike.Demo.Inhabitants.Resources;

public class Tree : BaseResourceNode
{
    public Tree(Guid id) : base(id, GatheringActivity.Woodcutting, typeof(WoodLog), true)
    {
    }
}
