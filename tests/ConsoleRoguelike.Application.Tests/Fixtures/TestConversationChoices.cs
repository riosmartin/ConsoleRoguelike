namespace ConsoleRoguelike.Application.Tests.Fixtures;

public class TestConversationChoice : ConversationChoice
{
    public bool ChangesWorld => true;

    public void Execute(Dialog dialog, World world, EventBag eventBag)
    {

    }
}

public class DerivedTestConversationChoice : TestConversationChoice
{

}

public class UnrelatedTestConversationChoice : ConversationChoice
{
    public bool ChangesWorld => true;

    public void Execute(Dialog dialog, World world, EventBag eventBag)
    {

    }
}
