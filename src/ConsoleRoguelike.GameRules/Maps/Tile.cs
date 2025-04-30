namespace ConsoleRoguelike.GameRules.Maps;

public enum Tile
{
    StoneWall,
    Grass,
    Tree,
    StoneFloor
}

public static class TileMethods
{
    public static bool IsWalkable(this Tile tileType)
    {
        return tileType != Tile.StoneWall && tileType != Tile.Tree;
    }
}