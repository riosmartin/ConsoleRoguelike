namespace ConsoleRoguelike.Application.Tests.Fixtures;

public class TestConversationPage : ConversationPage
{
    public TestConversationPage() : base(new List<ConversationChoice>())
    {

    }
}

public class DerivedTestConversationPage : TestConversationPage
{

}
