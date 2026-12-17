namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// A <see cref="TestPlayer"/> that counts the turns it ends.
/// </summary>
public class TurnCountingPlayer : TestPlayer
{
    public int EndedTurns { get; private set; }

    public TurnCountingPlayer(string name = "Test Player", int maxHp = 100) : base(name, maxHp)
    {

    }

    public override void EndTurn(World world, EventBag eventBag)
    {
        EndedTurns++;
        base.EndTurn(world, eventBag);
    }
}
