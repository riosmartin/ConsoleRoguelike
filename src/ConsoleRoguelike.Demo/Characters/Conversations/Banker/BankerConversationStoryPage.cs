using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Banker;

public class BankerConversationStoryPage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new GoToHomeConversationChoice(),
    };
    public BankerConversationStoryPage() : base(_choices)
    {

    }
}
