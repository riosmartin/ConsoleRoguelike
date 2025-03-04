namespace ConsoleRoguelike.GameRules.Maps;

public enum Tile
{
    Wall,
    Grass,
    Tree,
    StoneFloor
}

public static class TileMethods
{
    public static bool IsWalkable(this Tile tileType)
    {
        return tileType != Tile.Wall && tileType != Tile.Tree;
    }
}