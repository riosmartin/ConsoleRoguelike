using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterResourceMaxValueChangedEvent : Event
{
    public Character Character { get; }
    public CharacterResource Attribute { get; }
    public int Delta { get; }

    public CharacterResourceMaxValueChangedEvent(Character character, CharacterResource attribute, int delta)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Attribute = attribute;
        Delta = delta;
    }
}