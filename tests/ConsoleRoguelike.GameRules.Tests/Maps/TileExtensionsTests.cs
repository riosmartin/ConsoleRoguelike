namespace ConsoleRoguelike.GameRules.Tests.Maps;

public class TileExtensionsTests
{
    private static readonly Tile[] NonWalkableTiles = { Tile.StoneWall, Tile.CavernWall, Tile.Tree, Tile.Boulder, Tile.GrassFloor };
    private static readonly Tile[] VisionBlockingTiles = { Tile.StoneWall, Tile.WoodenWall, Tile.CavernWall, Tile.Door, Tile.WoodenDoor, Tile.Tree, Tile.Boulder };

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

    [Theory]
    [InlineData(Tile.StoneWall)]
    [InlineData(Tile.CavernWall)]
    [InlineData(Tile.Tree)]
    [InlineData(Tile.Boulder)]
    [InlineData(Tile.GrassFloor)]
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
    [InlineData(Tile.Door)]
    [InlineData(Tile.WoodenDoor)]
    [InlineData(Tile.Tree)]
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
    public void Value_MatchesTheTilesetCell(Tile tile, int tilesetCell)
    {
        Assert.Equal(tilesetCell, (int)tile);
    }
}
