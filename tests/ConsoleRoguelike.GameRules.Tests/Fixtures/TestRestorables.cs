using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// A restorable inhabitant whose constructor needs another entity (its partner) and a label, and that keeps a counter only
/// <see cref="RestoreState"/> sets. Two statues that are each other's partner can't be created again.
/// </summary>
public class TestStatue : TileInhabitant, Restorable
{
    public Guid Id { get; }
    public string Label { get; }
    public TestStatue Partner { get; set; }
    public int Counter { get; set; }
    public bool BlocksVision => false;
    public bool AllowsItemBeneath => true;

    public TestStatue(Guid id, string label, TestStatue partner = null)
    {
        Id = id;
        Label = label;
        Partner = partner;
    }

    public void CaptureState(StateWriter writer)
    {
        writer.Write("label", Label);
        writer.Write("partner", Partner);
        writer.Write("counter", Counter);
    }

    public void RestoreState(StateReader reader)
    {
        Counter = reader.Read<int>("counter");
    }

    public bool CanBeAttacked()
    {
        return false;
    }

    public AttackResult ReceiveAttack(Attack attack, World world, EventBag eventBag)
    {
        return AttackResult.Ignored;
    }

    public int GetResistance(Resistance resistance)
    {
        return 0;
    }
}

/// <summary>
/// A value object whose constructor parameters don't match its properties, so it can't be captured.
/// </summary>
public class UncapturableValue
{
    public int Stored { get; }

    public UncapturableValue(int input)
    {
        Stored = input;
    }
}
