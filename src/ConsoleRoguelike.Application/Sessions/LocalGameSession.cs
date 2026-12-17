using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Engine;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.Application.Sessions;

/// <summary>
/// A single-player game played on this machine by its own <see cref="GameEngine"/>, with no server. The game itself goes through
/// a local server (<see cref="NetworkGameSession"/>); this one plays synchronously, which the UI tests rely on: it has no clock,
/// so continuous time only moves with <see cref="Tick"/>.
/// </summary>
public class LocalGameSession : GameSession
{
    public event GameSession.OnInvalidActionResultNotification OnInvalidActionResult;
    public event GameSession.OnActionRefusedNotification OnActionRefused;

    //The world is never replaced, nobody else plays and there is no connection to lose.
    public event GameSession.OnWorldReplacedNotification OnWorldReplaced { add { } remove { } }
    public event GameSession.OnPlayerConnectionNotification OnPlayerConnectionChanged { add { } remove { } }
    public event GameSession.OnDisconnectedNotification OnDisconnected { add { } remove { } }

    public World World { get; private set; }
    public PlayerCharacter Hero { get; private set; }
    public bool IsMyTurn => TimeSystems.Get(World.TimeMode).CanAct(World, Hero);
    public TimeMode TimeMode => World.TimeMode;
    public CharacterAction QueuedAction => TimeSystems.Get(World.TimeMode).ReplacesActions && Hero.HasNextAction ? _lastAction : null;

    private readonly GameEngine _engine;
    private CharacterAction _lastAction;
    private TimeMode? _wantedTimeMode;
    private int? _wantedSpeed;
    private bool _tickPending;

    public LocalGameSession(World world, Logger logger)
    {
        World = world ?? throw new ArgumentNullException(nameof(world));
        if (world.Players.Count != 1)
            throw new ArgumentException($"A local game has a single player, but the world has {world.Players.Count}", nameof(world));

        Hero = world.Players[0];
        _engine = new GameEngine(world, logger);
        _engine.OnInvalidActionResult += OnEngineInvalidActionResult;
    }

    public bool IsAway(PlayerCharacter player)
    {
        return false;
    }

    public bool Update(EventBag eventBag)
    {
        bool played;
        if (_wantedTimeMode is { } timeMode)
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

    /// <summary>
    /// A tick of the clock this session doesn't have. The next <see cref="Update"/> plays it.
    /// </summary>
    public void Tick()
    {
        _tickPending = true;
    }

    public void SetTimeMode(TimeMode timeMode)
    {
        _wantedTimeMode = timeMode;
    }

    public void SetSpeed(int speed)
    {
        _wantedSpeed = speed;
    }

    //Its ticks don't come from a clock, so nothing waits.
    public void SetPresenting(bool presenting)
    {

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

    private void OnEngineInvalidActionResult(Character performer, CharacterAction action, ActionResult actionResult)
    {
        if (performer == Hero)
            OnInvalidActionResult?.Invoke(action, actionResult);
    }
}
