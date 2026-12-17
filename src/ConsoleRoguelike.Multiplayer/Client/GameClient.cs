using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Creation;
using ConsoleRoguelike.GameRules.Engine.Time;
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
/// When a clock ticks and it fell behind, it doesn't verify the updates that a newer one follows, so catching up is cheap.
/// In continuous time a new action replaces the one before, and they are sent at most every <see cref="SendInterval"/>,
/// always ending with the last one.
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

    /// <summary>
    /// The least time between two actions sent in continuous time, so a held key stays under the messages the server accepts.
    /// </summary>
    public static readonly TimeSpan SendInterval = TimeSpan.FromMilliseconds(50);

    private readonly NetworkIds _ids = new NetworkIds();
    private readonly StateJsonSerializer _states;
    private readonly WorldProperties _properties;
    private readonly Logger _logger;
    private readonly NetworkClient _network;
    private readonly ConcurrentQueue<object> _incoming = new ConcurrentQueue<object>();
    private readonly HashSet<int> _awayPlayers = new HashSet<int>();
    private WorldReplica _replica;
    private int _nextRequestId;
    private int? _pendingRequestId;
    private int? _queuedRequestId;
    private (object Action, int Version)? _heldAction;
    private long _lastActionSent;
    private volatile bool _awaitingApproval;
    private bool _presenting;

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
    public bool IsActionPending => _pendingRequestId is not null;

    /// <summary>
    /// The last action of this player is waiting for the tick, or to be sent. Only in continuous time.
    /// </summary>
    public bool IsActionQueued => _queuedRequestId is not null || _heldAction is not null;

    /// <summary>
    /// Why the connection closed, once it did.
    /// </summary>
    public ConnectionClosure Disconnection { get; private set; }

    /// <summary>
    /// Whether this player can act now: the world's time system lets its hero, no action is waiting for an answer, and the replica is in sync.
    /// </summary>
    public bool IsMyTurn => World is not null && Hero is not null && !IsActionPending && !IsWaitingForResync
                            && CurrentTimeSystem.CanAct(World, Hero);

    private TimeSystem CurrentTimeSystem => TimeSystems.Get(World.TimeMode);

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
    /// Asks the server to make time pass this way. Any player of the game can, also a dead one.
    /// </summary>
    public Task<bool> SetTimeModeAsync(TimeMode timeMode)
    {
        return _network.SendAsync(new SetTimeMode(timeMode));
    }

    /// <summary>
    /// Asks for continuous time to pass at this speed. Any player of the game can, also a dead one.
    /// </summary>
    public Task<bool> SetSpeedAsync(int speed)
    {
        return _network.SendAsync(new SetGameSpeed(speed));
    }

    /// <summary>
    /// Tells the server whether this player's game is presenting something that takes time, which the clock waits for. Only a change
    /// is sent.
    /// </summary>
    public Task<bool> SetPresentingAsync(bool presenting)
    {
        if (presenting == _presenting)
            return Task.FromResult(true);

        _presenting = presenting;
        return _network.SendAsync(new PresentingChanged(presenting));
    }

    /// <summary>
    /// Sends the action the hero will perform, if it can act. In continuous time it replaces the one before, and it can wait
    /// until <see cref="Update"/> sends it.
    /// </summary>
    /// <returns>Whether it was sent or waits to be sent.</returns>
    public Task<bool> SubmitActionAsync(CharacterAction action)
    {
        if (!IsMyTurn)
            return Task.FromResult(false);

        //Captured now, with the version it was chosen on: the world can change before it is sent.
        object captured = StateValues.Capture(action);
        _heldAction = null;
        if (CurrentTimeSystem.ReplacesActions && Environment.TickCount64 - _lastActionSent < SendInterval.TotalMilliseconds)
        {
            _heldAction = (captured, Version);
            return Task.FromResult(true);
        }

        return SendActionAsync(captured, Version);
    }

    private async Task<bool> SendActionAsync(object action, int version)
    {
        int requestId = ++_nextRequestId;
        if (CurrentTimeSystem.ReplacesActions)
            _queuedRequestId = requestId;
        else
            _pendingRequestId = requestId;
        _lastActionSent = Environment.TickCount64;

        if (await _network.SendAsync(new SubmitAction(requestId, version, action)))
            return true;

        ForgetRequest(requestId);
        return false;
    }

    private void SendHeldAction()
    {
        if (_heldAction is not { } held)
            return;

        //Pausing discards what was queued.
        if (World is null || !CurrentTimeSystem.ReplacesActions)
        {
            _heldAction = null;
            return;
        }
        if (Environment.TickCount64 - _lastActionSent < SendInterval.TotalMilliseconds)
            return;

        _heldAction = null;
        _ = SendActionAsync(held.Action, held.Version);
    }

    //An answer to an older request says nothing about the last one.
    private void ForgetRequest(int requestId)
    {
        if (_pendingRequestId <= requestId)
            _pendingRequestId = null;
        if (_queuedRequestId <= requestId)
            _queuedRequestId = null;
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
    /// Handles the messages that arrived, and applies at most one state update, adding its events to the bag. It stops after a
    /// snapshot, so the new world's events never reach screens built for the old one.
    /// </summary>
    /// <returns>Whether a state update was applied.</returns>
    public bool Update(EventBag eventBag)
    {
        while (_incoming.TryDequeue(out object message))
        {
            if (message is StateUpdate update)
            {
                if (TryApply(update, eventBag))
                {
                    SendHeldAction();
                    return true;
                }
            }
            else
            {
                Handle(message);
                if (message is FullSnapshot)
                    return false;
            }
        }

        SendHeldAction();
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

        bool verify = !CurrentTimeSystem.UsesClock || !_incoming.Any(x => x is StateUpdate);
        (List<Event> events, bool matches) = _replica.Apply(update, _ids, verify);
        Version = update.Version;
        _pendingRequestId = null;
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
                _pendingRequestId = null;
                _heldAction = null;
                WorldReplaced?.Invoke();
                break;
            case LobbyState lobby:
                Lobby = lobby;
                if (!lobby.InGame && _replica is not null && World.AllPlayersDead)
                {
                    _replica = null;
                    Hero = null;
                    _queuedRequestId = null;
                    _heldAction = null;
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
            case ActionResolved resolved:
                ForgetRequest(resolved.RequestId);
                break;
            case Messages.ActionRejected rejected:
                ForgetRequest(rejected.RequestId);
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
