using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Gathering;

namespace ConsoleRoguelike.Demo.Inhabitants.Resources;

public class CoalVein : BaseResourceNode
{
    public CoalVein(Guid id) : base(id, GatheringActivity.Mining, typeof(Coal))
    {
    }
}
