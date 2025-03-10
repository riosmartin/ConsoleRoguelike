using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterDiedEvent : Event
{
    public Character Character { get; }

    public CharacterDiedEvent(Character character)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
    }
}