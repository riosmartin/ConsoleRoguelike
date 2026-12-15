using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.FoodVendor;

public class FoodVendorConversation : Conversation
{
    public FoodVendorConversation() : base(new FoodVendorConversationHomePage())
    {

    }
}
