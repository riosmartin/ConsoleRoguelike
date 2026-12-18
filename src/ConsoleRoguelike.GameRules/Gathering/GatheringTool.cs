using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Gathering;

public interface GatheringTool : Item
{
    public GatheringActivity GatheringActivity { get; }
    public int GatheringMaterialBonus { get; }
    public bool IsImprovisedGatheringTool { get; }
}
