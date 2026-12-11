using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Maps;

//In the same order as PointExtensions.OrthogonalDirections.
public enum MapBorder
{
    North = 0,
    East,
    South,
    West,
}

public static class MapBorderExtensions
{
    /// <summary>
    /// Direction to walk in to leave the map through the border.
    /// </summary>
    public static Point GetDirection(this MapBorder border)
    {
        return PointExtensions.OrthogonalDirections[(int)border];
    }

    public static MapBorder GetOpposite(this MapBorder border)
    {
        return border switch
        {
            MapBorder.North => MapBorder.South,
            MapBorder.East => MapBorder.West,
            MapBorder.South => MapBorder.North,
            MapBorder.West => MapBorder.East,
            _ => throw new Exception("Invalid map border detected"),
        };
    }
}
