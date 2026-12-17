using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Engine;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.Networking.Connections;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.Application.Tests.Fixtures;

/// <summary>
/// A session over a local engine for worlds with several players, as a networked game would have. The hero is the first player.
/// The test decides who is away, can take the turn away from the hero, ticks the clock, and raises the network events.
/// </summary>
public class TestGameSession : GameSession
{
    public event GameSession.OnInvalidActionResultNotification OnInvalidActionResult;
    public event GameSession.OnActionRefusedNotification OnActionRefused;
    public event GameSession.OnWorldReplacedNotification OnWorldReplaced;
    public event GameSession.OnPlayerConnectionNotification OnPlayerConnectionChanged;
    public event GameSession.OnDisconnectedNotification OnDisconnected;

    private readonly GameEngine _engine;
    private CharacterAction _lastAction;
    private TimeMode? _wantedTimeMode;
    private int? _wantedSpeed;
    private bool _tickPending;
    private bool _failurePending;

    public World World { get; }
    public PlayerCharacter Hero { get; }
    public HashSet<PlayerCharacter> AwayPlayers { get; } = new HashSet<PlayerCharacter>();

    /// <summary>
    /// When false, it is never the hero's turn, as while waiting for the server.
    /// </summary>
    public bool CanPlay { get; set; } = true;

    public bool IsMyTurn => CanPlay && !World.AllPlayersDead && TimeSystems.Get(World.TimeMode).CanAct(World, Hero);
    public TimeMode TimeMode => World.TimeMode;
    public CharacterAction QueuedAction => World.TimeMode is TimeMode.Continuous && Hero.HasNextAction ? _lastAction : null;

    public TestGameSession(World world)
    {
        World = world;
        Hero = world.Players[0];
        _engine = new GameEngine(world, new NullLogger());
        _engine.OnInvalidActionResult += (performer, action, result) =>
        {
            if (performer == Hero)
                OnInvalidActionResult?.Invoke(action, result);
        };
    }

    public bool IsAway(PlayerCharacter player)
    {
        return AwayPlayers.Contains(player);
    }

    public bool Update(EventBag eventBag)
    {
        if (!CanPlay)
            return false;

        bool played;
        if (_failurePending)
        {
            _failurePending = false;
            _engine.RecoverFromFailedTick(eventBag);
            played = true;
        }
        else if (_wantedTimeMode is { } timeMode)
        {
            _wantedTimeMode = null;
            played = _engine.SetTimeMode(timeMode, Hero, eventBag);
        }
        else if (_wantedSpeed is { } speed)
        {
            _wantedSpeed = null;
            played = _engine.SetSpeed(speed, Hero, eventBag);
        }
        else if (_tickPending)
        {
            _tickPending = false;
            played = _engine.Tick(eventBag);
        }
        else
        {
            played = _engine.Next(eventBag);
        }

        return played || eventBag.HasEvents();
    }

    public void SubmitAction(CharacterAction action)
    {
        if (!IsMyTurn)
        {
            OnActionRefused?.Invoke();
            return;
        }

        _lastAction = action;
        Hero.SetNextAction(action);
    }

    public void SetTimeMode(TimeMode timeMode)
    {
        _wantedTimeMode = timeMode;
    }

    public void SetSpeed(int speed)
    {
        _wantedSpeed = speed;
    }

    /// <summary>
    /// What the screens last told: the test ticks it, so nothing waits.
    /// </summary>
    public bool IsPresenting { get; private set; }

    public void SetPresenting(bool presenting)
    {
        IsPresenting = presenting;
    }

    public void Tick()
    {
        _tickPending = true;
    }

    /// <summary>
    /// The next update is the server's way out of a tick that failed.
    /// </summary>
    public void FailTick()
    {
        _failurePending = true;
    }

    public void RaisePlayerConnectionChanged(PlayerCharacter player, bool connected)
    {
        if (connected)
            AwayPlayers.Remove(player);
        else
            AwayPlayers.Add(player);
        OnPlayerConnectionChanged?.Invoke(player, connected);
    }

    public void RaiseDisconnected(ConnectionClosure closure)
    {
        OnDisconnected?.Invoke(closure);
    }

    public void RaiseWorldReplaced()
    {
        OnWorldReplaced?.Invoke();
    }
}
