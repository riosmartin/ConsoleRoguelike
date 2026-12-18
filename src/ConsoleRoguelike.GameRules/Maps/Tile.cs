using ConsoleRoguelike.GameRules.Crafting;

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
    BrickWall,
    CastleWall,
    Battlement,
    WoodenDoor = 32,
    ClosedDoor,
    ClosedWoodenDoor,
    DenseUnderbrush = 48,
    Boulder,
    Passage = 64,
    CavernEntrance,
    ForestEntrance,
    CastleEntrance,
    WoodenFloor = 80,
    Bridge,
    RedFlowers,
    YellowFlowers,
    Rug,
    Crops,
    DirtRoad,
    CobbledFloor,
    Hedge = 96,
    LampPost,
    Counter,
    Table,
    Barrel,
    Bed,
    Anvil,
    Hearth,
    Cauldron,
    Statue,
    Banner,
    WeaponDisplay,
    ArmorDisplay,
    PotionShelf,
    WandDisplay,
    ScrollShelf,
    FoodDisplay,
    JewelDisplay,
    Crystal,
    Safe,
}

public static class TileExtensions
{
    public static bool IsWalkable(this Tile tileType)
    {
        return tileType is not (Tile.StoneWall or Tile.WoodenWall or Tile.CavernWall or Tile.BrickWall or Tile.CastleWall or Tile.Battlement
                                or Tile.DenseUnderbrush or Tile.Boulder or Tile.Water
                                or Tile.Hedge or Tile.LampPost or Tile.Counter or Tile.Table or Tile.Barrel or Tile.Bed or Tile.Anvil
                                or Tile.Hearth or Tile.Cauldron or Tile.Statue or Tile.Banner or Tile.WeaponDisplay or Tile.ArmorDisplay
                                or Tile.PotionShelf or Tile.WandDisplay or Tile.ScrollShelf or Tile.FoodDisplay or Tile.JewelDisplay
                                or Tile.Crystal or Tile.Safe or Tile.ClosedDoor or Tile.ClosedWoodenDoor);
    }

    public static bool BlocksVision(this Tile tileType)
    {
        return tileType is Tile.StoneWall or Tile.WoodenWall or Tile.CavernWall or Tile.BrickWall or Tile.CastleWall or Tile.Battlement or Tile.Door or Tile.WoodenDoor or Tile.ClosedDoor or Tile.ClosedWoodenDoor or Tile.DenseUnderbrush or Tile.Boulder;
    }

    public static bool Provides(this Tile tileType, CraftingSource source)
    {
        return source switch
        {
            CraftingSource.Fire => tileType is Tile.Hearth,
            CraftingSource.Water => tileType is Tile.Water,
            CraftingSource.Anvil => tileType is Tile.Anvil,
            _ => false,
        };
    }
}
