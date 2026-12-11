using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterTeleportedEvent : Event
{
    public Character Character { get; }
    public Point PreviousPosition { get; }
    public Point NewPosition { get; }

    public CharacterTeleportedEvent(Character character, Point previousPosition, Point newPosition)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        PreviousPosition = previousPosition;
        NewPosition = newPosition;
    }
}
