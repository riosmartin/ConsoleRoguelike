using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Multiplayer.Client;
using ConsoleRoguelike.Multiplayer.Messages;

namespace ConsoleRoguelike.Application.Sessions;

/// <summary>
/// A game played through a server (in every mode: single player has a server in the same process). The world is the client's copy,
/// which only the server changes. It keeps showing the world it got even after the game ends and the client lets it go.
/// </summary>
public class NetworkGameSession : GameSession, IDisposable
{
    public event GameSession.OnInvalidActionResultNotification OnInvalidActionResult;
    public event GameSession.OnActionRefusedNotification OnActionRefused;
    public event GameSession.OnWorldReplacedNotification OnWorldReplaced;
    public event GameSession.OnPlayerConnectionNotification OnPlayerConnectionChanged;
    public event GameSession.OnDisconnectedNotification OnDisconnected;

    private readonly GameClient _client;
    private CharacterAction _lastAction;
    private bool _disconnectionReported;

    public World World { get; private set; }
    public PlayerCharacter Hero { get; private set; }
    public TimeMode TimeMode => World.TimeMode;
    public CharacterAction QueuedAction => _client.IsActionQueued ? _lastAction : null;
    public bool IsMyTurn => _client.World == World && _client.Disconnection is null && _client.IsMyTurn;

    public NetworkGameSession(GameClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
        World = client.World ?? throw new ArgumentException("The client has no world yet", nameof(client));
        Hero = client.Hero;
        _client.ActionRejected += OnClientActionRejected;
        _client.WorldReplaced += OnClientWorldReplaced;
        _client.PlayerConnectionChanged += OnClientPlayerConnectionChanged;
    }

    public bool IsAway(PlayerCharacter player)
    {
        GamePlayer gamePlayer = _client.Players.FirstOrDefault(x => x.CharacterId == player.Id);
        return gamePlayer is not null && _client.AwayPlayers.Contains(gamePlayer.PlayerId);
    }

    public bool Update(EventBag eventBag)
    {
        bool updated = _client.Update(eventBag);
        if (_client.Disconnection is not null && !_disconnectionReported)
        {
            _disconnectionReported = true;
            OnDisconnected?.Invoke(_client.Disconnection);
        }
        return updated;
    }

    public void SubmitAction(CharacterAction action)
    {
        if (!IsMyTurn)
        {
            OnActionRefused?.Invoke();
            return;
        }

        _lastAction = action;
        _ = _client.SubmitActionAsync(action);
    }

    public void SetTimeMode(TimeMode timeMode)
    {
        _ = _client.SetTimeModeAsync(timeMode);
    }

    public void SetSpeed(int speed)
    {
        _ = _client.SetSpeedAsync(speed);
    }

    public void SetPresenting(bool presenting)
    {
        _ = _client.SetPresentingAsync(presenting);
    }

    /// <summary>
    /// Stops listening to the client, when another session takes over (a new game).
    /// </summary>
    public void Dispose()
    {
        _client.ActionRejected -= OnClientActionRejected;
        _client.WorldReplaced -= OnClientWorldReplaced;
        _client.PlayerConnectionChanged -= OnClientPlayerConnectionChanged;
    }

    private void OnClientActionRejected(ActionRejectionReason reason, ActionResult result)
    {
        //What was chosen before travelling or pausing isn't the player's mistake.
        if (reason == ActionRejectionReason.OutOfDate)
            return;

        if (reason == ActionRejectionReason.Invalid && _lastAction is not null)
            OnInvalidActionResult?.Invoke(_lastAction, result);
        else
            OnActionRefused?.Invoke();
    }

    private void OnClientWorldReplaced()
    {
        World = _client.World;
        Hero = _client.Hero;
        OnWorldReplaced?.Invoke();
    }

    private void OnClientPlayerConnectionChanged(GamePlayer player, bool connected)
    {
        PlayerCharacter character = World.Players.FirstOrDefault(x => x.Id == player.CharacterId);
        if (character is not null && character != Hero)
            OnPlayerConnectionChanged?.Invoke(character, connected);
    }
}
