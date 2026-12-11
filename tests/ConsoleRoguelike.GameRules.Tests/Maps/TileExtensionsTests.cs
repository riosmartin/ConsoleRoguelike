namespace ConsoleRoguelike.GameRules.Tests.Maps;

public class TileExtensionsTests
{
    private static readonly Tile[] NonWalkableTiles = { Tile.StoneWall, Tile.Tree, Tile.GrassFloor };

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
    [InlineData(Tile.Tree)]
    [InlineData(Tile.GrassFloor)]
    public void IsWalkable_NonWalkableTile_ReturnsFalse(Tile tile)
    {
        Assert.False(tile.IsWalkable());
    }
}
