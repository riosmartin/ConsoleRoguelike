namespace ConsoleRoguelike.GameRules.Maps;

public enum Tile
{
    VoidFloor = 0,
    GrassFloor,
    StonePath,
    StoneFloor,
    Water,
    SlightRoad1,
    SlightRoad2,
    SlightRoad3,
    TiledFloor,
    Door,
    Signpost,
    FenceMiddle,
    FenceLeft,
    FenceRight,
    CavernFloor,
    ForestFloor,
    StoneWall = 16,
    WoodenWall,
    CavernWall,
    WoodenDoor = 32,
    Tree = 48,
    Boulder,
    Passage = 64,
    CavernEntrance,
    ForestEntrance,
    CastleEntrance,
}

public static class TileExtensions
{
    public static bool IsWalkable(this Tile tileType)
    {
        return tileType != Tile.StoneWall && tileType != Tile.CavernWall && tileType != Tile.Tree && tileType != Tile.Boulder && tileType != Tile.GrassFloor;
    }

    public static bool BlocksVision(this Tile tileType)
    {
        return tileType is Tile.StoneWall or Tile.WoodenWall or Tile.CavernWall or Tile.Door or Tile.WoodenDoor or Tile.Tree or Tile.Boulder;
    }
}