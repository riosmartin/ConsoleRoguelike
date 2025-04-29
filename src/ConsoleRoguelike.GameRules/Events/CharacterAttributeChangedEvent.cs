using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Attributes;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterAttributeChangedEvent : Event
{
    public Character Character { get; }
    public CharacterAttribute Attribute { get; }
    public int Delta { get; }

    public CharacterAttributeChangedEvent(Character character, CharacterAttribute attribute, int delta)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Attribute = attribute;
        Delta = delta;
    }
}