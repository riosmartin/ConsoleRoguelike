namespace ConsoleRoguelike.Demo.Tests.Characters.AI;

public class WalkingDistancesTests
{
    private readonly TestCreature _character = new TestCreature();

    [Fact]
    public void Get_GoesAroundWallsAndStopsAtTheMaximum()
    {
        World world = new TestWorldBuilder().WithSize(5, 2).WithTile(new Point(1, 0), Tile.StoneWall).Build();

        WalkingDistances distances = new WalkingDistances(world.CurrentMap, new[] { new Point(0, 0) }, 4, _character);

        Assert.Equal(0, distances.Get(new Point(0, 0)));
        Assert.Null(distances.Get(new Point(1, 0)));
        Assert.Equal(4, distances.Get(new Point(2, 0)));
        Assert.Equal(4, distances.Get(new Point(3, 1)));
        Assert.Null(distances.Get(new Point(4, 1)));
        Assert.Null(distances.Get(new Point(-1, 0)));
    }

    [Fact]
    public void Get_OccupiedTilesBlockTheWayExceptTheOneOfTheIgnoredCharacter()
    {
        World world = new TestWorldBuilder().WithSize(5, 1)
                                            .WithInhabitant(_character, new Point(1, 0))
                                            .WithInhabitant(new TestCreature(), new Point(3, 0))
                                            .Build();

        WalkingDistances distances = new WalkingDistances(world.CurrentMap, new[] { new Point(0, 0) }, 10, _character);

        Assert.Equal(2, distances.Get(new Point(2, 0)));
        Assert.Null(distances.Get(new Point(3, 0)));
        Assert.Null(distances.Get(new Point(4, 0)));
    }

    [Fact]
    public void Get_SeveralOrigins_MeasuresFromTheNearestOne()
    {
        World world = new TestWorldBuilder().WithSize(7, 1).Build();

        WalkingDistances distances = new WalkingDistances(world.CurrentMap, new[] { new Point(0, 0), new Point(6, 0) }, 10, _character);

        Assert.Equal(new int?[] { 0, 1, 2, 3, 2, 1, 0 }, Enumerable.Range(0, 7).Select(x => distances.Get(new Point(x, 0))));
    }

    [Fact]
    public void GetPathTo_ReturnsEveryStepAfterTheOrigin()
    {
        World world = new TestWorldBuilder().WithSize(3, 2).WithTile(new Point(1, 0), Tile.StoneWall).Build();

        WalkingDistances distances = new WalkingDistances(world.CurrentMap, new[] { new Point(0, 0) }, 10, _character);

        Assert.Equal(new[] { new Point(0, 1), new Point(1, 1), new Point(2, 1), new Point(2, 0) }, distances.GetPathTo(new Point(2, 0)));
        Assert.Empty(distances.GetPathTo(new Point(0, 0)));
    }
}
