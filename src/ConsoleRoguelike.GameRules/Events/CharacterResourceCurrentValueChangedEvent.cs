using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterResourceCurrentValueChangedEvent : Event
{
    public Character Character { get; }
    public CharacterResource Attribute { get; }
    public int Delta { get; }

    public CharacterResourceCurrentValueChangedEvent(Character character, CharacterResource attribute, int delta)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Attribute = attribute;
        Delta = delta;
    }
}