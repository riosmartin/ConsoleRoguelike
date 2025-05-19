using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Blacksmith;

public class BlacksmithConversationStoryPage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new GoToHomeConversationChoice(),
    };
    public BlacksmithConversationStoryPage() : base(_choices)
    {

    }
}

