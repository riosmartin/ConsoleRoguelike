using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterGoldChangedEvent : Event
{
    public Character Character { get; }
    public int Delta { get; }

    public CharacterGoldChangedEvent(Character character, int delta)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Delta = delta;
    }
}