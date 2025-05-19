
namespace ConsoleRoguelike.GameRules.Characters.Conversations;

public class Conversation
{
    public List<ConversationPage> Pages { get; }

    public Conversation(List<ConversationPage> pages)
    {
        Pages = pages ?? throw new ArgumentNullException(nameof(pages));
    }

    public ConversationPage HomePage => Pages.First();

    public bool ContainsPage(ConversationPage page)
    {
        return Pages.Contains(page);
    }
}

