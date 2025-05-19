using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Conversations;

public class Dialog
{
    public Character Interlocutor { get; }
    public ConversationPage CurrentPage { get; private set; }

    public Dialog(Character interlocutor)
    {
        Interlocutor = interlocutor ?? throw new ArgumentNullException(nameof(interlocutor));
        CurrentPage = interlocutor.Conversation.HomePage;
    }

    public ConversationPage GetHomePage()
    {
        return Interlocutor.Conversation.HomePage;
    }

    public void SetPage(ConversationPage nextPage, EventBag eventBag)
    {
        CurrentPage = nextPage;
        eventBag.AddEvent(new ConversationPageChangedEvent(this, nextPage));
    }
}

