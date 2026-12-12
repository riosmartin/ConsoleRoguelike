namespace ConsoleRoguelike.Demo.Tests.Characters.AI;

/// <summary>
/// The performer runs away from the citizens that come within 5 tiles.
/// </summary>
public class FleeBehaviorTests
{
    private readonly TestCreature _performer = new TestCreature();
    private readonly Citizen _threat = TestCharacters.CreateCitizen();
    private readonly FleeBehavior _behavior = new FleeBehavior(new CharacterDetector(new DetectionRule(x => x.HasFaction(CharacterFaction.Citizen), 5)));

    private void AssertWalks(Point expectedDirection, World world)
    {
        Assert.Equal(expectedDirection, Assert.IsType<WalkAction>(_behavior.GetAction(_performer, world)).Direction);
    }

    [Fact]
    public void GetAction_NobodyNearby_ReturnsNull()
    {
        World world = new TestWorldBuilder().WithInhabitant(_performer, new Point(0, 0)).WithInhabitant(_threat, new Point(6, 0)).Build();

        Assert.Null(_behavior.GetAction(_performer, world));
    }

    [Theory]
    [InlineData(2, 1)]
    [InlineData(12, -1)]
    public void GetAction_ThreatInACorridor_WalksAwayFromIt(int threatX, int expectedDirection)
    {
        World world = new TestWorldBuilder().WithSize(15, 1).WithInhabitant(_performer, new Point(7, 0)).WithInhabitant(_threat, new Point(threatX, 0)).Build();

        AssertWalks(new Point(expectedDirection, 0), world);
    }

    [Fact]
    public void GetAction_DeadEndNextToALongWayOut_TakesTheWayOut()
    {
        //The threat is at the left. At the right there is a dead end of 2 tiles, and downwards a long corridor.
        TestWorldBuilder builder = new TestWorldBuilder().WithSize(7, 9).WithInhabitant(_performer, new Point(4, 0)).WithInhabitant(_threat, new Point(1, 0));
        for (int x = 0; x < 7; x++)
        {
            for (int y = 1; y < 9; y++)
            {
                if (x != 4)
                    builder.WithTile(new Point(x, y), Tile.StoneWall);
            }
        }

        AssertWalks(new Point(0, 1), builder.Build());
    }

    [Fact]
    public void GetAction_Cornered_Passes()
    {
        World world = new TestWorldBuilder().WithSize(5, 1).WithInhabitant(_performer, new Point(0, 0)).WithInhabitant(_threat, new Point(1, 0)).Build();

        Assert.IsType<PassAction>(_behavior.GetAction(_performer, world));
    }

    [Fact]
    public void GetAction_ThreatsOnBothSides_GoesBetweenThemAndStays()
    {
        World world = new TestWorldBuilder().WithSize(9, 1)
                                            .WithInhabitant(_performer, new Point(3, 0))
                                            .WithInhabitant(_threat, new Point(0, 0))
                                            .WithInhabitant(TestCharacters.CreateCitizen(), new Point(8, 0))
                                            .Build();
        AssertWalks(new Point(1, 0), world);

        world.CurrentMap.MoveInhabitant(_performer, new Point(4, 0));

        Assert.IsType<PassAction>(_behavior.GetAction(_performer, world));
    }

    [Fact]
    public void GetAction_HostileToSomeoneInSight_RunsAwayFromItToo()
    {
        TestCreature stranger = new TestCreature();
        World world = new TestWorldBuilder().WithSize(15, 1).WithInhabitant(_performer, new Point(7, 0)).WithInhabitant(stranger, new Point(1, 0)).Build();
        Assert.Null(_behavior.GetAction(_performer, world));

        _performer.BecomeHostileTo(stranger, new EventBag());

        AssertWalks(new Point(1, 0), world);
    }
}
