namespace ConsoleRoguelike.GameRules.Tests.Characters;

public class PlayerCharacterTests
{
    private readonly TestPlayer _player = new TestPlayer();
    private readonly World _world = new TestWorldBuilder().Build();

    [Fact]
    public void GetAction_NothingQueued_ReturnsNull()
    {
        Assert.Null(_player.GetAction(_world));
    }

    [Fact]
    public void GetAction_ReturnsTheQueuedActionOnlyOnce()
    {
        PassAction action = new PassAction();
        _player.SetNextAction(action);

        Assert.Same(action, _player.GetAction(_world));
        Assert.Null(_player.GetAction(_world));
    }

    [Fact]
    public void SetNextAction_ReplacesAPreviouslyQueuedAction()
    {
        _player.SetNextAction(new PassAction());
        WalkAction walk = new WalkAction(new Point(1, 0));

        _player.SetNextAction(walk);

        Assert.Same(walk, _player.GetAction(_world));
    }

    [Fact]
    public void Player_HasNoConversation()
    {
        Assert.Null(_player.Conversation);
    }

    [Fact]
    public void EndTurn_OnARoundMultipleOfFifty_ConsumesFoodAndWaits()
    {
        World world = new TestWorldBuilder().WithHero(_player, new Point(1, 1)).Build();
        _player.StartTurn(world, new EventBag());

        for (int i = 0; i < 50; i++) _player.EndTurn(world, new EventBag());

        Assert.Equal(TurnState.WaitingForTurn, _player.TurnState);
        Assert.Equal(99, _player.GetResourceCurrentValue(CharacterResource.Food));
        Assert.Equal(100, _player.GetResourceCurrentValue(CharacterResource.Hp));
    }

    [Fact]
    public void EndTurn_OnOtherRounds_DoesNotConsumeFood()
    {
        World world = new TestWorldBuilder().WithHero(_player, new Point(1, 1)).Build();
        for (int i = 0; i < 10; i++)
        {
            world.AdvanceTurn();
        }

        _player.EndTurn(world, new EventBag());

        Assert.Equal(10, world.CurrentRound);
        Assert.Equal(100, _player.GetResourceCurrentValue(CharacterResource.Food));
    }

    [Fact]
    public void EndTurn_Starving_LosesOneHp()
    {
        World world = new TestWorldBuilder().WithHero(_player, new Point(1, 1)).Build();
        _player.AlterResourceCurrentValue(CharacterResource.Food, -100, new EventBag());
        EventBag eventBag = new EventBag();

        _player.EndTurn(world, eventBag);

        Assert.Equal(99, _player.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(0, _player.GetResourceCurrentValue(CharacterResource.Food));
        Assert.Equal(new CharacterResourceCurrentValueChangedEvent(_player, CharacterResource.Hp, -1), Assert.Single(eventBag.Events));
    }

    [Fact]
    public void EndTurn_StarvingWithTheLastHp_Dies()
    {
        World world = new TestWorldBuilder().WithHero(_player, new Point(1, 1)).Build();
        _player.AlterResourceCurrentValue(CharacterResource.Food, -100, new EventBag());
        _player.AlterResourceCurrentValue(CharacterResource.Hp, -99, new EventBag());
        EventBag eventBag = new EventBag();

        _player.EndTurn(world, eventBag);

        Assert.True(world.AllPlayersDead);
        Assert.Single(eventBag.Events.OfType<PlayerCharacterDiedEvent>());
    }

    [Fact]
    public void Die_EmitsItsOwnEventAfterTheCharacterOne()
    {
        TestPlayer player = new TestPlayer();
        World world = new TestWorldBuilder().WithHero(player, new Point(1, 1)).Build();
        EventBag eventBag = new EventBag();

        player.Die(world, eventBag);

        Assert.True(world.AllPlayersDead);
        Assert.False(world.CurrentMap.InhabitantExists(player));
        Assert.Collection(eventBag.Events,
                          x => Assert.Same(player, Assert.IsType<CharacterDiedEvent>(x).Character),
                          x => Assert.Same(player, Assert.IsType<PlayerCharacterDiedEvent>(x).Character),
                          x => Assert.Same(player, Assert.IsType<HeadstoneRaisedEvent>(x).Headstone.Player),
                          x => Assert.IsType<AllPlayersDiedEvent>(x));
    }
    [Fact]
    public void Die_LeavesAHeadstoneOnItsTile()
    {
        World world = new TestWorldBuilder().WithHero(_player, new Point(1, 1)).Build();

        _player.Die(world, new EventBag());

        Assert.True(_player.IsDead);
        Headstone headstone = Assert.IsType<Headstone>(world.CurrentMap.GetInhabitantAt(new Point(1, 1)));
        Assert.Same(_player, headstone.Player);
    }

    [Fact]
    public void Die_KeepsItsItemsInsteadOfDroppingThem()
    {
        World world = new TestWorldBuilder().WithHero(_player, new Point(1, 1)).Build();
        Item item = TestItems.Create();
        _player.AddItem(item);
        EventBag eventBag = new EventBag();

        _player.Die(world, eventBag);

        Assert.True(_player.HasItem(item));
        Assert.Null(world.CurrentMap.GetItemContainerAt(new Point(1, 1)));
        Assert.Empty(eventBag.Events.OfType<CharacterDroppedItemsEvent>());
    }

    [Fact]
    public void Resurrect_ComesBackWith1HpWaitingForItsTurn()
    {
        World world = new TestWorldBuilder().WithHero(_player, new Point(1, 1)).Build();
        new GameEngine(world).Next(new EventBag());
        _player.AlterResourceCurrentValue(CharacterResource.Hp, -100, new EventBag());
        _player.Die(world, new EventBag());
        EventBag eventBag = new EventBag();

        _player.Resurrect(eventBag);

        Assert.False(_player.IsDead);
        Assert.Equal(1, _player.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(TurnState.WaitingForTurn, _player.TurnState);
        Assert.Contains(eventBag.Events.OfType<CharacterResourceCurrentValueChangedEvent>(), x => x.Attribute == CharacterResource.Hp && x.Delta == 1);
    }
}
