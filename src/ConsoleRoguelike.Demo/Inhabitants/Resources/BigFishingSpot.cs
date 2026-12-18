using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Gathering;

namespace ConsoleRoguelike.Demo.Inhabitants.Resources;

public class BigFishingSpot : BaseResourceNode
{
    public BigFishingSpot(Guid id) : base(id, GatheringActivity.Fishing, typeof(BigFish))
    {
    }
}
