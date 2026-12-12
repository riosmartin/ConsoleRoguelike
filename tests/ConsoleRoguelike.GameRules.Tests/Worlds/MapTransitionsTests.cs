namespace ConsoleRoguelike.GameRules.Tests.Worlds;

/// <summary>
/// Changing map by walking into a transition, played through the real engine.
/// The hero starts at (1, 1) and the transition is at (2, 1).
/// </summary>
public class MapTransitionsTests
{
    private static readonly Point TransitionPosition = new Point(2, 1);
    private static readonly Point ArrivalPosition = new Point(7, 7);
    private static readonly Point East = new Point(1, 0);

    private readonly EventBag _eventBag = new EventBag();
    private readonly TestPlayer _hero = new TestPlayer("Hero");
    private readonly TestCreature _local = new TestCreature("Local") { ActionProvider = _ => new PassAction() };
    private readonly TestCreature _foreigner = new TestCreature("Foreigner") { ActionProvider = _ => new PassAction() };
    private readonly TileMap _otherMap = new TileMap(new Tile[10, 10]);
    private readonly World _world;
    private readonly TileMap _firstMap;
    private readonly GameEngine _engine;

    public MapTransitionsTests()
    {
        //The hero is the last one in the turn order, like in Lindernix.
        _world = new TestWorldBuilder().WithInhabitant(_local, new Point(5, 5)).WithHero(_hero, new Point(1, 1)).Build();
        _firstMap = _world.CurrentMap;
        _firstMap.AddTransition(TransitionPosition, new MapTransition(_otherMap, ArrivalPosition));
        _otherMap.AddTransition(ArrivalPosition + East, new MapTransition(_firstMap, new Point(1, 1)));
        _otherMap.AddInhabitant(_foreigner, new Point(0, 0));
        _engine = new GameEngine(_world);
        _engine.Next(_eventBag);
    }

    private void Walk(Point direction)
    {
        _hero.SetNextAction(new WalkAction(direction));
        _engine.Next(_eventBag);
    }

    [Fact]
    public void HeroWalksIntoATransition_AppearsInItsDestination()
    {
        Walk(East);

        Assert.Same(_otherMap, _world.CurrentMap);
        Assert.Equal(ArrivalPosition, _otherMap.GetInhabitantPosition(_hero));
        Assert.False(_firstMap.InhabitantExists(_hero));
        Assert.Equal(TileVisibility.Visible, _otherMap.GetVisibility(ArrivalPosition));
        Assert.Equal(50, _hero.GetResourceCurrentValue(CharacterResource.Sp));
        CharacterChangedMapEvent changedMap = Assert.IsType<CharacterChangedMapEvent>(_eventBag.Events.Last());
        Assert.Equal(new CharacterChangedMapEvent(_hero, _firstMap, _otherMap, ArrivalPosition), changedMap);
        Assert.Single(_eventBag.Events.OfType<CharacterWalkedEvent>());
    }

    [Fact]
    public void AfterChangingMap_TheHeroFinishesItsTurnAndThenTheNewMapPlays()
    {
        int localTurns = _local.GetActionCalls;

        Walk(East);

        Assert.Same(_hero, _world.CurrentCharacter());
        Assert.Equal(0, _foreigner.GetActionCalls);

        Walk(new Point(-1, 0));

        Assert.Equal(ArrivalPosition - East, _otherMap.GetInhabitantPosition(_hero));
        Assert.Equal(1, _foreigner.GetActionCalls);
        Assert.Equal(localTurns, _local.GetActionCalls);
        Assert.Same(_hero, _world.CurrentCharacter());
    }

    [Fact]
    public void ChangingMapWithTheLastStamina_NobodyActsUntilTheNextCall()
    {
        _hero.AlterResourceCurrentValue(CharacterResource.Sp, -50, _eventBag);

        Walk(East);

        Assert.IsType<CharacterChangedMapEvent>(_eventBag.Events.Last());
        Assert.Equal(0, _foreigner.GetActionCalls);

        _engine.Next(_eventBag);

        Assert.Equal(1, _foreigner.GetActionCalls);
        Assert.Same(_hero, _world.CurrentCharacter());
    }

