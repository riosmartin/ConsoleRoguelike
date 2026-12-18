namespace ConsoleRoguelike.Demo.Tests.Characters.AI;

/// <summary>
/// The performer, at (0, 5), reacts to the citizens within 5 tiles and to any prey in sight.
/// </summary>
public class CharacterDetectorTests
{
    private readonly TestCreature _performer = new TestCreature();
    private readonly Citizen _citizen = TestCharacters.CreateCitizen();
    private readonly CharacterDetector _detector = new CharacterDetector(new DetectionRule(x => x.HasFaction(CharacterFaction.Citizen), 5),
                                                                         new DetectionRule(x => x.HasFaction(CharacterFaction.Prey)));

    private TestWorldBuilder CreateWorldBuilder()
    {
        return new TestWorldBuilder().WithInhabitant(_performer, new Point(0, 5));
    }

    [Theory]
    [InlineData(5, 5, true)]
    [InlineData(6, 5, false)]
    [InlineData(3, 9, true)]
    [InlineData(4, 9, false)]
    public void Detect_RuleWithDistance_IncludesTheExactStraightLineDistance(int x, int y, bool expected)
    {
        World world = CreateWorldBuilder().WithInhabitant(_citizen, new Point(x, y)).Build();

        Assert.Contains(_citizen, world.GetVisibleCharacters(_performer));
        Assert.Equal(expected, _detector.Detect(_performer, world).Contains(_citizen));
    }

    [Fact]
    public void Detect_RuleWithoutDistance_ReachesAsFarAsTheSight()
    {
        TestCreature prey = new TestCreature();
        prey.AddFaction(CharacterFaction.Prey);
        World world = CreateWorldBuilder().WithInhabitant(prey, new Point(6, 5)).Build();
        Assert.Contains(prey, _detector.Detect(_performer, world));

        world.CurrentMap.MoveInhabitant(prey, new Point(7, 5));

        Assert.Empty(_detector.Detect(_performer, world));
    }

    [Fact]
    public void Detect_BehindATree_IsNotDetected()
    {
        World world = CreateWorldBuilder().WithInhabitant(_citizen, new Point(2, 5)).WithTile(new Point(1, 5), Tile.DenseUnderbrush).Build();

        Assert.Empty(_detector.Detect(_performer, world));
    }

    [Fact]
    public void Detect_CharacterThatMatchesNoRule_OnlyWhenThePerformerIsHostileToIt()
    {
        TestCreature stranger = new TestCreature();
        World world = CreateWorldBuilder().WithInhabitant(stranger, new Point(6, 5)).Build();
        Assert.Empty(_detector.Detect(_performer, world));
        Assert.False(_detector.IsRelevant(_performer, stranger, world));

        _performer.BecomeHostileTo(stranger, new EventBag());

        Assert.Contains(stranger, _detector.Detect(_performer, world));
        Assert.True(_detector.IsRelevant(_performer, stranger, world));
    }

    [Fact]
    public void IsRelevant_DoesNotDependOnTheDistance()
    {
        World world = CreateWorldBuilder().WithInhabitant(_citizen, new Point(14, 14)).Build();

        Assert.True(_detector.IsRelevant(_performer, _citizen, world));
    }

    [Fact]
    public void Detect_SeveralCharacters_OrdersThemByDistanceAndThenByHostility()
    {
        Citizen near = TestCharacters.CreateCitizen("Near");
        Citizen hostile = TestCharacters.CreateCitizen("Hostile");
        World world = CreateWorldBuilder().WithInhabitant(_citizen, new Point(3, 5))
                                          .WithInhabitant(hostile, new Point(0, 8))
                                          .WithInhabitant(near, new Point(0, 3))
                                          .Build();
        _performer.BecomeHostileTo(hostile, new EventBag());

        Assert.Equal(new Character[] { near, hostile, _citizen }, _detector.Detect(_performer, world));
    }
}
