namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

public class TestConversationChoice : ConversationChoice
{
    public int ExecutionCount { get; private set; }

    public bool ChangesWorld => true;

    public void Execute(Dialog dialog, World world, EventBag eventBag)
    {
        ExecutionCount++;
    }
}
