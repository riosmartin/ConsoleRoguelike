using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.MagicMerchant;

public class MagicMerchantConversationHomePage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new TradeConversationChoice(),
        new MagicMerchantStoryChoice(new MagicMerchantConversationStoryPage()),
        new ByeConversationChoice()
    };
    public MagicMerchantConversationHomePage() : base(_choices)
    {

    }
}
