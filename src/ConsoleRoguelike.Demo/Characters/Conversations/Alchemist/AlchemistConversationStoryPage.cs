using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Alchemist;

public class AlchemistConversationStoryPage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new GoToHomeConversationChoice(),
    };
    public AlchemistConversationStoryPage() : base(_choices)
    {

    }
}
