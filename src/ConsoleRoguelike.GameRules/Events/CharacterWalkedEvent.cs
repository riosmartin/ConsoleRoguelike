using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterWalkedEvent : Event
{
    public Character Character { get; }
    public Point PreviousPosition { get; }
    public Point NewPosition { get; }

    public CharacterWalkedEvent(Character character, Point previousPosition, Point newPosition)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        PreviousPosition = previousPosition;
        NewPosition = newPosition;
    }
}