using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.FoodVendor;

public class FoodVendorConversationStoryPage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new GoToHomeConversationChoice(),
    };
    public FoodVendorConversationStoryPage() : base(_choices)
    {

    }
}
