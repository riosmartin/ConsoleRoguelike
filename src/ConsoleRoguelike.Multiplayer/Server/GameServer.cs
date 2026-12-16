using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Creation;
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
/// play. The host starts the game once every player has a character and the guests are ready.</item>
/// <item><b>Joining</b>: in the lobby, the host approves new players (<c>hostApprover</c>). Once the game started, only its players
/// can come back, by name: from the address they last had without asking, from another one if the host approves.</item>
/// <item><b>Turns</b>: an action is performed only on its player's turn. The turns of disconnected players are passed.
/// After each turn, every connected client gets the same <see cref="StateUpdate"/> (what changed and the events), preceded by
/// <see cref="NetworkIdsAssigned"/> when there are new entities.</item>
/// <item><b>Snapshots</b>: at the start, when a player comes back, and when a client asks for a resync.</item>
/// <item>When every player is dead, they go back to the lobby. When the host leaves, the server stops, unless it is a dedicated server
/// (<see cref="GameServerSettings.EndsWhenHostLeaves"/>): then the first connected player becomes the host, and a game with nobody
/// connected waits for someone to come back instead of passing everyone's turns.</item>
/// <item><b>Saved games</b>: players choose characters from the original party. Unclaimed characters pass their turns.</item>
/// </list>
/// </summary>
public class GameServer : JoinApprover, IAsyncDisposable
{
    private readonly Channel<Func<Task>> _work = Channel.CreateUnbounded<Func<Task>>(new UnboundedChannelOptions { SingleReader = true });
    private readonly GameServerSettings _settings;
    private readonly Func<List<string>, World> _createWorld;
    private readonly Func<List<PlayerCharacter>, World> _createWorldWithCharacters;
    private readonly Func<int, string, CharacterDraft> _createDraft;
    private readonly Dictionary<string, Guid> _characterPreferences = new(StringComparer.OrdinalIgnoreCase);
    private int _catalogSeed = Random.Shared.Next();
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

    public bool AllowDifferentVersions
    {
        get => _network.AllowDifferentVersions;
        set => _network.AllowDifferentVersions = value;
    }

    public GameServer(Transport transport, GameServerSettings settings, Func<List<string>, World> createWorld, GameTypeNames typeNames, JoinApprover hostApprover = null, Logger logger = null)
        : this(transport, settings, typeNames, hostApprover, logger)
    {
        _createWorld = createWorld ?? throw new ArgumentNullException(nameof(createWorld));
    }

    public GameServer(Transport transport, GameServerSettings settings, Func<List<PlayerCharacter>, World> createWorld,
                      Func<int, string, CharacterDraft> createDraft, GameTypeNames typeNames, JoinApprover hostApprover = null, Logger logger = null)
        : this(transport, settings, typeNames, hostApprover, logger)
    {
        _createWorldWithCharacters = createWorld ?? throw new ArgumentNullException(nameof(createWorld));
        _createDraft = createDraft ?? throw new ArgumentNullException(nameof(createDraft));
    }

    private GameServer(Transport transport, GameServerSettings settings, GameTypeNames typeNames, JoinApprover hostApprover, Logger logger)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _hostApprover = hostApprover ?? new AcceptEveryoneApprover();
        _logger = logger ?? new NullLogger();
        _states = new StateJsonSerializer(typeNames);
        _tracker = new StateChangeTracker();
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
        await StopAsync(DisconnectReasons.ServerStopped);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// The whole world as the server has it now, or null in the lobby. Captured on the server's loop, between two turns.
    /// </summary>
    public Task<WorldState> CaptureWorldAsync()
    {
        return RunOnLoopAsync(() => _world?.CaptureState());
    }

    public Task<WorldState> CaptureSaveAsync()
    {
        return RunOnLoopAsync(() => _world is null ? null : _world.CaptureState() with
        {
            PlayerCharacters = new Dictionary<string, Guid>(_characterPreferences, StringComparer.OrdinalIgnoreCase)
        });
    }

