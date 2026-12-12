using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Engine;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Multiplayer.Serialization;
using ConsoleRoguelike.Multiplayer.Sync;
using ConsoleRoguelike.Networking.Connections;
using ConsoleRoguelike.Networking.Messages;
using ConsoleRoguelike.Networking.Server;
using ConsoleRoguelike.Networking.Transports;
using ConsoleRoguelike.Shared.Logging;
using System.Threading.Channels;

namespace ConsoleRoguelike.Multiplayer.Server;

/// <summary>
/// The authoritative game. A single loop owns the lobby and the world, so the rules never run on two threads: everything the
/// network reports becomes a piece of work on that loop.
/// <list type="bullet">
/// <item><b>Lobby</b>: the first player to join is the host. Names are unique and at most <see cref="GameServerSettings.MaxPlayers"/>
/// play. The host starts the game once everyone else is ready; the world is created with the players' names, in lobby order.</item>
/// <item><b>Joining</b>: in the lobby, the host approves new players (<c>hostApprover</c>). Once the game started, only its players
/// can come back, by name: from the address they last had without asking, from another one if the host approves.</item>
/// <item><b>Turns</b>: an action is performed only on its player's turn. The turns of disconnected players are passed.
/// After each turn, every connected client gets the same <see cref="StateUpdate"/> (what changed and the events), preceded by
/// <see cref="NetworkIdsAssigned"/> when there are new entities.</item>
/// <item><b>Snapshots</b>: at the start, when a player comes back, and when a client asks for a resync.</item>
/// <item>When every player is dead, they go back to the lobby. When the host leaves, the server stops, unless it is a dedicated server
/// (<see cref="GameServerSettings.EndsWhenHostLeaves"/>): then the first connected player becomes the host, and a game with nobody
/// connected waits for someone to come back instead of passing everyone's turns.</item>
/// <item><b>Saved games</b>: with a world loaded (<see cref="LoadGameAsync"/>), only its players' names join the lobby, the game starts with
/// that world instead of a new one, and each player gets back the character with its name. The characters whose players didn't
/// join pass their turns until they do. The next game after that one is a new world again.</item>
/// </list>
/// </summary>
public class GameServer : JoinApprover, IAsyncDisposable
{
    private readonly Channel<Func<Task>> _work = Channel.CreateUnbounded<Func<Task>>(new UnboundedChannelOptions { SingleReader = true });
    private readonly GameServerSettings _settings;
    private readonly Func<List<string>, World> _createWorld;
    private readonly JoinApprover _hostApprover;
    private readonly Logger _logger;
    private readonly NetworkIds _ids = new NetworkIds();
    private readonly StateJsonSerializer _states;
    private readonly StateChangeTracker _tracker;
    private readonly NetworkServer _network;
    private readonly List<ServerPlayer> _players = new List<ServerPlayer>();
    private readonly List<(NetworkPeer Peer, ActionRejected Rejection)> _rejections = new List<(NetworkPeer, ActionRejected)>();
    private LiveEntities _live = new LiveEntities();
    private World _world;
    private World _savedWorld;
    private GameEngine _engine;
    private int _version;
    private int _announcedIds;
    private int _nextPlayerId = 1;
    private (ServerPlayer Player, int RequestId)? _currentRequest;
    private int _stopped;

    /// <summary>
    /// The lobby as it was last sent to the players.
    /// </summary>
    public LobbyState Lobby { get; private set; } = new LobbyState(new List<LobbyPlayer>(), false);

    /// <summary>
    /// The version of the last update sent.
    /// </summary>
    public int Version => Volatile.Read(ref _version);

