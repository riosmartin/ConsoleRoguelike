using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Gathering;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Inhabitants.Resources;

public abstract class BaseResourceNode : ResourceNode, Restorable
{
    public Guid Id { get; }
    public GatheringActivity GatheringActivity { get; }
    public Type ProductType { get; }
    public bool BlocksVision { get; }
    public bool AllowsItemBeneath => false;

    protected BaseResourceNode(Guid id, GatheringActivity activity, Type productType, bool blocksVision = false)
    {
        Id = id;
        GatheringActivity = activity;
        ProductType = productType;
        BlocksVision = blocksVision;
    }

    public Item CreateResource(int quality)
    {
        return (Item)Activator.CreateInstance(ProductType, Guid.NewGuid(), new ItemCondition(100), new ItemQuality(quality));
    }

    public bool CanBeAttacked() => false;
    public AttackResult ReceiveAttack(Attack attack, World world, EventBag eventBag) => AttackResult.Ignored;
    public int GetResistance(Resistance resistance) => 0;

    public void CaptureState(StateWriter writer)
    {
    }

    public void RestoreState(StateReader reader)
    {
    }
}
