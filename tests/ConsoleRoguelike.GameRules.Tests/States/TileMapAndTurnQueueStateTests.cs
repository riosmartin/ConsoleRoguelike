namespace ConsoleRoguelike.GameRules.Tests.States;

/// <summary>
/// The parts of maps and turn queues that only captures use: map ids, restoring the visibility and the turn queue.
/// </summary>
public class TileMapAndTurnQueueStateTests
{
    [Fact]
    public void TileMap_HasTheGivenIdOrANewOne()
    {
        Guid id = Guid.NewGuid();

        Assert.Equal(id, new TileMap(id, new Tile[2, 2]).Id);
        Assert.NotEqual(new TileMap(new Tile[2, 2]).Id, new TileMap(new Tile[2, 2]).Id);
    }

    [Fact]
    public void RestoreVisibility_OfAnotherSize_Throws()
    {
        Assert.Throws<ArgumentException>(() => new TileMap(new Tile[2, 2]).RestoreVisibility(new TileVisibility[3, 2], new HashSet<Point>()));
    }

    [Fact]
    public void RestoreVisibility_ThenSeeingOtherTiles_TheOnesSeenBeforeBecomeExplored()
    {
        TileMap map = new TileMap(new Tile[2, 2]);
        TileVisibility[,] visibility = new TileVisibility[2, 2];
        visibility[0, 0] = TileVisibility.Visible;
        map.RestoreVisibility(visibility, new HashSet<Point> { new Point(0, 0) });

        map.SetVisibleTiles(new HashSet<Point> { new Point(1, 1) });

        Assert.Equal(TileVisibility.Explored, map.GetVisibility(new Point(0, 0)));
        Assert.Equal(TileVisibility.Visible, map.GetVisibility(new Point(1, 1)));
    }

    [Fact]
    public void TurnQueue_Restore_SetsTheCharactersTheCurrentOneAndAPendingRemoval()
    {
        TestCreature first = new TestCreature("First");
        TestCreature second = new TestCreature("Second");
        TurnQueue queue = new TurnQueue();

        queue.Restore(new List<Character> { first, second }, 1, true);

        Assert.Equal(new[] { first, second }, queue.Characters);
        Assert.Same(second, queue.Current);
        Assert.True(queue.CurrentCharacterRemoved);
        Assert.False(queue.Advance());
        Assert.Same(second, queue.Current);
    }
}
