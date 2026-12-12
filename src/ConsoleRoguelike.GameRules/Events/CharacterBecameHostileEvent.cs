using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterBecameHostileEvent : Event
{
    public Character Character { get; }
    public Character Target { get; }

    public CharacterBecameHostileEvent(Character character, Character target)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Target = target ?? throw new ArgumentNullException(nameof(target));
    }
}
