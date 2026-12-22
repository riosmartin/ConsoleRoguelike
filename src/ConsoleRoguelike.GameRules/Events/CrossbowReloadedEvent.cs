using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Events;

public record CrossbowReloadedEvent : Event
{
    public Character Character { get; }

    public CrossbowReloadedEvent(Character character)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
    }
}
