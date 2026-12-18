using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Gathering;

namespace ConsoleRoguelike.Demo.Inhabitants.Resources;

public class CopperVein : BaseResourceNode
{
    public CopperVein(Guid id) : base(id, GatheringActivity.Mining, typeof(CopperOre))
    {
    }
}
