namespace ConsoleRoguelike.Demo.Tests.Characters.Actions;

public class ReadSignpostActionTests
{
    private readonly Signpost _signpost = new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory);
    private readonly Hero _reader = TestCharacters.CreateHero();

    [Fact]
    public void Constructor_NullSignpost_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new ReadSignpostAction(null));
    }

    [Fact]
    public void Constructor_AssignsTheSignpost()
    {
        Assert.Same(_signpost, new ReadSignpostAction(_signpost).Signpost);
    }

    [Fact]
    public void Costs_IsFreeAndDoesNotConsumeTheTurn()
    {
        ReadSignpostAction action = new ReadSignpostAction(_signpost);

        Assert.Empty(action.GetActionCosts(_reader));
        Assert.False(action.ConsumesTurn);
    }

    [Fact]
    public void Validate_AlwaysSucceeds()
    {
        World world = new TestWorldBuilder().Build();

        Assert.IsType<SuccessfulActionResult>(new ReadSignpostAction(_signpost).Validate(_reader, world));
    }

    [Fact]
    public void Perform_EmitsAReadSignpostEvent()
    {
        World world = new TestWorldBuilder().WithInhabitant(_reader, new Point(1, 1)).WithInhabitant(_signpost, new Point(2, 1)).Build();
        EventBag eventBag = new EventBag();

        _reader.PerformAction(new ReadSignpostAction(_signpost), world, eventBag);

        Assert.Equal(new CharacterReadSignpostEvent(_reader, _signpost), eventBag.Events.Last());
    }
}
