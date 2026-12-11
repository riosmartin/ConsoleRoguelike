namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// A motionless inhabitant that isn't a character, like a signpost.
/// </summary>
public class StaticInhabitant : TileInhabitant
{
    public Guid Id { get; } = Guid.NewGuid();
    public virtual bool BlocksVision => false;
    public bool AllowsItemBeneath => false;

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
/// A <see cref="StaticInhabitant"/> that can't be seen through.
/// </summary>
public class VisionBlockingInhabitant : StaticInhabitant
{
    public override bool BlocksVision => true;
}
