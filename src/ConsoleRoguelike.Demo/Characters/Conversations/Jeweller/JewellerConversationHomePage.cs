using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Jeweller;

public class JewellerConversationHomePage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new TradeConversationChoice(),
        new JewellerStoryChoice(new JewellerConversationStoryPage()),
        new ByeConversationChoice()
    };
    public JewellerConversationHomePage() : base(_choices)
    {

    }
}
