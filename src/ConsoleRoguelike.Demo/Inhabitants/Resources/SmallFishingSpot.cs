using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Gathering;

namespace ConsoleRoguelike.Demo.Inhabitants.Resources;

public class SmallFishingSpot : BaseResourceNode
{
    public SmallFishingSpot(Guid id) : base(id, GatheringActivity.Fishing, typeof(SmallFish))
    {
    }
}
