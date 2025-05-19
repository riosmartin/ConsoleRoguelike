using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Blacksmith;

public class BlacksmithConversationHomePage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new TradeConversationChoice(),
        new BlacksmithStoryChoice(new BlacksmithConversationStoryPage()),
        new ByeConversationChoice()
    };
    public BlacksmithConversationHomePage() : base(_choices)
    {

    }
}

