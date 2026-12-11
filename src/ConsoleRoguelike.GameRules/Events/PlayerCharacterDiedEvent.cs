using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Events;

public record PlayerCharacterDiedEvent : Event
{
    public PlayerCharacter Character { get; }

    public PlayerCharacterDiedEvent(PlayerCharacter character)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
    }
}
