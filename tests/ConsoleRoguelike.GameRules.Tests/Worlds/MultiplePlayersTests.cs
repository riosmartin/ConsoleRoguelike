namespace ConsoleRoguelike.GameRules.Tests.Worlds;

/// <summary>
/// A world with two players: shared turns, shared vision, travelling together and the end of the game.
/// The hero starts at (1, 1) and the friend at (18, 1), out of each other's sight.
/// </summary>
public class MultiplePlayersTests
{
    private static readonly Point HeroPosition = new Point(1, 1);
    private static readonly Point FriendPosition = new Point(18, 1);
    private static readonly Point Arrival = new Point(5, 5);

    private readonly TestPlayer _hero = new TestPlayer("Hero");
    private readonly TestPlayer _friend = new TestPlayer("Friend");
    private readonly EventBag _eventBag = new EventBag();

    private World CreateWorld()
    {
        return new TestWorldBuilder().WithSize(20, 10).WithHero(_hero, HeroPosition).WithPlayer(_friend, FriendPosition).Build();
    }

    [Fact]
    public void Constructor_WithoutPlayers_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new World(null, null));
        Assert.Throws<ArgumentException>(() => new World(new List<PlayerCharacter>(), null));
    }

    [Fact]
    public void Players_AreEveryPlayerInOrder()
    {
        World world = CreateWorld();

        Assert.Equal(new PlayerCharacter[] { _hero, _friend }, world.Players);
        Assert.Equal(new PlayerCharacter[] { _hero, _friend }, world.GetLivingPlayers());
    }

    [Fact]
    public void UpdateVisibility_TilesSeenByAnyPlayerAreVisible()
    {
        World world = CreateWorld();

        Assert.Equal(TileVisibility.Visible, world.CurrentMap.GetVisibility(HeroPosition + new Point(1, 0)));
        Assert.Equal(TileVisibility.Visible, world.CurrentMap.GetVisibility(FriendPosition - new Point(1, 0)));
        Assert.Equal(TileVisibility.Hidden, world.CurrentMap.GetVisibility(new Point(10, 1)));
    }

    [Fact]
    public void UpdateVisibility_DeadPlayersSeeNothing()
    {
        World world = CreateWorld();

        _friend.Die(world, _eventBag);
        world.UpdateVisibility();

        Assert.Equal(TileVisibility.Explored, world.CurrentMap.GetVisibility(FriendPosition - new Point(1, 0)));
        Assert.Equal(TileVisibility.Visible, world.CurrentMap.GetVisibility(HeroPosition + new Point(1, 0)));
        Assert.Equal(new PlayerCharacter[] { _hero }, world.GetLivingPlayers());
    }

    [Fact]
    public void Die_WithAnotherPlayerAlive_TheGameGoesOn()
    {
        World world = CreateWorld();

        _friend.Die(world, _eventBag);

        Assert.True(_friend.IsDead);
        Assert.False(world.AllPlayersDead);
        Assert.Empty(_eventBag.Events.OfType<AllPlayersDiedEvent>());
        Assert.Contains(_friend, world.Players);
    }

    [Fact]
    public void Die_TheLastLivingPlayer_EndsTheGame()
    {
        World world = CreateWorld();
        _friend.Die(world, _eventBag);

        _hero.Die(world, _eventBag);

        Assert.True(world.AllPlayersDead);
        Assert.Single(_eventBag.Events.OfType<AllPlayersDiedEvent>());
    }

    [Fact]
    public void ChangeMap_TheWholePartyTravelsAndTheTravelerKeepsItsTurn()
    {
        World world = CreateWorld();
        TileMap firstMap = world.CurrentMap;
        TileMap otherMap = new TileMap(new Tile[10, 10]);

        Point arrival = world.ChangeMap(otherMap, Arrival, _friend);

        Assert.Equal(Arrival, arrival);
        Assert.Equal(otherMap.Id, world.CurrentMap.Id);
        Assert.Equal(Arrival, otherMap.GetInhabitantPosition(_friend));
        Assert.True(ConsoleRoguelike.Shared.PointExtensions.IsAdjacent(otherMap.GetInhabitantPosition(_hero), Arrival));
        Assert.False(firstMap.InhabitantExists(_hero));
        Assert.False(firstMap.InhabitantExists(_friend));
        Assert.Same(_friend, world.CurrentCharacter());
        world.AdvanceTurn();
        Assert.Same(_hero, world.CurrentCharacter());
    }

    [Fact]
    public void ChangeMap_DeadPlayersStayBehindInTheirHeadstone()
    {
        World world = CreateWorld();
        TileMap firstMap = world.CurrentMap;
        _friend.Die(world, _eventBag);

        world.ChangeMap(new TileMap(new Tile[10, 10]), Arrival, _hero);

        Headstone headstone = Assert.IsType<Headstone>(firstMap.GetInhabitantAt(FriendPosition));
        Assert.Same(_friend, headstone.Player);
        Assert.False(world.CurrentMap.InhabitantExists(_friend));
        Assert.Single(world.CurrentMap.Inhabitants);
    }

    [Fact]
    public void Next_EachPlayerIsAskedForItsOwnAction()
    {
        World world = CreateWorld();
        GameEngine engine = new GameEngine(world);
        engine.Next(_eventBag);
        Assert.Same(_hero, world.CurrentCharacter());

        _hero.SetNextAction(new PassAction());
        engine.Next(_eventBag);

        Assert.Same(_friend, world.CurrentCharacter());
        Assert.Equal(TurnState.PlayingTurn, _friend.TurnState);
    }

    [Fact]
    public void Next_WithADeadPlayer_TheOthersKeepPlaying()
    {
        World world = CreateWorld();
        GameEngine engine = new GameEngine(world);
        _friend.Die(world, _eventBag);
        engine.Next(_eventBag);

        _hero.SetNextAction(new PassAction());
        engine.Next(_eventBag);

        Assert.Same(_hero, world.CurrentCharacter());
        Assert.Equal(1, world.CurrentRound);
    }

    [Fact]
    public void Next_InvalidAction_ReportsWhichPlayerPerformedIt()
    {
        World world = CreateWorld();
        GameEngine engine = new GameEngine(world);
        List<Character> performers = new List<Character>();
        engine.OnInvalidActionResult += (performer, _, _) => performers.Add(performer);
        engine.Next(_eventBag);
        _hero.SetNextAction(new PassAction());
        engine.Next(_eventBag);

        _friend.SetNextAction(new WalkAction(new Point(5, 0)));
        engine.Next(_eventBag);

        Assert.Same(_friend, Assert.Single(performers));
    }
}
