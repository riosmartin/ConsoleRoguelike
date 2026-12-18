using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.GeneralTrader;

public class GeneralTraderConversationHomePage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>
    {
        new TradeConversationChoice(),
        new GeneralTraderStoryChoice(new GeneralTraderConversationStoryPage()),
        new ByeConversationChoice(),
    };

    public GeneralTraderConversationHomePage() : base(_choices)
    {
    }
}
