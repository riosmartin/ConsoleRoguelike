using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.Application.Tests.Sessions;

/// <summary>
/// The session that plays the game with a local engine: actions sent by the screens are performed by the engine on the next update.
/// </summary>
public class LocalGameSessionTests
{
    private readonly TestWorldBuilder _builder = new TestWorldBuilder();
    private readonly EventBag _eventBag = new EventBag();

    [Fact]
    public void Constructor_WithoutWorld_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new LocalGameSession(null, new NullLogger()));
    }

    [Fact]
    public void Constructor_WithoutLogger_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new LocalGameSession(_builder.Build(), null));
    }

    [Fact]
    public void Constructor_WorldWithSeveralPlayers_Throws()
    {
        World world = new World(new List<PlayerCharacter> { new Hero(Guid.NewGuid(), "Ana", 100, 100), new Hero(Guid.NewGuid(), "Bo", 100, 100) }, null);

        Assert.Throws<ArgumentException>(() => new LocalGameSession(world, new NullLogger()));
    }

    [Fact]
    public void Hero_IsTheWorldsOnlyPlayer()
    {
        World world = _builder.Build();

        Assert.Same(world.Players[0], new LocalGameSession(world, new NullLogger()).Hero);
    }

    [Fact]
    public void World_IsTheGivenWorld()
    {
        World world = _builder.Build();

        Assert.Same(world, new LocalGameSession(world, new NullLogger()).World);
    }

    [Fact]
    public void Update_NoActionSubmitted_StopsWhenTheHeroMustAct()
    {
        World world = _builder.Build();
        LocalGameSession session = new LocalGameSession(world, new NullLogger());

        session.Update(_eventBag);

        Assert.Same(world.Players[0], world.CurrentCharacter());
        Assert.Equal(TurnState.PlayingTurn, world.Players[0].TurnState);
    }

    [Fact]
    public void SubmitAction_IsPerformedOnTheNextUpdate()
    {
        World world = _builder.WithHeroAt(new Point(5, 5)).Build();
        LocalGameSession session = new LocalGameSession(world, new NullLogger());
        session.Update(_eventBag);

        session.SubmitAction(new WalkAction(new Point(1, 0)));

        Assert.Equal(new Point(5, 5), world.CurrentMap.GetInhabitantPosition(world.Players[0]));

        session.Update(_eventBag);

        Assert.Equal(new Point(6, 5), world.CurrentMap.GetInhabitantPosition(world.Players[0]));
        Assert.Contains(_eventBag.Events, x => x is CharacterWalkedEvent);
    }

    [Fact]
    public void SubmitAction_InvalidAction_RaisesOnInvalidActionResultAndKeepsTheHeroTurn()
    {
        World world = _builder.WithHeroAt(new Point(5, 5)).WithTile(new Point(6, 5), Tile.StoneWall).Build();
        LocalGameSession session = new LocalGameSession(world, new NullLogger());
        List<(CharacterAction Action, ActionResult Result)> invalidActions = new List<(CharacterAction, ActionResult)>();
        session.OnInvalidActionResult += (action, result) => invalidActions.Add((action, result));
        session.Update(_eventBag);
        WalkAction walkIntoWall = new WalkAction(new Point(1, 0));

        session.SubmitAction(walkIntoWall);
        session.Update(_eventBag);

        (CharacterAction Action, ActionResult Result) invalidAction = Assert.Single(invalidActions);
        Assert.Same(walkIntoWall, invalidAction.Action);
        Assert.IsType<InvalidMovementResult>(invalidAction.Result);
        Assert.Equal(new Point(5, 5), world.CurrentMap.GetInhabitantPosition(world.Players[0]));
        Assert.Same(world.Players[0], world.CurrentCharacter());
    }
}