    [Fact]
    public void ComingBack_TheMapIsAsItWasLeft()
    {
        Point itemPosition = new Point(1, 2);
        Point exploredPosition = new Point(1, 7);
        _firstMap.AddItem(TestItems.Create(), itemPosition, _eventBag);
        Assert.Equal(TileVisibility.Visible, _firstMap.GetVisibility(exploredPosition));

        Walk(East);
        _hero.AlterStat(CharacterStat.VisionRange, -4, _eventBag);
        Walk(East);

        Assert.Same(_firstMap, _world.CurrentMap);
        Assert.Equal(new Point(1, 1), _firstMap.GetInhabitantPosition(_hero));
        Assert.NotNull(_firstMap.GetItemContainerAt(itemPosition));
        Assert.Equal(new Point(5, 5), _firstMap.GetInhabitantPosition(_local));
        Assert.Equal(TileVisibility.Explored, _firstMap.GetVisibility(exploredPosition));
        Assert.Equal(TileVisibility.Visible, _firstMap.GetVisibility(itemPosition));
    }

    [Fact]
    public void ArrivalTileOccupied_TheHeroAppearsNextToIt()
    {
        _otherMap.AddInhabitant(new TestCreature(), ArrivalPosition);

        Walk(East);

        Point position = _otherMap.GetInhabitantPosition(_hero);
        Assert.True(ConsoleRoguelike.Shared.PointExtensions.IsAdjacent(position, ArrivalPosition));
        Assert.NotEqual(ArrivalPosition + East, position);
        Assert.Equal(position, Assert.IsType<CharacterChangedMapEvent>(_eventBag.Events.Last()).NewPosition);
    }

    [Fact]
    public void NpcWalksIntoATransition_StaysInItsMap()
    {
        _firstMap.MoveInhabitant(_local, TransitionPosition + East);

        new WalkAction(new Point(-1, 0)).Perform(_local, _world, _eventBag);

        Assert.Same(_firstMap, _world.CurrentMap);
        Assert.Equal(TransitionPosition, _firstMap.GetInhabitantPosition(_local));
        Assert.Empty(_eventBag.Events.OfType<CharacterChangedMapEvent>());
    }

    [Fact]
    public void ChangeMap_DestinationWithoutFreeTiles_ThrowsAndKeepsTheHeroWhereItWas()
    {
        TileMap fullMap = new TileMap(new Tile[1, 1]);
        fullMap.AddInhabitant(new TestCreature(), new Point(0, 0));

        Assert.Throws<Exception>(() => _world.ChangeMap(fullMap, new Point(0, 0), _world.Players[0]));

        Assert.Same(_firstMap, _world.CurrentMap);
        Assert.True(_firstMap.InhabitantExists(_hero));
    }

    [Fact]
    public void TransitionToTheSameMap_TeleportsTheHeroWithoutChangingTheTurnOrder()
    {
        Point teleportPosition = new Point(1, 2);
        Point destination = new Point(8, 1);
        _firstMap.AddTransition(teleportPosition, new MapTransition(_firstMap, destination));
        _firstMap.AddTransition(destination + East, new MapTransition(_firstMap, new Point(1, 1)));
        int localTurns = _local.GetActionCalls;

        Walk(new Point(0, 1));

        Assert.Same(_firstMap, _world.CurrentMap);
        Assert.Equal(destination, _firstMap.GetInhabitantPosition(_hero));
        Assert.Equal(new CharacterTeleportedEvent(_hero, teleportPosition, destination), Assert.Single(_eventBag.Events.OfType<CharacterTeleportedEvent>()));
        Assert.Empty(_eventBag.Events.OfType<CharacterChangedMapEvent>());
        Assert.Equal(TileVisibility.Visible, _firstMap.GetVisibility(destination + East));
        Assert.Equal(localTurns, _local.GetActionCalls);

        Walk(East);

        Assert.Equal(new Point(1, 1), _firstMap.GetInhabitantPosition(_hero));
        Assert.Equal(localTurns + 1, _local.GetActionCalls);
        Assert.Same(_hero, _world.CurrentCharacter());
    }

