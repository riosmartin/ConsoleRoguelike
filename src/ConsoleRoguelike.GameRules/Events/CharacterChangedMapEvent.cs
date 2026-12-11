using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterChangedMapEvent : Event
{
    public Character Character { get; }
    public TileMap PreviousMap { get; }
    public TileMap NewMap { get; }
    public Point NewPosition { get; }

    public CharacterChangedMapEvent(Character character, TileMap previousMap, TileMap newMap, Point newPosition)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        PreviousMap = previousMap ?? throw new ArgumentNullException(nameof(previousMap));
        NewMap = newMap ?? throw new ArgumentNullException(nameof(newMap));
        NewPosition = newPosition;
    }
}
