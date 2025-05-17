using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.GameRules.Events;

public record ConversationChoiceExecutedEvent : Event
{
    public Dialog Dialog { get; }
    public ConversationChoice Choice { get; }

    public ConversationChoiceExecutedEvent(Dialog dialog, ConversationChoice choice)
    {
        Dialog = dialog ?? throw new ArgumentNullException(nameof(dialog));
        Choice = choice ?? throw new ArgumentNullException(nameof(choice));
    }
}