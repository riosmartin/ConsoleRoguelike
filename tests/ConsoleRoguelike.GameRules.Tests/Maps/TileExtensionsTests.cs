namespace ConsoleRoguelike.GameRules.Tests.Maps;

public class TileExtensionsTests
{
    private static readonly Tile[] NonWalkableTiles =
    {
        Tile.StoneWall, Tile.WoodenWall, Tile.CavernWall, Tile.DenseUnderbrush, Tile.Boulder, Tile.Water, Tile.BrickWall,
        Tile.CastleWall, Tile.Battlement, Tile.Hedge, Tile.LampPost, Tile.Counter, Tile.Table, Tile.Barrel,
        Tile.Bed, Tile.Anvil, Tile.Hearth, Tile.Cauldron, Tile.Statue, Tile.Banner, Tile.WeaponDisplay,
        Tile.ArmorDisplay, Tile.PotionShelf, Tile.WandDisplay, Tile.ScrollShelf, Tile.FoodDisplay, Tile.JewelDisplay, Tile.Crystal,
        Tile.Safe, Tile.ClosedDoor, Tile.ClosedWoodenDoor,
    };
    private static readonly Tile[] VisionBlockingTiles = { Tile.StoneWall, Tile.WoodenWall, Tile.CavernWall, Tile.BrickWall, Tile.CastleWall, Tile.Battlement, Tile.Door, Tile.WoodenDoor, Tile.ClosedDoor, Tile.ClosedWoodenDoor, Tile.DenseUnderbrush, Tile.Boulder };

    public static TheoryData<Tile> WalkableTiles()
    {
        TheoryData<Tile> data = new TheoryData<Tile>();
        foreach (Tile tile in Enum.GetValues<Tile>().Except(NonWalkableTiles))
        {
            data.Add(tile);
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(WalkableTiles))]
    public void IsWalkable_WalkableTile_ReturnsTrue(Tile tile)
    {
        Assert.True(tile.IsWalkable());
    }

    public static TheoryData<Tile> BlockingTiles()
    {
        TheoryData<Tile> data = new TheoryData<Tile>();
        foreach (Tile tile in NonWalkableTiles)
        {
            data.Add(tile);
        }
        return data;
    }

    [Fact]
    public void IsWalkable_GrassFloor_ReturnsTrue()
    {
        Assert.True(Tile.GrassFloor.IsWalkable());
    }

    [Theory]
    [MemberData(nameof(BlockingTiles))]
    public void IsWalkable_NonWalkableTile_ReturnsFalse(Tile tile)
    {
        Assert.False(tile.IsWalkable());
    }

    public static TheoryData<Tile> SeeThroughTiles()
    {
        TheoryData<Tile> data = new TheoryData<Tile>();
        foreach (Tile tile in Enum.GetValues<Tile>().Except(VisionBlockingTiles))
        {
            data.Add(tile);
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(SeeThroughTiles))]
    public void BlocksVision_SeeThroughTile_ReturnsFalse(Tile tile)
    {
        Assert.False(tile.BlocksVision());
    }

    [Theory]
    [InlineData(Tile.StoneWall)]
    [InlineData(Tile.WoodenWall)]
    [InlineData(Tile.CavernWall)]
    [InlineData(Tile.BrickWall)]
    [InlineData(Tile.CastleWall)]
    [InlineData(Tile.Battlement)]
    [InlineData(Tile.Door)]
    [InlineData(Tile.WoodenDoor)]
    [InlineData(Tile.ClosedDoor)]
    [InlineData(Tile.ClosedWoodenDoor)]
    [InlineData(Tile.DenseUnderbrush)]
    [InlineData(Tile.Boulder)]
    public void BlocksVision_OpaqueTile_ReturnsTrue(Tile tile)
    {
        Assert.True(tile.BlocksVision());
    }

    [Theory]
    [InlineData(Tile.CavernFloor, 14)]
    [InlineData(Tile.ForestFloor, 15)]
    [InlineData(Tile.CavernWall, 18)]
    [InlineData(Tile.Boulder, 49)]
    [InlineData(Tile.Passage, 64)]
    [InlineData(Tile.CavernEntrance, 65)]
    [InlineData(Tile.ForestEntrance, 66)]
    [InlineData(Tile.CastleEntrance, 67)]
    [InlineData(Tile.WoodenWall, 17)]
    [InlineData(Tile.BrickWall, 19)]
    [InlineData(Tile.CastleWall, 20)]
    [InlineData(Tile.Battlement, 21)]
    [InlineData(Tile.WoodenDoor, 32)]
    [InlineData(Tile.DenseUnderbrush, 48)]
    [InlineData(Tile.WoodenFloor, 80)]
    [InlineData(Tile.CobbledFloor, 87)]
    [InlineData(Tile.Hedge, 96)]
    [InlineData(Tile.Safe, 115)]
    public void Value_MatchesTheTilesetCell(Tile tile, int tilesetCell)
    {
        Assert.Equal(tilesetCell, (int)tile);
    }
}
