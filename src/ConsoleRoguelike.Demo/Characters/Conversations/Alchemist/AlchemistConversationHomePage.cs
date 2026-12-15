using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Alchemist;

public class AlchemistConversationHomePage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new TradeConversationChoice(),
        new AlchemistStoryChoice(new AlchemistConversationStoryPage()),
        new ByeConversationChoice()
    };
    public AlchemistConversationHomePage() : base(_choices)
    {

    }
}
