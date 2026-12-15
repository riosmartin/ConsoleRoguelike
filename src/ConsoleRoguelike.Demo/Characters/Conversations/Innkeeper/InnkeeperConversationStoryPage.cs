using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Innkeeper;

public class InnkeeperConversationStoryPage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new GoToHomeConversationChoice(),
    };
    public InnkeeperConversationStoryPage() : base(_choices)
    {

    }
}
