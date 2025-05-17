using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.GameRules.Events;

public record ConversationPageChangedEvent : Event
{
    public Dialog Dialog { get; }
    public ConversationPage NewPage { get; }
    
    public ConversationPageChangedEvent(Dialog dialog, ConversationPage newPage)
    {
        Dialog = dialog ?? throw new ArgumentNullException(nameof(dialog));
        NewPage = newPage ?? throw new ArgumentNullException(nameof(newPage));
    }
}