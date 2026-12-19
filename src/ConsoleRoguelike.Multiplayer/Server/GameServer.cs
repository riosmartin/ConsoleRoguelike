using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Creation;
using ConsoleRoguelike.GameRules.Engine;
using ConsoleRoguelike.GameRules.Engine.Time;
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
/// <item><b>Time</b>: the world's <see cref="TimeSystem"/> says who can act, who is waited for and whether the <see cref="TickClock"/>
/// runs. The turns of disconnected players are passed while a player with a living character is connected. Without one, the game
/// waits for one to come back: no turns are passed and the clock stops. A tick that is still waiting when the next is due drops it.
/// Any player of the game can switch how time passes, dead ones included.
/// After each turn or tick, every connected client gets the same <see cref="StateUpdate"/> (what changed and the events), preceded by
/// <see cref="NetworkIdsAssigned"/> when there are new entities, and who sent an action is told when it left the queue
/// (<see cref="ActionResolved"/>).</item>
/// <item><b>Late actions</b>: what was chosen before the last arrival or switch to turn-based time isn't performed
/// (<see cref="ActionRejectionReason.OutOfDate"/>).</item>
/// <item><b>Sending</b>: the loop never waits for a client. Messages are serialized on it and queued in each connection.</item>
/// <item><b>Snapshots</b>: at the start, when a player comes back, and when a client asks for a resync.</item>
/// <item>When every player is dead, they go back to the lobby. When the host leaves, the server stops, unless it is a dedicated server
/// (<see cref="GameServerSettings.EndsWhenHostLeaves"/>): then the first connected player becomes the host, and the game goes on.</item>
/// <item><b>Saved games</b>: players choose characters from the original party, and at least one has to be alive to start.
/// Unclaimed characters pass their turns.</item>
/// </list>
/// </summary>
public class GameServer : JoinApprover, IAsyncDisposable
{
    private readonly Channel<Action> _work = Channel.CreateUnbounded<Action>(new UnboundedChannelOptions { SingleReader = true });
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
    private readonly TickClock _clock;
    private LiveEntities _live = new LiveEntities();
    private World _world;
    private World _savedWorld;
    private GameEngine _engine;
    private int _version;
    private int _announcedIds;
    private int _nextPlayerId = 1;
    private int _firstValidVersion;
    private int _clockRun;
    private int _tickQueued;
    private bool _clockRunning;
    private TimeSpan _clockInterval;
    private bool _clockPaused;
    private bool _sendingWorld;
    private int _stopped;
    private long _lastVerification;

    /// <summary>
    /// The lobby as it was last sent to the players.
    /// </summary>
    public LobbyState Lobby { get; private set; } = new LobbyState(new List<LobbyPlayer>(), false);

    /// <summary>
    /// How time passes in the game being played, or null in the lobby.
    /// </summary>
    public TimeMode? TimeMode { get; private set; }

    /// <summary>
    /// The version of the last update sent.
    /// </summary>
    public int Version => Volatile.Read(ref _version);

    public bool AllowDifferentVersions
    {
        get => _network.AllowDifferentVersions;
        set => _network.AllowDifferentVersions = value;
    }

    public GameServer(Transport transport, GameServerSettings settings, Func<List<string>, World> createWorld, GameTypeNames typeNames, JoinApprover hostApprover = null, Logger logger = null, TickClock clock = null)
        : this(transport, settings, typeNames, hostApprover, logger, clock)
    {
        _createWorld = createWorld ?? throw new ArgumentNullException(nameof(createWorld));
    }

    public GameServer(Transport transport, GameServerSettings settings, Func<List<PlayerCharacter>, World> createWorld,
                      Func<int, string, CharacterDraft> createDraft, GameTypeNames typeNames, JoinApprover hostApprover = null, Logger logger = null, TickClock clock = null)
        : this(transport, settings, typeNames, hostApprover, logger, clock)
    {
        _createWorldWithCharacters = createWorld ?? throw new ArgumentNullException(nameof(createWorld));
        _createDraft = createDraft ?? throw new ArgumentNullException(nameof(createDraft));
    }

