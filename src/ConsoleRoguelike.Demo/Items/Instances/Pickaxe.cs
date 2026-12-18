using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Tools;
using ConsoleRoguelike.GameRules.Gathering;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class Pickaxe : BaseGatheringTool
{
    public Pickaxe(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, material, GatheringActivity.Mining, 1.5f, 32)
    {
    }
}
