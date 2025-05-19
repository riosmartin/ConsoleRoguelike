using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Blacksmith;

public class BlacksmithConversation : Conversation
{
    private static readonly List<ConversationPage> _pages = new List<ConversationPage>()
    {
        new BlacksmithConversationHomePage(),
    };

    public BlacksmithConversation() : base(_pages)
    {

    }
}