    private GameServer(Transport transport, GameServerSettings settings, GameTypeNames typeNames, JoinApprover hostApprover, Logger logger, TickClock clock)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _hostApprover = hostApprover ?? new AcceptEveryoneApprover();
        _logger = logger ?? new NullLogger();
        _states = new StateJsonSerializer(typeNames);
        _tracker = new StateChangeTracker();
        _network = new NetworkServer(transport, GameProtocol.CreateSerializer(typeNames, _ids), settings.ToServerSettings(), this, _logger);
        _network.PeerJoined += peer => Post(() => OnPeerJoined(peer));
        _network.PeerLeft += (peer, closure) => Post(() => OnPeerLeft(peer));
        _network.MessageReceived += (peer, message) => Post(() => OnMessage(peer, message));
        _clock = clock ?? new IntervalTickClock();
        _clock.Ticked += OnClockTicked;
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
        _clock.Dispose();
        await _network.StopAsync(reason);
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync(DisconnectReasons.ServerStopped);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// The whole world as the server has it now, or null in the lobby. Captured on the server's loop, between two turns or ticks.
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
    /// Pauses the clock, or lets it run again, a whole interval before its next tick. For the pause menu of a single player: it
    /// doesn't change how time passes, and turn-based time doesn't need it.
    /// </summary>
    public Task SetClockPausedAsync(bool paused)
    {
        return RunOnLoopAsync(() =>
        {
            _clockPaused = paused;
            UpdateClock();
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

    private TimeSystem CurrentTimeSystem => TimeSystems.Get(_world.TimeMode);

    private int LobbyCapacity => Math.Min(_settings.MaxPlayers, _savedWorld?.Players.Count ?? _settings.MaxPlayers);

    private void Post(Action work)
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
        });
        return result.Task;
    }

    private async Task LoopAsync()
    {
        await foreach (Action work in _work.Reader.ReadAllAsync())
        {
            try
            {
                work();
            }
            catch (Exception exception)
            {
                _logger.Error($"The game server failed handling something: {exception}");
            }
        }
    }

