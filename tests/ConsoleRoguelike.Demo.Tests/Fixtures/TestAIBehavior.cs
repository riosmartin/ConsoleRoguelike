namespace ConsoleRoguelike.Demo.Tests.Fixtures;

/// <summary>
/// An AI behavior that always returns the same action and counts its calls.
/// </summary>
public class TestAIBehavior : AIBehavior
{
    private readonly CharacterAction _action;
    public int GetActionCalls { get; private set; }
    public int PlayerLeftMapCalls { get; private set; }

    public TestAIBehavior(CharacterAction action)
    {
        _action = action;
    }

    public CharacterAction GetAction(Character performer, World world)
    {
        GetActionCalls++;
        return _action;
    }

    public void OnPlayerLeftMap()
    {
        PlayerLeftMapCalls++;
    }
}
