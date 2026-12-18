using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Gathering;

namespace ConsoleRoguelike.Demo.Inhabitants.Resources;

public class TinVein : BaseResourceNode
{
    public TinVein(Guid id) : base(id, GatheringActivity.Mining, typeof(TinOre))
    {
    }
}
