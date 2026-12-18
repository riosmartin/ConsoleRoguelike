namespace ConsoleRoguelike.Demo.Tests.Fixtures;

/// <summary>
/// A non-humanoid character, used where Demo code must reject characters that are not humanoids.
/// </summary>
public class TestCreature : Creature
{
    public TestCreature() : base(Guid.NewGuid(), "Test Creature", 100)
    {

    }

    public override CharacterAction GetAction(World world)
    {
        return null;
    }

    public override List<Attack> GetMeleeAttacks(Attackable target)
    {
        return new List<Attack>();
    }

    public override List<Attack> GetRangedAttacks(Attackable target, int distance)
    {
        return new List<Attack>();
    }

    protected override void OnBeforeDying(World world, EventBag eventBag)
    {

    }
}
