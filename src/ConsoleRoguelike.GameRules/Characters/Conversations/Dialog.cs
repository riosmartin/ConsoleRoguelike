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

    public void SetPage(ConversationPage nextPage, EventBag eventBag)
    {
        if (!Interlocutor.Conversation.ContainsPage(nextPage))
            throw new ArgumentException($"Page {nextPage.GetType().Name} not found on {Interlocutor.Conversation.GetType()} conversation");
        CurrentPage = nextPage;
        eventBag.AddEvent(new ConversationPageChangedEvent(this, nextPage));
    }
}

