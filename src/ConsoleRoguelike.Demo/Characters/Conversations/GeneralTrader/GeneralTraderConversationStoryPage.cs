using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.GeneralTrader;

public class GeneralTraderConversationStoryPage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>
    {
        new GoToHomeConversationChoice(),
    };

    public GeneralTraderConversationStoryPage() : base(_choices)
    {
    }
}