    private void OnPeerJoined(NetworkPeer peer)
    {
        if (_world is null)
        {
            if (_players.Any(x => SameName(x.Name, peer.PlayerName)) || _players.Count >= LobbyCapacity)
            {
                _ = peer.DisconnectAsync(DisconnectReasons.PlaceTaken);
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
            BroadcastLobby();
            return;
        }

        ServerPlayer player = _players.FirstOrDefault(x => x.PlayerId == peer.PlayerId);
        if (player is null || player.Peer is not null)
        {
            _ = peer.DisconnectAsync(DisconnectReasons.AlreadyPlaying);
            return;
        }

        player.Peer = peer;
        player.LastAddress = peer.RemoteAddress;
        ChooseConnectedHost();
        SendSnapshot(peer);
        Broadcast(new PlayerConnectionChanged(player.PlayerId, true));
        BroadcastLobby();

        //A game without a living player connected waited, maybe on the turn of a player who is still away.
        Advance(eventBag => false);
    }

    private void OnPeerLeft(NetworkPeer peer)
    {
        ServerPlayer player = _players.FirstOrDefault(x => x.Peer == peer);
        if (player is null)
            return;

        if (player.IsHost && _settings.EndsWhenHostLeaves)
        {
            _ = StopAsync(DisconnectReasons.HostLeft);
            return;
        }

        if (_world is null)
        {
            _players.Remove(player);
            ChooseConnectedHost();
            BroadcastLobby();
            return;
        }

        player.Peer = null;
        //Who is away does nothing on the ticks, nor makes them wait.
        player.QueuedRequestId = null;
        player.IsPresenting = false;
        GetCharacter(player)?.SetNextAction(null);
        ChooseConnectedHost();
        Broadcast(new PlayerConnectionChanged(player.PlayerId, false));
        BroadcastLobby();

        //If the game was waiting for that player, its turn is passed now.
        Advance(eventBag => false);
    }

    private void OnMessage(NetworkPeer peer, object message)
    {
        ServerPlayer player = _players.FirstOrDefault(x => x.Peer == peer);
        if (player is null)
            return;

        switch (message)
        {
            case SetReady ready when _world is null:
                player.Ready = ready.Ready && HasSelectedCharacter(player);
                BroadcastLobby();
                break;
            case StartGame when _world is null && player.IsHost:
                if (!_players.All(x => HasSelectedCharacter(x) && (x.IsHost || x.Ready)))
                    ReplyToChoice(player, 0, CharacterChoiceError.PlayersNotReady);
                else if (!CanAnyonePlaySavedGame())
                    ReplyToChoice(player, 0, CharacterChoiceError.NoLivingCharacter);
                else
                    StartPlaying(player);
                break;
            case SubmitCharacter submission:
                SubmitPlayerCharacter(player, submission);
                break;
            case EditCharacter edit when CanEditDraft(edit.CatalogSeed):
                player.DraftCharacter = null;
                player.Ready = false;
                BroadcastLobby();
                break;
            case SelectCharacter selection:
                SelectPlayerCharacter(player, selection);
                break;
            case SubmitAction action:
                SubmitPlayerAction(player, action);
                break;
            case SetTimeMode change when _world is not null:
                ChangeTimeMode(player, change.TimeMode);
                break;
            case SetGameSpeed change when _world is not null:
                ChangeSpeed(player, change.Speed);
                break;
            case PresentingChanged presenting when _world is not null:
                player.IsPresenting = presenting.Presenting;
                break;
            case RequestResync when _world is not null:
                SendSnapshot(peer);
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

    //A saved game that nobody in the lobby has a living character for would wait forever.
    private bool CanAnyonePlaySavedGame()
    {
        if (_savedWorld is null)
            return true;

        //Without character selection, each player gets the character with its name.
        return _savedWorld.Players.Where(x => !x.IsDead)
                                  .Any(character => _players.Any(x => _createDraft is null ? SameName(x.Name, character.Name) : x.CharacterId == character.Id));
    }

    private bool CanClaim(ServerPlayer player, Guid characterId)
    {
        return _savedWorld is not null && _savedWorld.Players.Any(x => x.Id == characterId) &&
               !_players.Any(x => x != player && x.CharacterId == characterId);
    }

    private void SubmitPlayerCharacter(ServerPlayer player, SubmitCharacter submission)
    {
        if (!CanEditDraft(submission.CatalogSeed))
        {
            ReplyToChoice(player, submission.RequestId, CharacterChoiceError.NotANewWorld);
            return;
        }

        CharacterDraft draft = _createDraft(_catalogSeed, player.Name);
        if (!draft.TryApplyBuild(submission.Build))
        {
            ReplyToChoice(player, submission.RequestId, CharacterChoiceError.InvalidCharacter);
            return;
        }
        player.DraftCharacter = draft.Finish();
        player.Ready = false;
        BroadcastLobby();
        ReplyToChoice(player, submission.RequestId, null);
    }

    private void SelectPlayerCharacter(ServerPlayer player, SelectCharacter selection)
    {
        if (_createDraft is null || _world is not null || _savedWorld is null)
        {
            ReplyToChoice(player, selection.RequestId, CharacterChoiceError.NotASavedGame);
            return;
        }
        if (!CanClaim(player, selection.CharacterId))
        {
            ReplyToChoice(player, selection.RequestId, CharacterChoiceError.CharacterUnavailable);
            return;
        }
        if (player.CharacterId != selection.CharacterId)
        {
            player.CharacterId = selection.CharacterId;
            player.Ready = false;
            BroadcastLobby();
        }
        ReplyToChoice(player, selection.RequestId, null);
    }

    private static void ReplyToChoice(ServerPlayer player, int requestId, CharacterChoiceError? error)
    {
        player.Peer.Send(new CharacterChoiceResult(requestId, error));
    }

    private void StartPlaying(ServerPlayer host)
    {
        World world;
        if (_savedWorld is not null)
        {
            world = _savedWorld;
            _savedWorld = null;
            if (_createDraft is null)
                AssignSavedCharacters(world);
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
                ReplyToChoice(host, 0, CharacterChoiceError.WorldNotCreated);
                return;
            }
            if (world.Players.Count != _players.Count)
                throw new InvalidOperationException($"The world has {world.Players.Count} players instead of {_players.Count}");
            world.SetTimeMode(_settings.StartingTimeMode);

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
            player.QueuedRequestId = null;
            player.IsPresenting = false;
        }

        _world = world;
        _engine = new GameEngine(world, _logger);
        _engine.OnInvalidActionResult += OnInvalidActionResult;
        EventBag initialEvents = new EventBag();
        _engine.Next(initialEvents);
        //In a saved game, the characters of the players who didn't join may be the first to play.
        PassTurnsOfAwayPlayers(initialEvents);

        StateCapture capture = new StateCapture();
        WorldState state = world.CaptureState(capture);
        _live = new LiveEntities();
        _live.Add(capture);
        _ids.Reset(NetworkIds.FromState(state).ToList());
        _announcedIds = _ids.Count;
        _tracker.Reset(state);
        _version = 0;
        _firstValidVersion = 0;
        _clockPaused = false;
        _sendingWorld = true;
        UpdateClock();

        BroadcastLobby();
        //Compressed once for everybody.
        FullSnapshot snapshot = CreateSnapshot(state);
        List<Task<bool>> sending = _players.Where(x => x.Peer is not null).Select(x => x.Peer.SendAsync(snapshot)).ToList();
        //The initial snapshot already contains the effects of these discoveries. Present their level-ups once the players have it.
        EventBag initialLevelUps = new EventBag();
        foreach (CharacterBaseSkillLevelChangedEvent levelUp in initialEvents.Events.OfType<CharacterBaseSkillLevelChangedEvent>())
            initialLevelUps.AddEvent(levelUp);
        _ = StartClockOnceSentAsync(_engine, Task.WhenAll(sending), initialLevelUps);
    }

    //Preparing the world takes time, so the clock doesn't count before everybody was sent it. The loop doesn't wait meanwhile.
    private async Task StartClockOnceSentAsync(GameEngine engine, Task sending, EventBag initialLevelUps)
    {
        await Task.WhenAny(sending, Task.Delay(_settings.Connection.Timeout));
        Post(() =>
        {
            if (_engine != engine)
                return;

            _sendingWorld = false;
            if (initialLevelUps.HasEvents())
                BroadcastUpdate(initialLevelUps, _world.CurrentMap);
            UpdateClock();
        });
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
    private void AssignSavedCharacters(World world)
    {
        foreach (ServerPlayer player in _players.Where(x => !world.Players.Any(character => SameName(character.Name, x.Name))).ToList())
        {
            _players.Remove(player);
            _ = player.Peer.DisconnectAsync(DisconnectReasons.NotInSavedGame);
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

    private PlayerCharacter GetCharacter(ServerPlayer player)
    {
        return _world.Players.FirstOrDefault(x => x.Id == player.CharacterId);
    }

    private void SubmitPlayerAction(ServerPlayer player, SubmitAction submitted)
    {
        if (_world is null)
        {
            player.Peer.Send(new ActionRejected(submitted.RequestId, ActionRejectionReason.NotPlaying, null));
            return;
        }

        if (submitted.Version < _firstValidVersion)
        {
            player.Peer.Send(new ActionRejected(submitted.RequestId, ActionRejectionReason.OutOfDate, null));
            return;
        }

        PlayerCharacter character = GetCharacter(player);
        if (character is null || !CurrentTimeSystem.CanAct(_world, character))
        {
            //Without turns, who can't act died after choosing.
            ActionRejectionReason reason = CurrentTimeSystem.ReplacesActions ? ActionRejectionReason.OutOfDate : ActionRejectionReason.NotYourTurn;
            player.Peer.Send(new ActionRejected(submitted.RequestId, reason, null));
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
            player.Peer.Send(new ActionRejected(submitted.RequestId, ActionRejectionReason.Unreadable, null));
            return;
        }

        player.QueuedRequestId = submitted.RequestId;
        character.SetNextAction(action);
        Advance(_engine.Next);
    }

    private void ChangeTimeMode(ServerPlayer player, TimeMode timeMode)
    {
        PlayerCharacter character = GetCharacter(player);
        if (character is not null)
            Advance(eventBag => _engine.SetTimeMode(timeMode, character, eventBag));
    }

    private void ChangeSpeed(ServerPlayer player, int speed)
    {
        PlayerCharacter character = GetCharacter(player);
        if (character is not null)
            Advance(eventBag => _engine.SetSpeed(speed, character, eventBag));
    }

    //From the clock's thread.
    private void OnClockTicked()
    {
        //Never a burst to catch up: while a tick waits or is played, the next ones are dropped.
        if (Interlocked.Exchange(ref _tickQueued, 1) == 1)
            return;

        int clockRun = Volatile.Read(ref _clockRun);
        Post(() =>
        {
            try
            {
                //One that was already waiting when the clock stopped or started again does nothing. Nor does one while a player
                //presents something that takes time, so everyone sees it whole.
                if (_clockRunning && clockRun == _clockRun && !_players.Any(x => x.Peer is not null && x.IsPresenting))
                    Advance(PlayTick);
            }
            finally
            {
                Volatile.Write(ref _tickQueued, 0);
            }
        });
    }

    private bool PlayTick(EventBag eventBag)
    {
        try
        {
            return _engine.Tick(eventBag);
        }
        catch (Exception exception)
        {
            //It would fail again on every tick, so it's logged, what changed is sent and time stops passing by itself.
            _logger.Error($"A tick failed, so the game changed to turn-based time: {exception}");
            try
            {
                _engine.RecoverFromFailedTick(eventBag);
            }
            catch (Exception recoveryException)
            {
                _logger.Error($"Waiting for a player after the failed tick also failed: {recoveryException}");
            }
            return true;
        }
    }

    /// <summary>
    /// What submitting, ticks, switching and connections share: plays, passes the turns of who is away, sends what changed, finishes
    /// what travelling left, resolves the requests that left the queue, and ends the game or updates the clock.
    /// </summary>
    /// <param name="play">Plays, and returns whether anything was played: nothing is captured otherwise.</param>
    private void Advance(Func<EventBag, bool> play)
    {
        EventBag eventBag = new EventBag();
        TileMap previousMap = _world.CurrentMap;
        TimeMode previousTimeMode = _world.TimeMode;

        bool played = play(eventBag);
        played |= PassTurnsOfAwayPlayers(eventBag);
        if (played)
            BroadcastUpdate(eventBag, previousMap);

        //The queue was discarded too: what is on its way can't be performed either.
        if (eventBag.Rested || eventBag.Events.OfType<ShopClosedEvent>().Any() || _world.CurrentMap != previousMap || (_world.TimeMode != previousTimeMode && !CurrentTimeSystem.ReplacesActions))
            _firstValidVersion = _version;

        PlayTheTurnLeftByTravelling(previousMap);
        ResolveRequests();
        if (_world.AllPlayersDead)
            EndGame();
        else
            UpdateClock();
    }

    /// <summary>
    /// The engine stops when the party changes map, so the new map is presented before anyone acts on it. The traveller's step already
    /// consumed its turn, so nobody would send the next action: the rest is played here and sent in an update of its own.
    /// </summary>
    private void PlayTheTurnLeftByTravelling(TileMap previousMap)
    {
        if (_world.AllPlayersDead || _world.CurrentMap == previousMap || CurrentTimeSystem.GetAwaitedPlayer(_world) is not null)
            return;

        EventBag eventBag = new EventBag();
        TileMap arrivalMap = _world.CurrentMap;
        bool played = _engine.Next(eventBag);
        played |= PassTurnsOfAwayPlayers(eventBag);
        if (played)
            BroadcastUpdate(eventBag, arrivalMap);
    }

    //An update can't say it: a tick may have happened before the action arrived, and a tick can leave some queued.
    private void ResolveRequests()
    {
        foreach (ServerPlayer player in _players.Where(x => x.QueuedRequestId is not null))
        {
            if (GetCharacter(player)?.HasNextAction == true)
                continue;

            player.Peer?.Send(new ActionResolved(player.QueuedRequestId.Value));
            player.QueuedRequestId = null;
        }
    }

    private void OnInvalidActionResult(Character performer, CharacterAction action, ActionResult result)
    {
        ServerPlayer player = _players.FirstOrDefault(x => x.CharacterId == performer.Id);
        if (player?.Peer is null || player.QueuedRequestId is not int requestId)
            return;

        _logger.Info($"{action.GetType().Name} of {player.Name} failed with result {result.GetType().Name}");
        player.Peer.Send(new ActionRejected(requestId, ActionRejectionReason.Invalid, StateValues.Capture(result)));
    }

    /// <returns>Whether any turn was passed.</returns>
    private bool PassTurnsOfAwayPlayers(EventBag eventBag)
    {
        bool passed = false;
        //Checked before each turn, as the last of them can die while the others' turns are passed. Without any, the game waits.
        for (int i = 0; i < 1000 && !_world.AllPlayersDead && IsLivingPlayerConnected(); i++)
        {
            PlayerCharacter awaited = CurrentTimeSystem.GetAwaitedPlayer(_world);
            if (awaited is null)
                break;

            ServerPlayer player = _players.FirstOrDefault(x => x.CharacterId == awaited.Id);
            if (player is null || player.Peer is not null)
                break;

            awaited.SetNextAction(new PassAction());
            passed |= _engine.Next(eventBag);
        }
        return passed;
    }

    private bool IsLivingPlayerConnected()
    {
        return _world.Players.Any(character => !character.IsDead && _players.Any(x => x.CharacterId == character.Id && x.Peer is not null));
    }

    private void UpdateClock()
    {
        TimeMode = _world?.TimeMode;
        bool shouldRun = _world is not null && !_sendingWorld && !_clockPaused
                         && CurrentTimeSystem.UsesClock && !_world.AllPlayersDead && IsLivingPlayerConnected();
        TimeSpan interval = shouldRun ? _settings.TickIntervals[_world.Speed - GameSpeed.Fastest] : _clockInterval;
        if (shouldRun == _clockRunning && interval == _clockInterval)
            return;

        _clockRunning = shouldRun;
        _clockInterval = interval;
        Interlocked.Increment(ref _clockRun);
        if (shouldRun)
            _clock.Start(interval);
        else
            _clock.Stop();
    }

    private void BroadcastUpdate(EventBag eventBag, TileMap previousMap)
    {
        //As clients do after applying it: a death at the end of a turn changes what is seen too.
        _world.UpdateVisibility();
        HashSet<Entity> eventEntities = new HashSet<Entity>();
        List<object> events = eventBag.Events.Select(x => StateValues.Capture(x, entity => eventEntities.Add(entity))).ToList();
        TrackedChanges changes = _tracker.Capture(_world, previousMap, eventEntities, eventBag.AffectedMaps);
        _live.Add(changes.Scope);
        if (changes.IsEmpty && !events.Any())
            return;

        string hash = null;
        if (eventBag.AffectedMaps.Count > 0 || IsVerified(previousMap))
        {
            hash = StateHash.Compute(changes.Scope, changes.Progress, _states);
            _lastVerification = Environment.TickCount64;
        }
        changes.Created.ForEach(x => _ids.Assign(x.Id));
        _version++;
        if (_ids.Count > _announcedIds)
        {
            Broadcast(new NetworkIdsAssigned(_ids.ToList().Skip(_announcedIds).ToList()));
            _announcedIds = _ids.Count;
        }

        Broadcast(ToUpdate(changes, events, hash) with { AffectedMaps = eventBag.AffectedMaps.Select(x => _ids.GetId(x.Id)).ToList() });
    }

    private bool IsVerified(TileMap previousMap)
    {
        if (!CurrentTimeSystem.UsesClock || _world.CurrentMap != previousMap)
            return true;

        return Environment.TickCount64 - _lastVerification >= _settings.VerificationInterval.TotalMilliseconds;
    }

    private StateUpdate ToUpdate(TrackedChanges changes, List<object> events, string hash)
    {
        List<MapChange> maps = changes.Maps.Select(x => new MapChange(_ids.GetId(x.MapId),
                                                                      x.Placed.Select(placement => new PlacementChange(_ids.GetId(placement.Id), placement.Position)).ToList(),
                                                                      x.Removed.Select(_ids.GetId).ToList(),
                                                                      x.Piles.Select(pile => new ItemPileChange(pile.Position, pile.Items.Select(_ids.GetId).ToList())).ToList(),
                                                                      x.RemovedPiles,
                                                                      x.Tiles,
                                                                      x.Explored,
                                                                      x.Visible) { DepletedResources = x.DepletedResources }).ToList();
        WorldProgressState progress = changes.Progress;
        ProgressChange progressChange = new ProgressChange(_ids.GetId(progress.CurrentMapId),
                                                           progress.CurrentRound,
                                                           progress.TimeMode,
                                                           progress.TurnQueue.CurrentIndex,
                                                           progress.TurnQueue.CurrentCharacterRemoved,
                                                           changes.TurnQueueChanged ? progress.TurnQueue.Characters.Select(_ids.GetId).ToList() : null,
                                                           changes.HostileFactionsChanged ? progress.HostileFactions : null)
        {
            Speed = progress.Speed,
        };

        return new StateUpdate(_version,
                               changes.Created,
                               changes.Changed.Select(x => new EntityChange(_ids.GetId(x.Id), x.Values)).ToList(),
                               maps,
                               progressChange,
                               events,
                               hash);
    }

    private void SendSnapshot(NetworkPeer peer)
    {
        StateCapture capture = new StateCapture();
        WorldState state = _world.CaptureState(capture);
        _live.Add(capture);
        peer.Send(CreateSnapshot(state));
    }

    private FullSnapshot CreateSnapshot(WorldState state)
    {
        //Entities never sent before get their ids now; the others hear of them with the next update.
        state.Entities.ForEach(x => _ids.Assign(x.Id));
        List<GamePlayer> players = _players.Select(x => new GamePlayer(x.PlayerId, x.CharacterId, x.Name, x.Peer is not null)).ToList();
        return new FullSnapshot(_version, _states.SerializeWorldCompressed(state), _ids.ToList(), players);
    }

    private void EndGame()
    {
        _world = null;
        _engine = null;
        UpdateClock();
        _players.RemoveAll(x => x.Peer is null);
        foreach (ServerPlayer player in _players)
        {
            player.CharacterId = Guid.Empty;
            player.Ready = false;
            player.QueuedRequestId = null;
            player.IsPresenting = false;
        }
        _characterPreferences.Clear();
        _catalogSeed = Random.Shared.Next();
        ChooseConnectedHost();
        BroadcastLobby();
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

    private void BroadcastLobby()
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
        Broadcast(Lobby);
    }

    private void Broadcast(object message)
    {
        foreach (ServerPlayer player in _players.Where(x => x.Peer is not null).ToList())
        {
            player.Peer.Send(message);
        }
    }
}
