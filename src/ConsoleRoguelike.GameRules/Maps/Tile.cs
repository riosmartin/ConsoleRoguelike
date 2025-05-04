namespace ConsoleRoguelike.GameRules.Maps;

public enum Tile
{
    VoidFloor = 0,
    GrassFloor,
    StonePath,
    StoneFloor,
    Water,
    StoneWall = 16,
    WoodenWall,
    WoodenDoor = 32,
    Tree = 48,
}

public static class TileExtensions
{
    public static bool IsWalkable(this Tile tileType)
    {
        return tileType != Tile.StoneWall && tileType != Tile.Tree;
    }
}