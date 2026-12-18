namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// Minimal <see cref="Creature"/> used to exercise the <see cref="BaseCharacter"/> logic in isolation.
/// </summary>
public class TestCreature : Creature
{
    /// <summary>
    /// Decides the creature's actions. By default it has no action, which makes the engine stop and wait.
    /// </summary>
    public Func<World, CharacterAction> ActionProvider { get; set; } = _ => null;
    public int GetActionCalls { get; private set; }
    /// <summary>
    /// Makes the creature die when its turn ends, as a lasting effect would.
    /// </summary>
    public bool DiesAtTheEndOfItsTurn { get; set; }

    public TestCreature(string name = "Test Creature", int maxHp = 100) : base(Guid.NewGuid(), name, maxHp)
    {

    }

    public override CharacterAction GetAction(World world)
    {
        GetActionCalls++;
        return ActionProvider(world);
    }

    public override void EndTurn(World world, EventBag eventBag)
    {
        if (DiesAtTheEndOfItsTurn)
            Die(world, eventBag);

        base.EndTurn(world, eventBag);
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
