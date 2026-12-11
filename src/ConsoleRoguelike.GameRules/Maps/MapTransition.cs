namespace ConsoleRoguelike.GameRules.Maps;

/// <summary>
/// Where a transition tile leads to: a tile of another map, or of the same one (a teleport).
/// </summary>
public class MapTransition
{
    public TileMap DestinationMap { get; }
    public Point DestinationPosition { get; }

    public MapTransition(TileMap destinationMap, Point destinationPosition)
    {
        DestinationMap = destinationMap ?? throw new ArgumentNullException(nameof(destinationMap));

        if (!destinationMap.IsWalkable(destinationPosition))
            throw new ArgumentException($"The destination {destinationPosition} is not a walkable tile of the destination map");

        DestinationPosition = destinationPosition;
    }
}
