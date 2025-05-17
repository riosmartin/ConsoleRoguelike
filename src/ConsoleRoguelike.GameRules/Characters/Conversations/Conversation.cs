
namespace ConsoleRoguelike.GameRules.Characters.Conversations;

public class Conversation
{
    public List<ConversationPage> Pages { get; }

    public Conversation(List<ConversationPage> pages)
    {
        Pages = pages ?? throw new ArgumentNullException(nameof(pages));
    }

    public ConversationPage HomePage => Pages.First();

    public ConversationPage GetPage(string key)
    {
        return Pages.Single(x => x.PageKey == key);
    }

    
}

