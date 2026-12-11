using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.Demo.Worlds;

/// <summary>
/// A place of a map to leave it from, and the tile next to it where the player arrives when coming back.
/// </summary>
public class MapExit
{
    public TileMap Map { get; }
    public Point Position { get; }
    public Point ArrivalPosition { get; }

    public MapExit(TileMap map, Point position, Point arrivalPosition)
    {
        Map = map ?? throw new ArgumentNullException(nameof(map));
        Position = position;
        ArrivalPosition = arrivalPosition;
    }

    /// <summary>
    /// Creates the transitions between both exits, each with the tile that shows it.
    /// </summary>
    public void ConnectWith(MapExit other, Tile tile, Tile otherTile)
    {
        Map.SetTile(Position.X, Position.Y, tile);
        other.Map.SetTile(other.Position.X, other.Position.Y, otherTile);
        Map.AddTransition(Position, new MapTransition(other.Map, other.ArrivalPosition));
        other.Map.AddTransition(other.Position, new MapTransition(Map, ArrivalPosition));
    }
}
