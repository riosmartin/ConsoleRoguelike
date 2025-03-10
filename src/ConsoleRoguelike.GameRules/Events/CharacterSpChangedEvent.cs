using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterSpChangedEvent : Event
{
    public Character Character { get; }
    public int Delta { get; }
    public int NewValue { get; }

    public CharacterSpChangedEvent(Character character, int delta, int newValue)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Delta = delta;
        NewValue = newValue;
    }
}