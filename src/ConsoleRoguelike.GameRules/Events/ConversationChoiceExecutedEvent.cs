using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.GameRules.Events;

public record ConversationChoiceExecutedEvent : Event
{
    public Character Character { get; }
    public Dialog Dialog { get; }
    public ConversationChoice Choice { get; }

    public ConversationChoiceExecutedEvent(Character character, Dialog dialog, ConversationChoice choice)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Dialog = dialog ?? throw new ArgumentNullException(nameof(dialog));
        Choice = choice ?? throw new ArgumentNullException(nameof(choice));
    }
}