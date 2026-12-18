using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Gathering;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Demo.Items.Tools;

public abstract class BaseGatheringTool : BaseItem, MadeOfMaterial, GatheringTool
{
    public Material Material { get; }
    public GatheringActivity GatheringActivity { get; }
    public int GatheringMaterialBonus => Material.GetGatheringBonus();
    public bool IsImprovisedGatheringTool => false;

    protected BaseGatheringTool(Guid id, ItemCondition condition, ItemQuality quality, Material material,
                                GatheringActivity activity, float weight, int baseValue)
        : base(id, ItemCategory.Tool, condition, quality, weight, (int)(baseValue * material.GetMaterialMultiplier()))
    {
        Material = material;
        GatheringActivity = activity;
    }

    public override void CaptureState(StateWriter writer)
    {
        base.CaptureState(writer);
        writer.Write("material", Material);
    }
}
