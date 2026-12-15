namespace ConsoleRoguelike.Demo.Tests.Characters.AI;

public class ReturnToPostBehaviorTests
{
    private static readonly Point Post = new Point(5, 0);

    private readonly TestCreature _performer = new TestCreature();
    private readonly ReturnToPostBehavior _behavior = new ReturnToPostBehavior(_ => Post);

    private World CreateCorridor(Point position, params (TileInhabitant, Point)[] others)
    {
        TestWorldBuilder builder = new TestWorldBuilder().WithSize(9, 1).WithInhabitant(_performer, position);
        foreach ((TileInhabitant inhabitant, Point otherPosition) in others)
        {
            builder.WithInhabitant(inhabitant, otherPosition);
        }
        return builder.Build();
    }

    [Fact]
    public void GetAction_AtThePost_Stands()
    {
        Assert.IsType<PassAction>(_behavior.GetAction(_performer, CreateCorridor(Post)));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(8, -1)]
    public void GetAction_AwayFromThePost_WalksBack(int x, int expectedDirection)
    {
        Assert.Equal(new Point(expectedDirection, 0), Assert.IsType<WalkAction>(_behavior.GetAction(_performer, CreateCorridor(new Point(x, 0)))).Direction);
    }

    [Fact]
    public void GetAction_SomeoneOnThePost_GetsCloseAndWaits()
    {
        World world = CreateCorridor(new Point(3, 0), (new TestCreature(), Post));

        Assert.Equal(new Point(1, 0), Assert.IsType<WalkAction>(_behavior.GetAction(_performer, world)).Direction);

        world.CurrentMap.MoveInhabitant(_performer, new Point(4, 0));
        Assert.IsType<PassAction>(_behavior.GetAction(_performer, world));
    }

    [Fact]
    public void GetAction_TransitionInTheWay_DoesNotStepOnIt()
    {
        World world = CreateCorridor(new Point(1, 0));
        world.CurrentMap.AddTransition(new Point(2, 0), new MapTransition(world.CurrentMap, new Point(0, 0)));

        Assert.IsType<PassAction>(_behavior.GetAction(_performer, world));
    }

    [Fact]
    public void GetAction_WithoutPost_ReturnsNull()
    {
        Assert.Null(new ReturnToPostBehavior(_ => Point.None).GetAction(_performer, CreateCorridor(new Point(1, 0))));
    }

    [Fact]
    public void Constructor_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new ReturnToPostBehavior(null));
    }
}