    /// <summary>
    /// Makes the next game the saved world instead of a new one:
    /// call it before <see cref="Start"/>. It runs on the server's loop, which starts with the server, so the task completes only
    /// after <see cref="Start"/>: await it after starting.
    /// </summary>
    public Task LoadGameAsync(World world, IReadOnlyDictionary<string, Guid> characterPreferences = null)
    {
        if (world is null)
            throw new ArgumentNullException(nameof(world));

        return RunOnLoopAsync(() =>
        {
            if (_world is not null)
                throw new InvalidOperationException("A game is being played");
            _savedWorld = world;
            _characterPreferences.Clear();
            if (characterPreferences is not null)
                foreach (var preference in characterPreferences)
                    _characterPreferences[preference.Key] = preference.Value;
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
            if (_createDraft is null && _savedWorld is not null && !_savedWorld.Players.Any(x => SameName(x.Name, request.PlayerName)))
                return (JoinDecision.Reject(RejectionReason.GameAlreadyStarted), 0);
            if (_players.Count >= LobbyCapacity)
                return (JoinDecision.Reject(RejectionReason.GameFull), 0);

            int playerId = _nextPlayerId++;
            //Whoever joins an empty lobby is the host, so there is nobody to ask.
            return (_players.Any() ? null : JoinDecision.Accept(playerId), playerId);
        }

        ServerPlayer player = _players.FirstOrDefault(x => x.CanReconnect && SameName(x.Name, request.PlayerName));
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

    private int LobbyCapacity => Math.Min(_settings.MaxPlayers, _savedWorld?.Players.Count ?? _settings.MaxPlayers);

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
            if (_players.Any(x => SameName(x.Name, peer.PlayerName)) || _players.Count >= LobbyCapacity)
            {
                await peer.DisconnectAsync(DisconnectReasons.PlaceTaken);
                return;
            }

            ServerPlayer joining = new ServerPlayer(peer.PlayerId, peer.PlayerName, !_players.Any(x => x.IsHost))
            {
                Peer = peer,
                LastAddress = peer.RemoteAddress,
            };
            if (_createDraft is not null && _savedWorld is not null)
            {
                Guid preferred = _characterPreferences.GetValueOrDefault(joining.Name.Trim());
                if (_settings.MaxPlayers == 1 && _savedWorld.Players.Count == 1)
                    preferred = _savedWorld.Players[0].Id;
                if (CanClaim(joining, preferred))
                    joining.CharacterId = preferred;
            }
            _players.Add(joining);
            await BroadcastLobbyAsync();
            return;
        }

        ServerPlayer player = _players.FirstOrDefault(x => x.PlayerId == peer.PlayerId);
        if (player is null || player.Peer is not null)
        {
            await peer.DisconnectAsync(DisconnectReasons.AlreadyPlaying);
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
        if (_world.AllPlayersDead)
            await EndGameAsync();
    }

    private async Task OnPeerLeftAsync(NetworkPeer peer)
    {
        ServerPlayer player = _players.FirstOrDefault(x => x.Peer == peer);
        if (player is null)
            return;

        if (player.IsHost && _settings.EndsWhenHostLeaves)
        {
            await StopAsync(DisconnectReasons.HostLeft);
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
        if (_world.AllPlayersDead)
            await EndGameAsync();
    }

    private async Task OnMessageAsync(NetworkPeer peer, object message)
    {
        ServerPlayer player = _players.FirstOrDefault(x => x.Peer == peer);
        if (player is null)
            return;

        switch (message)
        {
            case SetReady ready when _world is null:
                player.Ready = ready.Ready && HasSelectedCharacter(player);
                await BroadcastLobbyAsync();
                break;
            case StartGame when _world is null && player.IsHost:
                if (_players.All(x => HasSelectedCharacter(x) && (x.IsHost || x.Ready)))
                    await StartGameAsync(player);
                else
                    await ReplyToChoiceAsync(player, 0, CharacterChoiceError.PlayersNotReady);
                break;
            case SubmitCharacter submission:
                await SubmitCharacterAsync(player, submission);
                break;
            case EditCharacter edit when CanEditDraft(edit.CatalogSeed):
                player.DraftCharacter = null;
                player.Ready = false;
                await BroadcastLobbyAsync();
                break;
            case SelectCharacter selection:
                await SelectCharacterAsync(player, selection);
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

    private bool CanEditDraft(int seed)
    {
        return _createDraft is not null && _world is null && _savedWorld is null && seed == _catalogSeed;
    }

    private bool HasSelectedCharacter(ServerPlayer player)
    {
        return _createDraft is null || (_savedWorld is null ? player.DraftCharacter is not null : player.CharacterId != Guid.Empty);
    }

    private bool CanClaim(ServerPlayer player, Guid characterId)
    {
        return _savedWorld is not null && _savedWorld.Players.Any(x => x.Id == characterId) &&
               !_players.Any(x => x != player && x.CharacterId == characterId);
    }

    private async Task SubmitCharacterAsync(ServerPlayer player, SubmitCharacter submission)
    {
        if (!CanEditDraft(submission.CatalogSeed))
        {
            await ReplyToChoiceAsync(player, submission.RequestId, CharacterChoiceError.NotANewWorld);
            return;
        }

        CharacterDraft draft = _createDraft(_catalogSeed, player.Name);
        if (!draft.TryApplyBuild(submission.Build))
        {
            await ReplyToChoiceAsync(player, submission.RequestId, CharacterChoiceError.InvalidCharacter);
            return;
        }
        player.DraftCharacter = draft.Finish();
        player.Ready = false;
        await BroadcastLobbyAsync();
        await ReplyToChoiceAsync(player, submission.RequestId, null);
    }

    private async Task SelectCharacterAsync(ServerPlayer player, SelectCharacter selection)
    {
        if (_createDraft is null || _world is not null || _savedWorld is null)
        {
            await ReplyToChoiceAsync(player, selection.RequestId, CharacterChoiceError.NotASavedGame);
            return;
        }
        if (!CanClaim(player, selection.CharacterId))
        {
            await ReplyToChoiceAsync(player, selection.RequestId, CharacterChoiceError.CharacterUnavailable);
            return;
        }
        if (player.CharacterId != selection.CharacterId)
        {
            player.CharacterId = selection.CharacterId;
            player.Ready = false;
            await BroadcastLobbyAsync();
        }
        await ReplyToChoiceAsync(player, selection.RequestId, null);
    }

    private static async Task ReplyToChoiceAsync(ServerPlayer player, int requestId, CharacterChoiceError? error)
    {
        await player.Peer.SendAsync(new CharacterChoiceResult(requestId, error));
    }

    private async Task StartGameAsync(ServerPlayer host)
    {
        World world;
        if (_savedWorld is not null)
        {
            world = _savedWorld;
            _savedWorld = null;
            if (_createDraft is null)
                await AssignSavedCharactersAsync(world);
            else
                AddAwayCharacters(world);
        }
        else
        {
            try
            {
                world = _createDraft is null
                    ? _createWorld(_players.Select(x => x.Name).ToList())
                    : _createWorldWithCharacters(_players.Select(x => x.DraftCharacter).ToList());
            }
            catch (Exception exception)
            {
                _logger.Error($"The world could not be created: {exception}");
                await ReplyToChoiceAsync(host, 0, CharacterChoiceError.WorldNotCreated);
                return;
            }
            if (world.Players.Count != _players.Count)
                throw new InvalidOperationException($"The world has {world.Players.Count} players instead of {_players.Count}");

            for (int i = 0; i < _players.Count; i++)
            {
                _players[i].CharacterId = world.Players[i].Id;
            }
        }
        foreach (ServerPlayer player in _players)
        {
            if (player.Peer is not null)
                _characterPreferences[player.Name.Trim()] = player.CharacterId;
            player.Ready = false;
            player.DraftCharacter = null;
        }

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

    private void AddAwayCharacters(World world)
    {
        foreach (PlayerCharacter character in world.Players.Where(x => !_players.Any(player => player.CharacterId == x.Id)))
        {
            string previousPlayer = _characterPreferences.FirstOrDefault(x => x.Value == character.Id &&
                !_players.Any(player => player.CanReconnect && SameName(player.Name, x.Key))).Key;
            _players.Add(new ServerPlayer(_nextPlayerId++, previousPlayer ?? character.Name, false)
            {
                CharacterId = character.Id,
                CanReconnect = previousPlayer is not null,
            });
        }
    }

    //Each player gets the saved character with its name. The characters nobody plays get a player who is away until it joins.
    private async Task AssignSavedCharactersAsync(World world)
    {
        foreach (ServerPlayer player in _players.Where(x => !world.Players.Any(character => SameName(character.Name, x.Name))).ToList())
        {
            _players.Remove(player);
            await player.Peer.DisconnectAsync(DisconnectReasons.NotInSavedGame);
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
        await PlayTheTurnLeftByTravellingAsync(previousMap);
        if (_world.AllPlayersDead)
            await EndGameAsync();
    }

    /// <summary>
    /// The engine stops when the party changes map, so the new map is presented before anyone acts on it. The traveller's step already
    /// consumed its turn, so nobody would send the next action: the rest is played here and sent in an update of its own.
    /// </summary>
    private async Task PlayTheTurnLeftByTravellingAsync(TileMap previousMap)
    {
        if (_world.AllPlayersDead || _world.CurrentMap == previousMap || _world.CurrentCharacter().TurnState == TurnState.PlayingTurn)
            return;

        EventBag eventBag = new EventBag();
        TileMap arrivalMap = _world.CurrentMap;
        _engine.Next(eventBag);
        PassTurnsOfAwayPlayers(eventBag);
        await BroadcastUpdateAsync(eventBag, arrivalMap);
    }

    private void OnInvalidActionResult(Character performer, CharacterAction action, ActionResult result)
    {
        if (_currentRequest is not { } request || request.Player.CharacterId != performer.Id || request.Player.Peer is null)
            return;

        _logger.Info($"{action.GetType().Name} of {request.Player.Name} failed with result {result.GetType().Name}");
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

        string hash = StateHash.Compute(changes.Scope, changes.Progress, _states);
        changes.Created.ForEach(x => _ids.Assign(x.Id));
        _version++;
        if (_ids.Count > _announcedIds)
        {
            await BroadcastAsync(new NetworkIdsAssigned(_ids.ToList().Skip(_announcedIds).ToList()));
            _announcedIds = _ids.Count;
        }

        await BroadcastAsync(ToUpdate(changes, events, hash));
    }

    private StateUpdate ToUpdate(TrackedChanges changes, List<object> events, string hash)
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
                               hash);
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
        foreach (ServerPlayer player in _players)
        {
            player.CharacterId = Guid.Empty;
            player.Ready = false;
        }
        _characterPreferences.Clear();
        _catalogSeed = Random.Shared.Next();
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
        List<LobbyPlayer> players = _players.Select(x => new LobbyPlayer(x.PlayerId, x.Name, x.Ready, x.Peer is not null, x.IsHost)
        {
            CharacterId = x.DraftCharacter?.Id ?? (x.CharacterId == Guid.Empty ? null : x.CharacterId),
            CharacterName = x.DraftCharacter?.Name ?? (_world ?? _savedWorld)?.Players.FirstOrDefault(c => c.Id == x.CharacterId)?.Name,
        }).ToList();
        Lobby = new LobbyState(players, _world is not null)
        {
            CatalogSeed = CanEditDraft(_catalogSeed) ? _catalogSeed : null,
            SavedParty = _createDraft is null ? null : _savedWorld?.Players.Select(x => new SavedCharacter(x.Id, x.Name, x.IsDead)).ToList(),
        };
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
