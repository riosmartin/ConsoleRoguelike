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

    public string GetHomePageKey()
    {
        return Interlocutor.Conversation.HomePage.PageKey;
    }

    public void SetPage(string pageKey, EventBag eventBag)
    {
        CurrentPage = Interlocutor.Conversation.GetPage(pageKey);
        eventBag.AddEvent(new ConversationPageChangedEvent(this, CurrentPage));
    }
}

