namespace ConsoleRoguelike.GameRules.Tests.Characters.Actions;

public class WalkActionTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestCreature _walker = new TestCreature();

    private World CreateWorld(Point walkerPosition, Action<TestWorldBuilder> configure = null)
    {
        TestWorldBuilder builder = new TestWorldBuilder().WithSize(5, 5).WithInhabitant(_walker, walkerPosition);
        configure?.Invoke(builder);
        return builder.Build();
    }

    [Fact]
    public void GetActionCosts_Costs50Sp()
    {
        Assert.Equal(new Dictionary<CharacterResource, int> { { CharacterResource.Sp, 50 } }, new WalkAction(new Point(1, 0)).GetActionCosts(_walker));
    }

    [Fact]
    public void GetActionCosts_UsesTheWalkCostOfThePerformer()
    {
        _walker.WalkCost = 25;

        Assert.Equal(new Dictionary<CharacterResource, int> { { CharacterResource.Sp, 25 } }, new WalkAction(new Point(1, 0)).GetActionCosts(_walker));
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(-1, 0)]
    [InlineData(0, 1)]
    [InlineData(0, -1)]
    [InlineData(1, 1)]
    [InlineData(-1, -1)]
    public void Validate_OneStepToAFreeWalkableTile_Succeeds(int dx, int dy)
    {
        World world = CreateWorld(new Point(2, 2));

        Assert.IsType<SuccessfulActionResult>(new WalkAction(new Point(dx, dy)).Validate(_walker, world));
    }

    [Theory]
    [InlineData(2, 0)]
    [InlineData(0, -2)]
    public void Validate_MoreThanOneStep_ReturnsOutOfRange(int dx, int dy)
    {
        World world = CreateWorld(new Point(2, 2));

        Assert.IsType<OutOfRangeResult>(new WalkAction(new Point(dx, dy)).Validate(_walker, world));
    }

    [Fact]
    public void Validate_OutOfTheMap_ReturnsInvalidMovement()
    {
        World world = CreateWorld(new Point(0, 0));

        InvalidMovementResult result = Assert.IsType<InvalidMovementResult>(new WalkAction(new Point(-1, 0)).Validate(_walker, world));
        Assert.Equal(new Point(-1, 0), result.Destination);
    }

    [Fact]
    public void Validate_NonWalkableTile_ReturnsInvalidMovement()
    {
        World world = CreateWorld(new Point(2, 2), x => x.WithTile(new Point(3, 2), Tile.StoneWall));

        Assert.IsType<InvalidMovementResult>(new WalkAction(new Point(1, 0)).Validate(_walker, world));
    }

    [Fact]
    public void Validate_OccupiedTile_ReturnsInvalidMovement()
    {
        World world = CreateWorld(new Point(2, 2), x => x.WithInhabitant(new TestCreature(), new Point(2, 3)));

        Assert.IsType<InvalidMovementResult>(new WalkAction(new Point(0, 1)).Validate(_walker, world));
    }

    [Fact]
    public void Perform_MovesTheCharacterAndEmitsEvent()
    {
        World world = CreateWorld(new Point(2, 2));

        new WalkAction(new Point(1, -1)).Perform(_walker, world, _eventBag);

        Assert.Equal(new Point(3, 1), world.CurrentMap.GetInhabitantPosition(_walker));
        CharacterWalkedEvent walked = Assert.IsType<CharacterWalkedEvent>(Assert.Single(_eventBag.Events));
        Assert.Same(_walker, walked.Character);
        Assert.Equal(new Point(2, 2), walked.PreviousPosition);
        Assert.Equal(new Point(3, 1), walked.NewPosition);
    }
}
