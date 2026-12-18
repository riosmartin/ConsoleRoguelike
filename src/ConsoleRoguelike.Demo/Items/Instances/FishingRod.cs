using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Tools;
using ConsoleRoguelike.GameRules.Gathering;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class FishingRod : BaseGatheringTool
{
    public FishingRod(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, material, GatheringActivity.Fishing, 0.5f, 28)
    {
    }
}
