namespace ConsoleRoguelike.GameRules.Tests.Characters.Actions;

/// <summary>
/// A living player resurrecting a dead one next to its headstone. The friend dies at (3, 1).
/// </summary>
public class ResurrectActionTests
{
    private static readonly Point HeadstonePosition = new Point(3, 1);
    private static readonly Point NextToTheHeadstone = new Point(2, 1);

    private readonly TestPlayer _hero = new TestPlayer("Hero");
    private readonly TestPlayer _friend = new TestPlayer("Friend");
    private readonly EventBag _eventBag = new EventBag();

    private (World World, Headstone Headstone) CreateWorldWithDeadFriend(Point heroPosition)
    {
        World world = new TestWorldBuilder().WithHero(_hero, heroPosition).WithPlayer(_friend, HeadstonePosition).Build();
        _friend.Die(world, new EventBag());
        return (world, (Headstone)world.CurrentMap.GetInhabitantAt(HeadstonePosition));
    }

    [Fact]
    public void Costs_ConsumesTheTurnWithoutOtherCosts()
    {
        ResurrectAction action = new ResurrectAction(null);

        Assert.True(action.ConsumesTurn);
        Assert.Empty(action.GetActionCosts(_hero));
    }

    [Fact]
    public void Validate_NextToTheHeadstone_Succeeds()
    {
        (World world, Headstone headstone) = CreateWorldWithDeadFriend(NextToTheHeadstone);

        Assert.IsType<SuccessfulActionResult>(new ResurrectAction(headstone).Validate(_hero, world));
    }

    [Theory]
    [InlineData(2, 2)]
    [InlineData(1, 1)]
    public void Validate_NotNextToTheHeadstone_IsOutOfRange(int x, int y)
    {
        (World world, Headstone headstone) = CreateWorldWithDeadFriend(new Point(x, y));

        Assert.IsType<OutOfRangeResult>(new ResurrectAction(headstone).Validate(_hero, world));
    }

    [Fact]
    public void Validate_PerformerIsNotAPlayer_IsRejected()
    {
        (World world, Headstone headstone) = CreateWorldWithDeadFriend(NextToTheHeadstone);
        TestCreature creature = new TestCreature();
        world.CurrentMap.AddInhabitant(creature, HeadstonePosition + new Point(1, 0));

        Assert.IsType<InvalidPerformerResult>(new ResurrectAction(headstone).Validate(creature, world));
    }

    [Fact]
    public void Validate_HeadstoneNotOnTheMap_IsInvalidTarget()
    {
        (World world, _) = CreateWorldWithDeadFriend(NextToTheHeadstone);

        Assert.IsType<InvalidTargetResult>(new ResurrectAction(new Headstone(Guid.NewGuid(), new TestPlayer())).Validate(_hero, world));
        Assert.IsType<InvalidTargetResult>(new ResurrectAction(null).Validate(_hero, world));
    }

    [Fact]
    public void Perform_BringsThePlayerBackOnTheHeadstoneTileWith1Hp()
    {
        (World world, Headstone headstone) = CreateWorldWithDeadFriend(NextToTheHeadstone);

        new ResurrectAction(headstone).Perform(_hero, world, _eventBag);

        Assert.False(world.CurrentMap.InhabitantExists(headstone));
        Assert.Equal(HeadstonePosition, world.CurrentMap.GetInhabitantPosition(_friend));
        Assert.False(_friend.IsDead);
        Assert.Equal(1, _friend.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(TurnState.WaitingForTurn, _friend.TurnState);
        PlayerCharacterResurrectedEvent resurrected = Assert.IsType<PlayerCharacterResurrectedEvent>(_eventBag.Events.Last());
        Assert.Same(_hero, resurrected.Performer);
        Assert.Same(_friend, resurrected.Resurrected);
        Assert.Same(headstone, resurrected.Headstone);
        Assert.Equal(HeadstonePosition, resurrected.Position);
    }

    [Fact]
    public void Perform_TheResurrectedPlayerPlaysRightAfterThePerformer()
    {
        (World world, Headstone headstone) = CreateWorldWithDeadFriend(NextToTheHeadstone);
        Assert.Same(_hero, world.CurrentCharacter());

        new ResurrectAction(headstone).Perform(_hero, world, _eventBag);
        world.AdvanceTurn();

        Assert.Same(_friend, world.CurrentCharacter());
    }

    [Fact]
    public void Perform_ThePlayerStillHasTheItemsItHadWhenItDied()
    {
        Item item = TestItems.Create();
        _friend.AddItem(item);
        (World world, Headstone headstone) = CreateWorldWithDeadFriend(NextToTheHeadstone);

        new ResurrectAction(headstone).Perform(_hero, world, _eventBag);

        Assert.True(_friend.HasItem(item));
    }

    [Fact]
    public void Ritual_ThePerformerOnlySpendsItsTurn()
    {
        (World world, Headstone headstone) = CreateWorldWithDeadFriend(NextToTheHeadstone);
        GameEngine engine = new GameEngine(world);
        engine.Next(_eventBag);
        _hero.SetNextAction(new ResurrectAction(headstone));
        engine.Next(_eventBag);

        int friendTurns = 0;
        while (world.CurrentCharacter() != _hero && friendTurns < 10)
        {
            _friend.SetNextAction(new PassAction());
            engine.Next(_eventBag);
            friendTurns++;
        }

        Assert.Equal(1, friendTurns);
        Assert.Equal(TurnState.PlayingTurn, _hero.TurnState);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(9, 10)]
    [InlineData(10, 10)]
    [InlineData(64, 64)]
    public void Perform_TheFriendComesBackWithAtLeastTenFood(int foodWhenItDied, int expected)
    {
        _friend.AlterResourceCurrentValue(CharacterResource.Food, foodWhenItDied - 100, new EventBag());
        (World world, Headstone headstone) = CreateWorldWithDeadFriend(NextToTheHeadstone);

        new ResurrectAction(headstone).Perform(_hero, world, _eventBag);

        Assert.Equal(expected, _friend.GetResourceCurrentValue(CharacterResource.Food));
    }

    [Fact]
    public void Dying_ForgetsTheQueuedAction()
    {
        World world = new TestWorldBuilder().WithHero(_hero, NextToTheHeadstone).WithPlayer(_friend, HeadstonePosition).Build();
        _friend.SetNextAction(new PassAction());

        _friend.Die(world, _eventBag);

        Assert.False(_friend.HasNextAction);
    }
}
