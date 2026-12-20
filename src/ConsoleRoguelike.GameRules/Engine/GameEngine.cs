using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.GameRules.Engine;

/// <summary>
/// Plays a world with the <see cref="TimeSystem"/> of its time mode.
/// </summary>
public class GameEngine
{
    public delegate void OnInvalidActionResultNotification(Character performer, CharacterAction action, ActionResult actionResult);
    public event OnInvalidActionResultNotification OnInvalidActionResult;
    public World World { get; private set; }

    private readonly TurnProcessor _turnProcessor;
    private bool _initialDiscoveriesChecked;

    public GameEngine(World world) : this(world, new NullLogger())
    {

    }

    public GameEngine(World world, Logger logger)
    {
        World = world;
        _turnProcessor = new TurnProcessor(logger);
        _turnProcessor.OnInvalidActionResult += (performer, action, result) => OnInvalidActionResult?.Invoke(performer, action, result);
    }

    /// <summary>
    /// Plays what doesn't need time to pass. In turn-based time, the turns until a player has to act.
    /// </summary>
    /// <returns>Whether anything was played.</returns>
    public bool Next(EventBag eventBag)
    {
        TimeSystem timeSystem = TimeSystems.Get(World.TimeMode);
        bool discovered = !timeSystem.UsesClock && DiscoverInitially(eventBag);
        return timeSystem.Next(World, _turnProcessor, eventBag) || discovered;
    }

    /// <summary>
    /// Plays what a tick of the clock allows. In turn-based time, nothing. In continuous time, the rest of the round.
    /// </summary>
    /// <returns>Whether anything was played.</returns>
    public bool Tick(EventBag eventBag)
    {
        TimeSystem timeSystem = TimeSystems.Get(World.TimeMode);
        bool discovered = timeSystem.UsesClock && DiscoverInitially(eventBag);
        bool played = timeSystem.Tick(World, _turnProcessor, eventBag);
        if (timeSystem.UsesClock && eventBag.PlayerAttacked)
        {
            eventBag.PlayerAttacked = false;
            SetTimeMode(TimeMode.TurnBased, null, eventBag);
        }
        return played || discovered;
    }

    private bool DiscoverInitially(EventBag eventBag)
    {
        if (_initialDiscoveriesChecked)
            return false;

        _initialDiscoveriesChecked = true;
        return World.UpdatePlayerDiscoveries(eventBag);
    }

    /// <summary>
    /// Changes how time passes, between two turns or ticks: what travelling left is finished first, and switching to turn-based time
    /// waits for a player without giving the NPCs a move.
    /// </summary>
    /// <returns>Whether it changed.</returns>
    public bool SetTimeMode(TimeMode timeMode, PlayerCharacter changedBy, EventBag eventBag)
    {
        if (World.TimeMode == timeMode)
            return false;

        TimeSystems.Get(World.TimeMode).Next(World, _turnProcessor, eventBag);

        TimeSystem timeSystem = TimeSystems.Get(timeMode);
        World.SetTimeMode(timeMode);
        timeSystem.Enter(World);
        if (changedBy is null)
            eventBag.AddEvent(new CombatTimeModeChangedEvent());
        else
            eventBag.AddEvent(new TimeModeChangedEvent(timeMode, changedBy));
        timeSystem.Next(World, _turnProcessor, eventBag);
        return true;
    }

    /// <summary>
    /// Changes how fast continuous time passes. It can change in turn-based time too, for when time is continuous again.
    /// </summary>
    /// <returns>Whether it changed.</returns>
    public bool SetSpeed(int speed, PlayerCharacter changedBy, EventBag eventBag)
    {
        if (World.Speed == speed)
            return false;

        World.SetSpeed(speed);
        eventBag.AddEvent(new GameSpeedChangedEvent(speed, changedBy));
        return true;
    }

    /// <summary>
    /// After playing a tick failed, switches to turn-based time, so it doesn't fail again on every tick: the turn of the NPC that was
    /// playing is given up, and a player is waited for. Nobody chose the switch, so there is no <see cref="TimeModeChangedEvent"/>.
    /// </summary>
    public void RecoverFromFailedTick(EventBag eventBag)
    {
        TimeSystem timeSystem = TimeSystems.Get(TimeMode.TurnBased);
        World.SetTimeMode(TimeMode.TurnBased);
        timeSystem.Enter(World);
        if (World.AllPlayersDead)
            return;

        Character current = World.CurrentCharacter();
        if (current is not PlayerCharacter && current.TurnState is TurnState.PlayingTurn && World.CurrentMap.InhabitantExists(current))
            current.Pass(World, eventBag);
        timeSystem.Next(World, _turnProcessor, eventBag);
    }
}
