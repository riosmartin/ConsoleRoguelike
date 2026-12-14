using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Creation;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Multiplayer.Serialization;
using ConsoleRoguelike.Multiplayer.Sync;
using ConsoleRoguelike.Networking.Client;
using ConsoleRoguelike.Networking.Connections;
using ConsoleRoguelike.Networking.Messages;
using ConsoleRoguelike.Networking.Transports;
using ConsoleRoguelike.Shared.Logging;
using System.Collections.Concurrent;

namespace ConsoleRoguelike.Multiplayer.Client;

/// <summary>
/// A player's side of the game: the lobby, and a copy of the world (<see cref="WorldReplica"/>) that only the server's messages change.
/// Messages arrive on a network thread and wait in a queue; the game thread handles them in <see cref="Update"/>, which applies at
/// most one state update each time, so its events can be presented before the next one, as with a local engine.
/// A replica that doesn't hash as the server's world, or a missed update, makes it ask for a full snapshot.
/// </summary>
public class GameClient : IAsyncDisposable
{
    public delegate void ActionRejectedNotification(ActionRejectionReason reason, ActionResult result);
    public delegate void WorldReplacedNotification();
    public delegate void PlayerConnectionNotification(GamePlayer player, bool connected);

    /// <summary>
    /// The server didn't perform an action this player sent. Raised from <see cref="Update"/>.
    /// </summary>
    public event ActionRejectedNotification ActionRejected;

    /// <summary>
    /// A full snapshot replaced the world: the game started, this player came back, or a resync. Raised from <see cref="Update"/>.
    /// </summary>
    public event WorldReplacedNotification WorldReplaced;

    /// <summary>
    /// A player of the game left or came back. Raised from <see cref="Update"/>.
    /// </summary>
    public event PlayerConnectionNotification PlayerConnectionChanged;

    private readonly NetworkIds _ids = new NetworkIds();
    private readonly StateJsonSerializer _states;
    private readonly WorldProperties _properties;
    private readonly Logger _logger;
    private readonly NetworkClient _network;
    private readonly ConcurrentQueue<object> _incoming = new ConcurrentQueue<object>();
    private readonly HashSet<int> _awayPlayers = new HashSet<int>();
    private WorldReplica _replica;
    private int _nextRequestId;
    private bool _actionPending;
    private volatile bool _awaitingApproval;

    public LobbyState Lobby { get; private set; }
    public CharacterChoiceResult CharacterChoice { get; private set; }
    public World World => _replica?.World;
    public PlayerCharacter Hero { get; private set; }
    public int? PlayerId => _network.PlayerId;
    public IReadOnlyList<GamePlayer> Players { get; private set; } = new List<GamePlayer>();
    public IReadOnlyCollection<int> AwayPlayers => _awayPlayers;
    public int Version { get; private set; }
    public bool IsWaitingForResync { get; private set; }
    public bool IsConnected => _network.IsConnected;

    /// <summary>
    /// While joining: the server asked the host, who hasn't answered yet.
    /// </summary>
    public bool IsAwaitingApproval => _awaitingApproval && PlayerId is null;

    /// <summary>
    /// An action was sent and the server hasn't answered yet, with an update or a rejection.
    /// </summary>
    public bool IsActionPending => _actionPending;

    /// <summary>
    /// Why the connection closed, once it did.
    /// </summary>
    public ConnectionClosure Disconnection { get; private set; }

    /// <summary>
    /// Whether this player can act now: it is its hero's turn, no action is waiting for an answer, and the replica is in sync.
    /// </summary>
    public bool IsMyTurn => World is not null && Hero is not null && !_actionPending && !IsWaitingForResync && !World.AllPlayersDead
                            && World.CurrentCharacter() == Hero && Hero.TurnState == TurnState.PlayingTurn;

    public GameClient(Transport transport, ConnectionSettings settings, GameTypeNames typeNames, WorldProperties properties, Logger logger = null)
    {
        _states = new StateJsonSerializer(typeNames);
        _properties = properties ?? throw new ArgumentNullException(nameof(properties));
        _logger = logger ?? new NullLogger();
        _network = new NetworkClient(transport, GameProtocol.CreateSerializer(typeNames, _ids), settings, _logger);
        _network.MessageReceived += OnNetworkMessage;
        _network.Disconnected += closure => _incoming.Enqueue(closure);
        _network.AwaitingApproval += () => _awaitingApproval = true;
    }

    public Task<JoinResult> JoinAsync(string playerName, string buildFingerprint, CancellationToken cancellationToken = default)
    {
        return _network.JoinAsync(new Hello(GameProtocol.Version, buildFingerprint, playerName), cancellationToken);
    }

    public Task<bool> SetReadyAsync(bool ready)
    {
        return _network.SendAsync(new SetReady(ready));
    }

