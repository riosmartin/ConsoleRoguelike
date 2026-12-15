using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Banker;

public class BankerConversationHomePage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new StashConversationChoice(),
        new BankerStoryChoice(new BankerConversationStoryPage()),
        new ByeConversationChoice(),
    };
    public BankerConversationHomePage() : base(_choices)
    {

    }
}