    public GameServer(Transport transport, GameServerSettings settings, Func<List<string>, World> createWorld, GameTypeNames typeNames, JoinApprover hostApprover = null, Logger logger = null)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _createWorld = createWorld ?? throw new ArgumentNullException(nameof(createWorld));
        _hostApprover = hostApprover ?? new AcceptEveryoneApprover();
        _logger = logger ?? new NullLogger();
        _states = new StateJsonSerializer(typeNames);
        _tracker = new StateChangeTracker(_states);
        _network = new NetworkServer(transport, GameProtocol.CreateSerializer(typeNames, _ids), settings.ToServerSettings(), this, _logger);
        _network.PeerJoined += peer => Post(() => OnPeerJoinedAsync(peer));
        _network.PeerLeft += (peer, closure) => Post(() => OnPeerLeftAsync(peer));
        _network.MessageReceived += (peer, message) => Post(() => OnMessageAsync(peer, message));
    }

    public TransportListener Start()
    {
        _ = Task.Run(LoopAsync);
        return _network.Start();
    }

    public async Task StopAsync(string reason)
    {
        if (Interlocked.Exchange(ref _stopped, 1) == 1)
            return;

        _work.Writer.TryComplete();
        await _network.StopAsync(reason);
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync("The server stopped");
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// The whole world as the server has it now, or null in the lobby. Captured on the server's loop, between two turns.
    /// </summary>
    public Task<WorldState> CaptureWorldAsync()
    {
        return RunOnLoopAsync(() => _world?.CaptureState());
    }

    /// <summary>
    /// Makes the next game the saved world instead of a new one. Only in the lobby, before anyone but its players joined:
    /// call it before <see cref="Start"/>. It runs on the server's loop, which starts with the server, so the task completes only
    /// after <see cref="Start"/>: await it after starting.
    /// </summary>
    public Task LoadGameAsync(World world)
    {
        if (world is null)
            throw new ArgumentNullException(nameof(world));

        return RunOnLoopAsync(() =>
        {
            if (_world is not null)
                throw new InvalidOperationException("A game is being played");
            _savedWorld = world;
            return true;
        });
    }

    /// <summary>
    /// Decides who joins, on the server's loop, and asks the host when the rules leave it to the host.
    /// </summary>
    public async Task<JoinDecision> DecideAsync(JoinRequest request, CancellationToken cancellationToken)
    {
        (JoinDecision decision, int playerId) = await RunOnLoopAsync(() => DecideByRules(request));
        if (decision is not null)
            return decision;

        JoinDecision host = await _hostApprover.DecideAsync(request, cancellationToken);
        return host.Accepted ? JoinDecision.Accept(playerId) : host;
    }

    private (JoinDecision Decision, int PlayerId) DecideByRules(JoinRequest request)
    {
        if (_world is null)
        {
            if (_players.Any(x => SameName(x.Name, request.PlayerName)))
                return (JoinDecision.Reject(RejectionReason.NameInUse), 0);
            if (_savedWorld is not null && !_savedWorld.Players.Any(x => SameName(x.Name, request.PlayerName)))
                return (JoinDecision.Reject(RejectionReason.GameAlreadyStarted), 0);
            if (_players.Count >= _settings.MaxPlayers)
                return (JoinDecision.Reject(RejectionReason.GameFull), 0);

            int playerId = _nextPlayerId++;
            //Whoever joins an empty lobby is the host, so there is nobody to ask.
            return (_players.Any() ? null : JoinDecision.Accept(playerId), playerId);
        }

        ServerPlayer player = _players.FirstOrDefault(x => SameName(x.Name, request.PlayerName));
        if (player is null)
            return (JoinDecision.Reject(RejectionReason.GameAlreadyStarted), 0);
        if (player.Peer is not null)
            return (JoinDecision.Reject(RejectionReason.NameInUse), 0);
        if (player.LastAddress == request.RemoteAddress)
            return (JoinDecision.Accept(player.PlayerId), player.PlayerId);

        return (null, player.PlayerId);
    }

    private static bool SameName(string first, string second)
    {
        return string.Equals(first.Trim(), second.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    private void Post(Func<Task> work)
    {
        _work.Writer.TryWrite(work);
    }

    private Task<T> RunOnLoopAsync<T>(Func<T> function)
    {
        TaskCompletionSource<T> result = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        Post(() =>
        {
            try
            {
                result.SetResult(function());
            }
            catch (Exception exception)
            {
                result.SetException(exception);
            }
            return Task.CompletedTask;
        });
        return result.Task;
    }

    private async Task LoopAsync()
    {
        await foreach (Func<Task> work in _work.Reader.ReadAllAsync())
        {
            try
            {
                await work();
            }
            catch (Exception exception)
            {
                _logger.Error($"The game server failed handling something: {exception}");
            }
        }
    }

    private async Task OnPeerJoinedAsync(NetworkPeer peer)
    {
        if (_world is null)
        {
            if (_players.Any(x => SameName(x.Name, peer.PlayerName)) || _players.Count >= _settings.MaxPlayers)
            {
                await peer.DisconnectAsync("Someone took the name or the last place first");
                return;
            }

            _players.Add(new ServerPlayer(peer.PlayerId, peer.PlayerName, !_players.Any(x => x.IsHost)) { Peer = peer, LastAddress = peer.RemoteAddress });
            await BroadcastLobbyAsync();
            return;
        }

        ServerPlayer player = _players.FirstOrDefault(x => x.PlayerId == peer.PlayerId);
        if (player is null || player.Peer is not null)
        {
            await peer.DisconnectAsync("That player is already playing");
            return;
        }

        player.Peer = peer;
        player.LastAddress = peer.RemoteAddress;
        ChooseConnectedHost();
        await SendSnapshotAsync(peer, null);
        await BroadcastAsync(new PlayerConnectionChanged(player.PlayerId, true));
        await BroadcastLobbyAsync();

        //A game nobody was connected to waited, maybe on the turn of a player who is still away.
        EventBag eventBag = new EventBag();
        TileMap previousMap = _world.CurrentMap;
        PassTurnsOfAwayPlayers(eventBag);
        await BroadcastUpdateAsync(eventBag, previousMap);
    }

    private async Task OnPeerLeftAsync(NetworkPeer peer)
    {
        ServerPlayer player = _players.FirstOrDefault(x => x.Peer == peer);
        if (player is null)
            return;

        if (player.IsHost && _settings.EndsWhenHostLeaves)
        {
            await StopAsync("The host left");
            return;
        }

        if (_world is null)
        {
            _players.Remove(player);
            ChooseConnectedHost();
            await BroadcastLobbyAsync();
            return;
        }

        player.Peer = null;
        ChooseConnectedHost();
        await BroadcastAsync(new PlayerConnectionChanged(player.PlayerId, false));
        await BroadcastLobbyAsync();

        //If the game was waiting for that player, its turn is passed now.
        EventBag eventBag = new EventBag();
        TileMap previousMap = _world.CurrentMap;
        PassTurnsOfAwayPlayers(eventBag);
        await BroadcastUpdateAsync(eventBag, previousMap);
    }

    private async Task OnMessageAsync(NetworkPeer peer, object message)
    {
        ServerPlayer player = _players.FirstOrDefault(x => x.Peer == peer);
        if (player is null)
            return;

        switch (message)
        {
            case SetReady ready when _world is null:
                player.Ready = ready.Ready;
                await BroadcastLobbyAsync();
                break;
            case StartGame when _world is null && player.IsHost && _players.Where(x => !x.IsHost).All(x => x.Ready):
                await StartGameAsync();
                break;
            case SubmitAction action:
                await PerformActionAsync(player, action);
                break;
            case RequestResync when _world is not null:
                await SendSnapshotAsync(peer, null);
                break;
            default:
                _logger.Warning($"{player.Name} sent a {message.GetType().Name} the server can't handle now");
                break;
        }
    }

    private async Task StartGameAsync()
    {
        World world;
        if (_savedWorld is not null)
        {
            world = _savedWorld;
            _savedWorld = null;
            await AssignSavedCharactersAsync(world);
        }
        else
        {
            world = _createWorld(_players.Select(x => x.Name).ToList());
            if (world.Players.Count != _players.Count)
                throw new InvalidOperationException($"The world has {world.Players.Count} players instead of {_players.Count}");

            for (int i = 0; i < _players.Count; i++)
            {
                _players[i].CharacterId = world.Players[i].Id;
            }
        }
        _players.ForEach(x => x.Ready = false);

        _world = world;
        _engine = new GameEngine(world, _logger);
        _engine.OnInvalidActionResult += OnInvalidActionResult;
        _engine.Next(new EventBag());
        //In a saved game, the characters of the players who didn't join may be the first to play.
        PassTurnsOfAwayPlayers(new EventBag());

        StateCapture capture = new StateCapture();
        WorldState state = world.CaptureState(capture);
        _live = new LiveEntities();
        _live.Add(capture);
        _ids.Reset(NetworkIds.FromState(state).ToList());
        _announcedIds = _ids.Count;
        _tracker.Reset(state);
        _version = 0;

        await BroadcastLobbyAsync();
        foreach (ServerPlayer player in _players.Where(x => x.Peer is not null))
        {
            await SendSnapshotAsync(player.Peer, state);
        }
    }

    //Each player gets the saved character with its name. The characters nobody plays get a player who is away until it joins.
    private async Task AssignSavedCharactersAsync(World world)
    {
        foreach (ServerPlayer player in _players.Where(x => !world.Players.Any(character => SameName(character.Name, x.Name))).ToList())
        {
            _players.Remove(player);
            await player.Peer.DisconnectAsync("You aren't one of the saved game's players");
        }

        foreach (PlayerCharacter character in world.Players)
        {
            ServerPlayer player = _players.FirstOrDefault(x => SameName(x.Name, character.Name));
            if (player is null)
            {
                player = new ServerPlayer(_nextPlayerId++, character.Name, false);
                _players.Add(player);
            }
            player.CharacterId = character.Id;
        }
    }

    private async Task PerformActionAsync(ServerPlayer player, SubmitAction submitted)
    {
        if (_world is null)
        {
            await player.Peer.SendAsync(new ActionRejected(submitted.RequestId, ActionRejectionReason.NotPlaying, null));
            return;
        }

        Character current = _world.CurrentCharacter();
        if (_world.AllPlayersDead || current.Id != player.CharacterId || current.TurnState != TurnState.PlayingTurn || current is not PlayerCharacter playerCharacter)
        {
            await player.Peer.SendAsync(new ActionRejected(submitted.RequestId, ActionRejectionReason.NotYourTurn, null));
            return;
        }

        CharacterAction action;
        try
        {
            action = (CharacterAction)StateValues.Restore(submitted.Action, typeof(CharacterAction), _live);
        }
        catch (Exception exception)
        {
            _logger.Warning($"{player.Name} sent an action that can't be read: {exception.Message}");
            await player.Peer.SendAsync(new ActionRejected(submitted.RequestId, ActionRejectionReason.Unreadable, null));
            return;
        }

        EventBag eventBag = new EventBag();
        TileMap previousMap = _world.CurrentMap;
        _currentRequest = (player, submitted.RequestId);
        playerCharacter.SetNextAction(action);
        _engine.Next(eventBag);
        _currentRequest = null;
        PassTurnsOfAwayPlayers(eventBag);

        foreach ((NetworkPeer peer, ActionRejected rejection) in _rejections)
        {
            await peer.SendAsync(rejection);
        }
        _rejections.Clear();

        await BroadcastUpdateAsync(eventBag, previousMap);
        if (_world.AllPlayersDead)
            await EndGameAsync();
    }

    private void OnInvalidActionResult(Character performer, CharacterAction action, ActionResult result)
    {
        if (_currentRequest is { } request && request.Player.CharacterId == performer.Id && request.Player.Peer is not null)
            _rejections.Add((request.Player.Peer, new ActionRejected(request.RequestId, ActionRejectionReason.Invalid, StateValues.Capture(result))));
    }

    private void PassTurnsOfAwayPlayers(EventBag eventBag)
    {
        //With nobody connected (only possible on a dedicated server) the game waits for someone to come back.
        if (_players.All(x => x.Peer is null))
            return;

        for (int i = 0; i < 1000 && !_world.AllPlayersDead; i++)
        {
            Character current = _world.CurrentCharacter();
            ServerPlayer player = _players.FirstOrDefault(x => x.CharacterId == current.Id);
            if (player is null || player.Peer is not null || current is not PlayerCharacter away || current.TurnState != TurnState.PlayingTurn)
                return;

            away.SetNextAction(new PassAction());
            _engine.Next(eventBag);
        }
    }

    private async Task BroadcastUpdateAsync(EventBag eventBag, TileMap previousMap)
    {
        HashSet<Entity> eventEntities = new HashSet<Entity>();
        List<object> events = eventBag.Events.Select(x => StateValues.Capture(x, entity => eventEntities.Add(entity))).ToList();
        TrackedChanges changes = _tracker.Capture(_world, previousMap, eventEntities);
        _live.Add(changes.Scope);
        if (changes.IsEmpty && !events.Any())
            return;

        changes.Created.ForEach(x => _ids.Assign(x.Id));
        _version++;
        if (_ids.Count > _announcedIds)
        {
            await BroadcastAsync(new NetworkIdsAssigned(_ids.ToList().Skip(_announcedIds).ToList()));
            _announcedIds = _ids.Count;
        }

        await BroadcastAsync(ToUpdate(changes, events));
    }

    private StateUpdate ToUpdate(TrackedChanges changes, List<object> events)
    {
        List<MapChange> maps = changes.Maps.Select(x => new MapChange(_ids.GetId(x.MapId),
                                                                      x.Placed.Select(placement => new PlacementChange(_ids.GetId(placement.Id), placement.Position)).ToList(),
                                                                      x.Removed.Select(_ids.GetId).ToList(),
                                                                      x.Piles.Select(pile => new ItemPileChange(pile.Position, pile.Items.Select(_ids.GetId).ToList())).ToList(),
                                                                      x.RemovedPiles,
                                                                      x.Tiles)).ToList();
        WorldProgressState progress = changes.Progress;
        ProgressChange progressChange = new ProgressChange(_ids.GetId(progress.CurrentMapId),
                                                           progress.CurrentRound,
                                                           progress.TurnQueue.CurrentIndex,
                                                           progress.TurnQueue.CurrentCharacterRemoved,
                                                           changes.TurnQueueChanged ? progress.TurnQueue.Characters.Select(_ids.GetId).ToList() : null,
                                                           changes.HostileFactionsChanged ? progress.HostileFactions : null);

        return new StateUpdate(_version,
                               changes.Created,
                               changes.Changed.Select(x => new EntityChange(_ids.GetId(x.Id), x.Values)).ToList(),
                               maps,
                               progressChange,
                               events,
                               changes.Hash);
    }

    private async Task SendSnapshotAsync(NetworkPeer peer, WorldState state)
    {
        if (state is null)
        {
            StateCapture capture = new StateCapture();
            state = _world.CaptureState(capture);
            _live.Add(capture);
        }

        //Entities never sent before get their ids now; the others hear of them with the next update.
        state.Entities.ForEach(x => _ids.Assign(x.Id));
        List<GamePlayer> players = _players.Select(x => new GamePlayer(x.PlayerId, x.CharacterId, x.Name, x.Peer is not null)).ToList();
        await peer.SendAsync(new FullSnapshot(_version, _states.SerializeWorldCompressed(state), _ids.ToList(), players));
    }

    private async Task EndGameAsync()
    {
        _world = null;
        _engine = null;
        _players.RemoveAll(x => x.Peer is null);
        ChooseConnectedHost();
        await BroadcastLobbyAsync();
    }

    //On a dedicated server the host is whoever leads the lobby: if it isn't connected, the first connected player takes its place.
    private void ChooseConnectedHost()
    {
        if (_settings.EndsWhenHostLeaves || _players.Any(x => x.IsHost && x.Peer is not null))
            return;

        ServerPlayer next = _players.FirstOrDefault(x => x.Peer is not null);
        if (next is null)
            return;

        _players.ForEach(x => x.IsHost = false);
        next.IsHost = true;
        next.Ready = false;
    }

    private async Task BroadcastLobbyAsync()
    {
        Lobby = new LobbyState(_players.Select(x => new LobbyPlayer(x.PlayerId, x.Name, x.Ready, x.Peer is not null, x.IsHost)).ToList(), _world is not null);
        await BroadcastAsync(Lobby);
    }

    private async Task BroadcastAsync(object message)
    {
        foreach (ServerPlayer player in _players.Where(x => x.Peer is not null).ToList())
        {
            await player.Peer.SendAsync(message);
        }
    }
}
