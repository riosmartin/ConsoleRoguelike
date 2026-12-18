using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.GeneralTrader;

public class GeneralTraderConversation : Conversation
{
    public GeneralTraderConversation() : base(new GeneralTraderConversationHomePage())
    {
    }
}
