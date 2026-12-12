using PointExtensions = ConsoleRoguelike.Shared.PointExtensions;

namespace ConsoleRoguelike.Demo.Tests.Characters.AI;

public class WanderBehaviorTests
{
    private readonly TestCreature _performer = new TestCreature();

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(25, 200, 300)]
    [InlineData(100, 1000, 1000)]
    public void GetAction_TheStepChanceDecidesHowOftenItMoves(int stepChance, int minSteps, int maxSteps)
    {
        World world = new TestWorldBuilder().WithInhabitant(_performer, new Point(5, 5)).Build();
        WanderBehavior behavior = new WanderBehavior(new Random(1), stepChance);

        int steps = Enumerable.Range(0, 1000).Count(_ => behavior.GetAction(_performer, world) is WalkAction);

        Assert.InRange(steps, minSteps, maxSteps);
    }

    [Fact]
    public void GetAction_StepsInEveryDirection()
    {
        World world = new TestWorldBuilder().WithInhabitant(_performer, new Point(5, 5)).Build();
        WanderBehavior behavior = new WanderBehavior(new Random(1), 100);

        HashSet<Point> directions = Enumerable.Range(0, 100).Select(_ => Assert.IsType<WalkAction>(behavior.GetAction(_performer, world)).Direction).ToHashSet();

        Assert.True(directions.SetEquals(PointExtensions.OrthogonalDirections));
    }

    [Fact]
    public void GetAction_OnlyStepsOnFreeTilesThatAreNotTransitions()
    {
        World world = new TestWorldBuilder().WithInhabitant(_performer, new Point(5, 5))
                                            .WithInhabitant(new TestCreature(), new Point(5, 4))
                                            .WithTile(new Point(6, 5), Tile.StoneWall)
                                            .Build();
        world.CurrentMap.AddTransition(new Point(5, 6), new MapTransition(world.CurrentMap, new Point(0, 0)));
        WanderBehavior behavior = new WanderBehavior(new Random(1), 100);

        for (int i = 0; i < 50; i++)
        {
            Assert.Equal(new Point(-1, 0), Assert.IsType<WalkAction>(behavior.GetAction(_performer, world)).Direction);
        }

        world.CurrentMap.SetTile(4, 5, Tile.StoneWall);

        Assert.Null(behavior.GetAction(_performer, world));
    }
}
