using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Gathering;

namespace ConsoleRoguelike.Demo.Inhabitants.Resources;

public class IronVein : BaseResourceNode
{
    public IronVein(Guid id) : base(id, GatheringActivity.Mining, typeof(IronOre))
    {
    }
}
