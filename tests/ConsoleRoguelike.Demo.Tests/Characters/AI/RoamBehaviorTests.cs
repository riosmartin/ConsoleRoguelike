using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Tests.Characters.AI;

public class RoamBehaviorTests
{
    private readonly TestCreature _performer = new TestCreature();

    /// <summary>
    /// Performs the next action, which has to be a valid step, and returns the new position.
    /// </summary>
    private static Point Step(RoamBehavior behavior, Character performer, World world)
    {
        WalkAction action = Assert.IsType<WalkAction>(behavior.GetAction(performer, world));
        Assert.IsType<SuccessfulActionResult>(action.Validate(performer, world));
        action.Perform(performer, world, new EventBag());
        return world.CurrentMap.GetInhabitantPosition(performer);
    }

    private static List<Point> Roam(int seed, int steps)
    {
        TestCreature performer = new TestCreature();
        World world = new TestWorldBuilder().WithSize(30, 30).WithInhabitant(performer, new Point(15, 15)).Build();
        RoamBehavior behavior = new RoamBehavior(new Random(seed));

        return Enumerable.Range(0, steps).Select(_ => Step(behavior, performer, world)).ToList();
    }

    [Fact]
    public void GetAction_SameSeed_WalksTheSameWay()
    {
        Assert.Equal(Roam(1, 60), Roam(1, 60));
        Assert.NotEqual(Roam(1, 60), Roam(2, 60));
    }

    [Fact]
    public void GetAction_FirstTrip_GoesAtLeastEightStepsAway()
    {
        for (int seed = 0; seed < 20; seed++)
        {
            Point delta = Roam(seed, 8).Last() - new Point(15, 15);

            Assert.Equal(8, Math.Abs(delta.X) + Math.Abs(delta.Y));
        }
    }

    [Fact]
    public void GetAction_SmallClosedArea_MovesInsideIt()
    {
        World world = new TestWorldBuilder().WithSize(3, 1).WithInhabitant(_performer, new Point(0, 0)).Build();
        RoamBehavior behavior = new RoamBehavior(new Random(1));

        List<Point> positions = Enumerable.Range(0, 20).Select(_ => Step(behavior, _performer, world)).ToList();

        Assert.Contains(new Point(2, 0), positions);
    }

    [Fact]
    public void GetAction_NowhereToGo_ReturnsNull()
    {
        World world = new TestWorldBuilder().WithSize(2, 1).WithInhabitant(_performer, new Point(0, 0)).WithInhabitant(new TestCreature(), new Point(1, 0)).Build();

        Assert.Null(new RoamBehavior(new Random(1)).GetAction(_performer, world));
    }

    [Fact]
    public void GetAction_WayBlocked_ChoosesAnotherOne()
    {
        TestCreature blocker = new TestCreature();
        World world = new TestWorldBuilder().WithSize(21, 1).WithInhabitant(_performer, new Point(10, 0)).WithInhabitant(blocker, new Point(20, 0)).Build();
        RoamBehavior behavior = new RoamBehavior(new Random(1));
        Point position = Step(behavior, _performer, world);
        Point direction = position - new Point(10, 0);

        world.CurrentMap.MoveInhabitant(blocker, position + direction);

        Assert.Equal(position - direction, Step(behavior, _performer, world));
    }

    [Fact]
    public void GetAction_MovedAwayFromItsPath_ChoosesAnotherOne()
    {
        World world = new TestWorldBuilder().WithSize(30, 30).WithInhabitant(_performer, new Point(5, 5)).Build();
        RoamBehavior behavior = new RoamBehavior(new Random(1));
        Step(behavior, _performer, world);

        world.CurrentMap.MoveInhabitant(_performer, new Point(25, 25));

        Assert.True(new Point(25, 25).IsAdjacent(Step(behavior, _performer, world)));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void GetAction_DoorsAndTransitions_AreNeverTheDestination(bool isTransition)
    {
        World world = new TestWorldBuilder().WithSize(3, 1).WithInhabitant(_performer, new Point(0, 0)).Build();
        if (isTransition)
            world.CurrentMap.AddTransition(new Point(2, 0), new MapTransition(world.CurrentMap, new Point(0, 0)));
        else
            world.CurrentMap.SetTile(2, 0, Tile.Door);
        RoamBehavior behavior = new RoamBehavior(new Random(1));

        for (int i = 0; i < 20; i++)
        {
            Assert.NotEqual(new Point(2, 0), Step(behavior, _performer, world));
        }
    }
}
