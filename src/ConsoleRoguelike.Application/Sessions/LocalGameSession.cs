using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Engine;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.Application.Sessions;

/// <summary>
/// A single-player game played on this machine by its own <see cref="GameEngine"/>, with no server. The game itself goes through
/// a local server (<see cref="NetworkGameSession"/>); this one plays synchronously, which the UI tests rely on.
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
    public bool IsMyTurn => !World.AllPlayersDead && World.CurrentCharacter() == Hero && Hero.TurnState == TurnState.PlayingTurn;

    private readonly GameEngine _engine;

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
        _engine.Next(eventBag);
        return eventBag.HasEvents();
    }

    public void SubmitAction(CharacterAction action)
    {
        if (!IsMyTurn)
        {
            OnActionRefused?.Invoke();
            return;
        }

        Hero.SetNextAction(action);
    }

    private void OnEngineInvalidActionResult(Character performer, CharacterAction action, ActionResult actionResult)
    {
        if (performer == Hero)
            OnInvalidActionResult?.Invoke(action, actionResult);
    }
}
