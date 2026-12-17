using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.Application.Tests.Sessions;

/// <summary>
/// The session the screens play with through a server: a single-player game, with its server in memory.
/// </summary>
public class NetworkGameSessionTests : IAsyncLifetime
{
    private OnlineGame _game;
    private NetworkGameSession _session;

    public async Task InitializeAsync()
    {
        _game = OnlineGame.CreateSinglePlayer(new NullLogger(), startingTimeMode: TimeMode.TurnBased);
        await _game.JoinAsync(OnlineGame.SinglePlayerName);
        await StartOnlineGame.PlayAsync(_game);
        _session = _game.GetSession();
        WaitForMyTurn();
    }

    public async Task DisposeAsync()
    {
        await _game.DisposeAsync();
    }

    private void WaitForMyTurn()
    {
        Polling.Until(() => _session.IsMyTurn, () => _session.Update(new EventBag()), "the hero's turn");
    }

    private Point FreeDirection()
    {
        World world = _session.World;
        Point position = world.CurrentMap.GetInhabitantPosition(_session.Hero);
        return new[] { new Point(1, 0), new Point(0, 1), new Point(-1, 0), new Point(0, -1) }
            .First(x => !world.CurrentMap.IsOutOfBounds(position + x) && world.CurrentMap.Tiles[(position + x).X, (position + x).Y].IsWalkable()
                        && !world.CurrentMap.IsOccupied(position + x) && world.CurrentMap.GetTransitionAt(position + x) is null);
    }

    [Fact]
    public async Task Constructor_ClientWithoutWorld_Throws()
    {
        await using OnlineGame guest = OnlineGame.CreateGuest("127.0.0.1", 1, new NullLogger());

        Assert.Throws<ArgumentException>(() => new NetworkGameSession(guest.Client));
        Assert.Throws<ArgumentNullException>(() => new NetworkGameSession(null));
    }

    [Fact]
    public void WorldAndHero_AreTheClients()
    {
        Assert.Same(_game.Client.World, _session.World);
        Assert.Same(_game.Client.Hero, _session.Hero);
        Assert.False(_session.IsAway(_session.Hero));
    }

    [Fact]
    public void SubmitAction_OnTheHeroTurn_IsPerformedByTheServer()
    {
        Point start = _session.World.CurrentMap.GetInhabitantPosition(_session.Hero);
        Point direction = FreeDirection();
        EventBag eventBag = new EventBag();
        bool updated = false;

        _session.SubmitAction(new WalkAction(direction));
        Assert.False(_session.IsMyTurn);
        Polling.Until(() => updated, () => updated |= _session.Update(eventBag), "the update");

        Assert.Equal(start + direction, _session.World.CurrentMap.GetInhabitantPosition(_session.Hero));
        Assert.Contains(eventBag.Events, x => x is CharacterWalkedEvent);
    }

    [Fact]
    public void SubmitAction_WhileAnotherWaitsForTheServer_IsRefused()
    {
        int refusals = 0;
        _session.OnActionRefused += () => refusals++;

        _session.SubmitAction(new WalkAction(FreeDirection()));
        _session.SubmitAction(new PassAction());

        Assert.Equal(1, refusals);
    }

    [Fact]
    public void InvalidAction_IsReportedWithTheActionSent()
    {
        List<(CharacterAction Action, ActionResult Result)> invalid = new List<(CharacterAction, ActionResult)>();
        _session.OnInvalidActionResult += (action, result) => invalid.Add((action, result));
        WalkAction tooFar = new WalkAction(new Point(2, 0));

        _session.SubmitAction(tooFar);
        Polling.Until(() => invalid.Count == 1, () => _session.Update(new EventBag()), "the rejection");

        Assert.Same(tooFar, invalid[0].Action);
        Assert.IsType<OutOfRangeResult>(invalid[0].Result);
        WaitForMyTurn();
    }

    [Fact]
    public async Task LostConnection_IsReportedOnce()
    {
        List<string> reasons = new List<string>();
        _session.OnDisconnected += closure => reasons.Add(closure.Detail);

        await _game.Server.StopAsync("Closing time");
        Polling.Until(() => reasons.Count == 1, () => _session.Update(new EventBag()), "the disconnection");
        _session.Update(new EventBag());

        Assert.Contains("Closing time", Assert.Single(reasons));
        Assert.False(_session.IsMyTurn);
    }

    [Fact]
    public void Dispose_StopsFollowingTheClient()
    {
        int refusals = 0;
        _session.OnActionRefused += () => refusals++;
        _session.SubmitAction(new WalkAction(new Point(2, 0)));

        _session.Dispose();
        Polling.Until(() => !_game.Client.IsActionPending, () => _game.Client.Update(new EventBag()), "the rejection");

        Assert.Equal(0, refusals);
    }
}
