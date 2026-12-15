namespace ConsoleRoguelike.Demo.Tests.Characters.AI;

public class StrollBehaviorTests
{
    private static readonly IReadOnlyList<Rectangle> NoPassages = new List<Rectangle>();

    private readonly TestCreature _performer = new TestCreature();

    private static StrollBehavior CreateBehavior(IReadOnlyList<Rectangle> places, IReadOnlyList<Rectangle> passages = null, int minPause = 0, int maxPause = 0, int seed = 1)
    {
        return new StrollBehavior(new Random(seed), _ => places, passages ?? NoPassages, minPause, maxPause);
    }

    private static Rectangle Tiles(int x, int y, int width = 1, int height = 1)
    {
        return new Rectangle(x, y, width, height);
    }

    private Point Step(StrollBehavior behavior, World world)
    {
        CharacterAction action = behavior.GetAction(_performer, world);
        if (action is WalkAction walk)
        {
            Assert.IsType<SuccessfulActionResult>(walk.Validate(_performer, world));
            walk.Perform(_performer, world, new EventBag());
        }
        return world.CurrentMap.GetInhabitantPosition(_performer);
    }

    [Fact]
    public void GetAction_WithoutPlaces_ReturnsNull()
    {
        World world = new TestWorldBuilder().WithInhabitant(_performer, new Point(1, 1)).Build();

        Assert.Null(CreateBehavior(new List<Rectangle>()).GetAction(_performer, world));
    }

    [Fact]
    public void GetAction_GoesFromOnePlaceToTheOther()
    {
        World world = new TestWorldBuilder().WithSize(10, 1).WithInhabitant(_performer, new Point(0, 0)).Build();
        StrollBehavior behavior = CreateBehavior(new List<Rectangle> { Tiles(0, 0), Tiles(9, 0) });

        List<Point> positions = Enumerable.Range(0, 18).Select(_ => Step(behavior, world)).ToList();

        Assert.Equal(new Point(9, 0), positions[8]);
        Assert.Equal(new Point(0, 0), positions[17]);
    }

    [Fact]
    public void GetAction_OnArriving_Pauses()
    {
        World world = new TestWorldBuilder().WithSize(4, 1).WithInhabitant(_performer, new Point(0, 0)).Build();
        StrollBehavior behavior = CreateBehavior(new List<Rectangle> { Tiles(0, 0), Tiles(3, 0) }, minPause: 5, maxPause: 5);
        int turns = 0;
        while (world.CurrentMap.GetInhabitantPosition(_performer) != new Point(3, 0) && turns < 30)
        {
            Step(behavior, world);
            turns++;
        }

        for (int i = 0; i < 5; i++)
        {
            Assert.IsType<PassAction>(behavior.GetAction(_performer, world));
        }
        Assert.IsType<WalkAction>(behavior.GetAction(_performer, world));
    }

    [Fact]
    public void GetAction_NeverPausesInADoorNextToOneOrInAPassage()
    {
        for (int seed = 0; seed < 30; seed++)
        {
            TestCreature performer = new TestCreature();
            World world = new TestWorldBuilder().WithSize(12, 1).WithInhabitant(performer, new Point(0, 0)).WithTile(new Point(6, 0), Tile.Door).Build();
            StrollBehavior behavior = CreateBehavior(new List<Rectangle> { Tiles(0, 0), Tiles(4, 0, 6) }, new List<Rectangle> { Tiles(9, 0) }, seed: seed);
            List<Point> positions = new List<Point> { new Point(0, 0) };
            while (positions.Count < 20)
            {
                if (behavior.GetAction(performer, world) is not WalkAction walk)
                    break;

                walk.Perform(performer, world, new EventBag());
                positions.Add(world.CurrentMap.GetInhabitantPosition(performer));
            }

            //Where it turned back is where it arrived.
            Assert.Contains(positions.Max(x => x.X), new[] { 4, 8 });
        }
    }

    [Fact]
    public void GetAction_TransitionInTheWay_GoesAroundIt()
    {
        World world = new TestWorldBuilder().WithSize(7, 3).WithInhabitant(_performer, new Point(0, 1)).Build();
        world.CurrentMap.AddTransition(new Point(3, 1), new MapTransition(world.CurrentMap, new Point(0, 0)));
        StrollBehavior behavior = CreateBehavior(new List<Rectangle> { Tiles(0, 1), Tiles(6, 1) });

        List<Point> positions = Enumerable.Range(0, 40).Select(_ => Step(behavior, world)).ToList();

        Assert.Contains(new Point(6, 1), positions);
        Assert.DoesNotContain(new Point(3, 1), positions);
    }

    [Fact]
    public void GetAction_SomeoneGetsInTheWay_KeepsGoingToTheSamePlaceAroundIt()
    {
        TestCreature blocker = new TestCreature();
        World world = new TestWorldBuilder().WithSize(7, 2).WithInhabitant(_performer, new Point(0, 0)).WithInhabitant(blocker, new Point(0, 1)).Build();
        StrollBehavior behavior = CreateBehavior(new List<Rectangle> { Tiles(0, 0), Tiles(6, 0) });
        Assert.Equal(new Point(1, 0), Step(behavior, world));

        world.CurrentMap.MoveInhabitant(blocker, new Point(2, 0));

        Assert.Equal(new Point(1, 1), Step(behavior, world));
        Assert.Contains(new Point(6, 0), Enumerable.Range(0, 8).Select(_ => Step(behavior, world)).ToList());
    }

    [Fact]
    public void GetAction_NowhereToGoFromADoor_MakesRoom()
    {
        World world = new TestWorldBuilder().WithSize(4, 1)
                                            .WithInhabitant(_performer, new Point(1, 0))
                                            .WithInhabitant(new TestCreature(), new Point(2, 0))
                                            .WithTile(new Point(1, 0), Tile.Door)
                                            .Build();
        StrollBehavior behavior = CreateBehavior(new List<Rectangle> { Tiles(3, 0) }, minPause: 5, maxPause: 5);

        Assert.Equal(new Point(0, 0), Step(behavior, world));
    }

    [Fact]
    public void Constructor_Nulls_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new StrollBehavior(null, _ => NoPassages, NoPassages, 0, 0));
        Assert.Throws<ArgumentNullException>(() => new StrollBehavior(new Random(1), null, NoPassages, 0, 0));
        Assert.Throws<ArgumentNullException>(() => new StrollBehavior(new Random(1), _ => NoPassages, null, 0, 0));
    }

    [Fact]
    public void GetAction_TrappedNextToADoor_MovesAsideForWhoIsInIt()
    {
        World world = new TestWorldBuilder().WithSize(5, 1)
                                            .WithInhabitant(_performer, new Point(1, 0))
                                            .WithInhabitant(new TestCreature(), new Point(2, 0))
                                            .WithTile(new Point(2, 0), Tile.Door)
                                            .Build();
        StrollBehavior behavior = CreateBehavior(new List<Rectangle> { Tiles(4, 0) });

        Assert.Equal(new Point(0, 0), Step(behavior, world));
    }
}