    public Task<bool> StartGameAsync()
    {
        CharacterChoice = null;
        return _network.SendAsync(new StartGame());
    }

    public Task<bool> SubmitCharacterAsync(int requestId, int seed, CharacterBuild build)
    {
        return _network.SendAsync(new SubmitCharacter(requestId, seed, build));
    }

    public Task<bool> EditCharacterAsync(int seed)
    {
        return _network.SendAsync(new EditCharacter(seed));
    }

    public Task<bool> SelectCharacterAsync(int requestId, Guid characterId)
    {
        return _network.SendAsync(new SelectCharacter(requestId, characterId));
    }

    /// <summary>
    /// Sends the action the hero will perform, if it is its turn.
    /// </summary>
    /// <returns>Whether it was sent.</returns>
    public async Task<bool> SubmitActionAsync(CharacterAction action)
    {
        if (!IsMyTurn)
            return false;

        _actionPending = true;
        if (await _network.SendAsync(new SubmitAction(++_nextRequestId, StateValues.Capture(action))))
            return true;

        _actionPending = false;
        return false;
    }

    public Task LeaveAsync(string reason)
    {
        return _network.DisconnectAsync(reason);
    }

    public async ValueTask DisposeAsync()
    {
        await _network.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Handles the messages that arrived, and applies at most one state update, adding its events to the bag.
    /// </summary>
    /// <returns>Whether a state update was applied.</returns>
    public bool Update(EventBag eventBag)
    {
        while (_incoming.TryDequeue(out object message))
        {
            if (message is StateUpdate update)
            {
                if (TryApply(update, eventBag))
                    return true;
            }
            else
            {
                Handle(message);
            }
        }

        return false;
    }

    private void OnNetworkMessage(object message)
    {
        //The next message may refer to these ids, and it is read on this thread as soon as this one is handled.
        if (message is FullSnapshot snapshot)
            _ids.Reset(snapshot.NetworkIds);
        else if (message is NetworkIdsAssigned assigned)
            assigned.Ids.ForEach(x => _ids.Assign(x));

        _incoming.Enqueue(message);
    }

    private bool TryApply(StateUpdate update, EventBag eventBag)
    {
        if (_replica is null || IsWaitingForResync || update.Version <= Version)
            return false;

        if (update.Version != Version + 1)
        {
            _logger.Warning($"Update {update.Version} arrived after {Version}");
            RequestResync();
            return false;
        }

        (List<Event> events, bool matches) = _replica.Apply(update, _ids);
        Version = update.Version;
        _actionPending = false;
        events.ForEach(eventBag.AddEvent);

        if (!matches)
        {
            _logger.Warning($"The world doesn't match the server's after update {update.Version}");
            RequestResync();
        }
        return true;
    }

    private void Handle(object message)
    {
        switch (message)
        {
            case FullSnapshot snapshot:
                _replica = new WorldReplica(_states.DeserializeWorldCompressed(snapshot.World), _properties, _states);
                Players = snapshot.Players;
                _awayPlayers.Clear();
                _awayPlayers.UnionWith(snapshot.Players.Where(x => !x.Connected).Select(x => x.PlayerId));
                GamePlayer me = snapshot.Players.Single(x => x.PlayerId == PlayerId);
                Hero = (PlayerCharacter)_replica.Resolver.ResolveEntity(me.CharacterId);
                Version = snapshot.Version;
                IsWaitingForResync = false;
                _actionPending = false;
                WorldReplaced?.Invoke();
                break;
            case LobbyState lobby:
                Lobby = lobby;
                if (!lobby.InGame && _replica is not null && World.AllPlayersDead)
                {
                    _replica = null;
                    Hero = null;
                }
                break;
            case CharacterChoiceResult choice:
                CharacterChoice = choice;
                break;
            case Messages.PlayerConnectionChanged connection:
                bool changed = connection.Connected ? _awayPlayers.Remove(connection.PlayerId) : _awayPlayers.Add(connection.PlayerId);
                GamePlayer player = Players.FirstOrDefault(x => x.PlayerId == connection.PlayerId);
                if (changed && player is not null)
                    PlayerConnectionChanged?.Invoke(player, connection.Connected);
                break;
            case Messages.ActionRejected rejected:
                _actionPending = false;
                ActionResult result = rejected.Result is null || _replica is null ? null : (ActionResult)StateValues.Restore(rejected.Result, typeof(ActionResult), _replica.Resolver);
                ActionRejected?.Invoke(rejected.Reason, result);
                break;
            case ConnectionClosure closure:
                Disconnection = closure;
                break;
        }
    }

    private void RequestResync()
    {
        IsWaitingForResync = true;
        _ = _network.SendAsync(new RequestResync(Version));
    }
}
