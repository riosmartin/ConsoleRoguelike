using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.FoodVendor;

public class FoodVendorConversationHomePage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new TradeConversationChoice(),
        new FoodVendorStoryChoice(new FoodVendorConversationStoryPage()),
        new ByeConversationChoice()
    };
    public FoodVendorConversationHomePage() : base(_choices)
    {

    }
}
