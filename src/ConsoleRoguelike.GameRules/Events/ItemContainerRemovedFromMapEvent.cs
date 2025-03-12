using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.Events;

public record ItemContainerRemovedFromMapEvent : Event
{
    public TileMap TileMap { get; }
    public Point Position { get; }

    public ItemContainerRemovedFromMapEvent(TileMap tileMap, Point position)
    {
        TileMap = tileMap ?? throw new ArgumentNullException(nameof(tileMap));
        Position = position;
    }
}