    [Fact]
    public void Teleport_DestinationOccupied_TheHeroAppearsNextToIt()
    {
        _firstMap.AddTransition(new Point(1, 2), new MapTransition(_firstMap, new Point(5, 5)));

        Walk(new Point(0, 1));

        Assert.True(ConsoleRoguelike.Shared.PointExtensions.IsAdjacent(_firstMap.GetInhabitantPosition(_hero), new Point(5, 5)));
    }

    [Fact]
    public void Teleport_NoFreeDestination_TheHeroStaysOnTheTransition()
    {
        Point closedPosition = new Point(9, 9);
        _firstMap.SetTile(8, 9, Tile.StoneWall);
        _firstMap.SetTile(9, 8, Tile.StoneWall);
        _firstMap.AddInhabitant(new TestCreature(), closedPosition);
        _firstMap.AddTransition(new Point(1, 2), new MapTransition(_firstMap, closedPosition));

        new WalkAction(new Point(0, 1)).Perform(_hero, _world, _eventBag);

        Assert.Equal(new Point(1, 2), _firstMap.GetInhabitantPosition(_hero));
        Assert.Empty(_eventBag.Events.OfType<CharacterTeleportedEvent>());
    }

    [Fact]
    public void WalkingOutOfAConnectedBorder_TakesTheHeroToTheOtherMapAndBack()
    {
        _firstMap.ConnectBorder(MapBorder.West, _otherMap);

        Walk(new Point(-1, 0));
        Walk(new Point(-1, 0));
        Assert.Same(_otherMap, _world.CurrentMap);
        Assert.Equal(new Point(9, 1), _otherMap.GetInhabitantPosition(_hero));
        Assert.Equal(new CharacterChangedMapEvent(_hero, _firstMap, _otherMap, new Point(9, 1)), _eventBag.Events.Last());
        Assert.Single(_eventBag.Events.OfType<CharacterWalkedEvent>());

        _engine.Next(_eventBag);
        Walk(East);
        Assert.Same(_firstMap, _world.CurrentMap);
        Assert.Equal(new Point(0, 1), _firstMap.GetInhabitantPosition(_hero));
    }

    [Fact]
    public void WalkingOutOfTheMap_WhereItCantBeLeft_IsRejected()
    {
        _firstMap.ConnectBorder(MapBorder.West, _otherMap);
        ActionResult ValidateFrom(Character character, Point position, Point direction)
        {
            _firstMap.MoveInhabitant(character, position);
            return new WalkAction(direction).Validate(character, _world);
        }

        Assert.IsType<SuccessfulActionResult>(ValidateFrom(_hero, new Point(0, 4), new Point(-1, 0)));
        Assert.IsType<InvalidMovementResult>(ValidateFrom(_hero, new Point(0, 4), new Point(-1, 1)));
        Assert.IsType<InvalidMovementResult>(ValidateFrom(_hero, new Point(0, 0), new Point(-1, 0)));
        Assert.IsType<InvalidMovementResult>(ValidateFrom(_hero, new Point(0, 9), new Point(-1, 0)));
        Assert.IsType<InvalidMovementResult>(ValidateFrom(_hero, new Point(9, 4), East));
        Assert.IsType<InvalidMovementResult>(ValidateFrom(_hero, new Point(4, 0), new Point(0, -1)));
        Assert.IsType<InvalidMovementResult>(ValidateFrom(_local, new Point(0, 5), new Point(-1, 0)));
    }
}
