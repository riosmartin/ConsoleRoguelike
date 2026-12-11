namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// Minimal <see cref="PlayerCharacter"/>: it acts only when an action is queued with SetNextAction.
/// </summary>
public class TestPlayer : PlayerCharacter
{
    public TestPlayer(string name = "Test Player", int maxHp = 100, int maxSp = 100) : base(Guid.NewGuid(), name, maxHp, maxSp)
    {

    }
}
