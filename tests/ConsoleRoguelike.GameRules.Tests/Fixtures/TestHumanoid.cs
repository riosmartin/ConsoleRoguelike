namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// Minimal <see cref="BaseHumanoid"/> used to exercise humanoid, trader and stealable logic.
/// </summary>
public class TestHumanoid : BaseHumanoid
{
    public TestHumanoid(string name = "Test Humanoid", int maxHp = 100, Conversation conversation = null) : base(Guid.NewGuid(), name, maxHp, conversation)
    {

    }
}
