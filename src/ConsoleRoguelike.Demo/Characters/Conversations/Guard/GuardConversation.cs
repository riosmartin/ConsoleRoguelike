using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Guard;

public class GuardConversation : Conversation
{
    public GuardConversation() : base(new GuardConversationHomePage())
    {

    }
}
