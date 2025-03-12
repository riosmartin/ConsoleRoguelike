using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.Events;

public record ItemContainerAddedToMapEvent : Event
{
    public TileMap TileMap { get; }
    public Point Position { get; }
    public ItemContainer ItemContainer { get; }

    public ItemContainerAddedToMapEvent(TileMap tileMap, Point position, ItemContainer itemContainer)
    {
        TileMap = tileMap ?? throw new ArgumentNullException(nameof(tileMap));
        Position = position;
        ItemContainer = itemContainer ?? throw new ArgumentNullException(nameof(itemContainer));
    }
}