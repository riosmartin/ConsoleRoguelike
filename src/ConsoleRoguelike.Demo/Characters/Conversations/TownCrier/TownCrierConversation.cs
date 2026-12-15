using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.TownCrier;

public class TownCrierConversation : Conversation
{
    public TownCrierConversation() : base(new TownCrierConversationHomePage())
    {

    }
}
