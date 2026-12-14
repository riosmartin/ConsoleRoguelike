using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Engine;
using ConsoleRoguelike.Networking.Connections;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.Application.Tests.Fixtures;

/// <summary>
/// A session over a local engine for worlds with several players, as a networked game would have. The hero is the first player.
/// The test decides who is away, can take the turn away from the hero, and raises the network events.
/// </summary>
public class TestGameSession : GameSession
{
    public event GameSession.OnInvalidActionResultNotification OnInvalidActionResult;
    public event GameSession.OnActionRefusedNotification OnActionRefused;
    public event GameSession.OnWorldReplacedNotification OnWorldReplaced;
    public event GameSession.OnPlayerConnectionNotification OnPlayerConnectionChanged;
    public event GameSession.OnDisconnectedNotification OnDisconnected;

    private readonly GameEngine _engine;

    public World World { get; }
    public PlayerCharacter Hero { get; }
    public HashSet<PlayerCharacter> AwayPlayers { get; } = new HashSet<PlayerCharacter>();

    /// <summary>
    /// When false, it is never the hero's turn, as while waiting for the server.
    /// </summary>
    public bool CanPlay { get; set; } = true;

    public bool IsMyTurn => CanPlay && !World.AllPlayersDead && World.CurrentCharacter() == Hero && Hero.TurnState == TurnState.PlayingTurn;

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
