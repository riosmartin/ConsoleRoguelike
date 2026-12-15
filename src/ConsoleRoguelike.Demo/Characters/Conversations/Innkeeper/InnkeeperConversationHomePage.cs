using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Innkeeper;

public class InnkeeperConversationHomePage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new TradeConversationChoice(),
        new RestConversationChoice(),
        new InnkeeperStoryChoice(new InnkeeperConversationStoryPage()),
        new ByeConversationChoice(),
    };
    public InnkeeperConversationHomePage() : base(_choices)
    {

    }
}
