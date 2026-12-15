using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Tests.Characters.AI;

/// <summary>
/// The performer hunts the hero, which is always hostile to it unless a test says otherwise.
/// </summary>
public class HuntBehaviorTests
{
    private readonly TestCreature _performer = new TestCreature();
    private readonly Hero _hero = TestCharacters.CreateHero();
    private readonly HuntBehavior _behavior = new HuntBehavior();

    public HuntBehaviorTests()
    {
        _performer.AddEnemyFaction(CharacterFaction.Player);
    }

    private TestWorldBuilder CreateBuilder(Point performer, Point hero)
    {
        return new TestWorldBuilder().WithInhabitant(_performer, performer).WithInhabitant(_hero, hero);
    }

    [Fact]
    public void GetAction_NobodyHostileOnTheMap_ReturnsNull()
    {
        _performer.RemoveEnemyFaction(CharacterFaction.Player);

        Assert.Null(_behavior.GetAction(_performer, CreateBuilder(new Point(1, 1), new Point(1, 2)).Build()));
    }

    [Fact]
    public void GetAction_Adjacent_Attacks()
    {
        World world = CreateBuilder(new Point(1, 1), new Point(1, 2)).Build();

        Assert.Equal(new Point(1, 2), Assert.IsType<MeleeAttackAction>(_behavior.GetAction(_performer, world)).Target);
    }

    [Fact]
    public void GetAction_FarAndOutOfSight_GoesAroundWhatIsBetweenThemAndReachesIt()
    {
        TestWorldBuilder builder = CreateBuilder(new Point(2, 2), new Point(37, 2)).WithSize(40, 20);
        for (int y = 0; y < 19; y++)
        {
            builder.WithTile(new Point(20, y), Tile.StoneWall);
        }
        World world = builder.Build();
        Assert.DoesNotContain(_hero, world.GetVisibleCharacters(_performer));

        int steps = 0;
        while (_behavior.GetAction(_performer, world) is WalkAction walk && steps < 200)
        {
            Assert.IsType<SuccessfulActionResult>(walk.Validate(_performer, world));
            walk.Perform(_performer, world, new EventBag());
            steps++;
        }

        Assert.True(world.CurrentMap.GetInhabitantPosition(_performer).IsAdjacent(new Point(37, 2)));
        //The shortest way: down to the opening, through it and up.
        Assert.Equal(17 + 35 + 17 - 1, steps);
    }

    [Fact]
    public void GetAction_KeepsNothing_ANewOneDecidesTheSame()
    {
        World world = CreateBuilder(new Point(1, 7), new Point(12, 7)).Build();

        WalkAction first = Assert.IsType<WalkAction>(_behavior.GetAction(_performer, world));

        Assert.Equal(first.Direction, Assert.IsType<WalkAction>(new HuntBehavior().GetAction(_performer, world)).Direction);
    }

    [Fact]
    public void GetAction_SomeoneInTheWay_GoesAroundIt()
    {
        World world = CreateBuilder(new Point(1, 1), new Point(6, 1)).WithSize(8, 3).WithInhabitant(new TestCreature(), new Point(2, 1)).Build();

        Point direction = Assert.IsType<WalkAction>(_behavior.GetAction(_performer, world)).Direction;

        Assert.Equal(0, direction.X);
    }

    [Fact]
    public void GetAction_OnlyWayBlockedBySomeone_Waits()
    {
        World world = CreateBuilder(new Point(0, 0), new Point(6, 0)).WithSize(7, 1).WithInhabitant(new TestCreature(), new Point(1, 0)).Build();

        Assert.IsType<PassAction>(_behavior.GetAction(_performer, world));
    }

    [Fact]
    public void GetAction_NoWayToThePlayer_ReturnsNull()
    {
        World world = CreateBuilder(new Point(0, 0), new Point(6, 0)).WithSize(7, 1).WithTile(new Point(3, 0), Tile.StoneWall).Build();

        Assert.Null(_behavior.GetAction(_performer, world));
    }

    [Fact]
    public void GetAction_TransitionInTheWay_GoesAroundIt()
    {
        World world = CreateBuilder(new Point(1, 1), new Point(5, 1)).WithSize(7, 3).Build();
        world.CurrentMap.AddTransition(new Point(2, 1), new MapTransition(world.CurrentMap, new Point(0, 0)));

        Assert.Equal(0, Assert.IsType<WalkAction>(_behavior.GetAction(_performer, world)).Direction.X);
    }

    [Fact]
    public void GetAction_OnlyWayThroughATransition_NeverStepsOnIt()
    {
        World world = CreateBuilder(new Point(0, 0), new Point(4, 0)).WithSize(5, 1).Build();
        world.CurrentMap.AddTransition(new Point(1, 0), new MapTransition(world.CurrentMap, new Point(0, 0)));

        Assert.Null(_behavior.GetAction(_performer, world));
    }

    [Fact]
    public void HuntingDistances_AreSharedUntilAPlayerMoves()
    {
        World world = CreateBuilder(new Point(1, 1), new Point(5, 5)).Build();
        WalkingDistances distances = HuntingDistances.Get(world.CurrentMap, new HashSet<Point> { new Point(5, 5) });

        world.CurrentMap.MoveInhabitant(_performer, new Point(2, 1));
        Assert.Same(distances, HuntingDistances.Get(world.CurrentMap, new HashSet<Point> { new Point(5, 5) }));

        Assert.NotSame(distances, HuntingDistances.Get(world.CurrentMap, new HashSet<Point> { new Point(6, 5) }));
    }

    [Fact]
    public void HuntingDistances_AreCalculatedAgainWhenAnObstacleAppears()
    {
        World world = CreateBuilder(new Point(1, 1), new Point(5, 5)).Build();
        HashSet<Point> targets = new HashSet<Point> { new Point(5, 5) };
        WalkingDistances distances = HuntingDistances.Get(world.CurrentMap, targets);

        world.CurrentMap.AddInhabitant(new Signpost(Guid.NewGuid(), SignpostMessage.PremisesForRent), new Point(3, 3));

        Assert.NotSame(distances, HuntingDistances.Get(world.CurrentMap, targets));
    }
}
