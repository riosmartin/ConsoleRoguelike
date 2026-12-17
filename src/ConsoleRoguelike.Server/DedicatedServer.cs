using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Multiplayer;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Multiplayer.Saves;
using ConsoleRoguelike.Multiplayer.Serialization;
using ConsoleRoguelike.Multiplayer.Server;
using ConsoleRoguelike.Networking.Discovery;
using ConsoleRoguelike.Networking.Server;
using ConsoleRoguelike.Networking.Transports;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.Server;

/// <summary>
/// A game server with no player of its own, for playing online (players join with its address and port) or on a local network.
/// Whoever leads the lobby starts the games, and leaving doesn't end them: the next connected player leads. Players asking to join
/// are accepted, rejected or banned from the console, unless everyone not banned is let in. The console also saves the game.
/// What happens (players joining, leaving, asking to join, games starting and ending) is written to the output by <see cref="Update"/>,
/// and commands are run by <see cref="ExecuteAsync"/>, both from the same thread.
/// </summary>
public class DedicatedServer : IAsyncDisposable
{
    private static readonly GameTypeNames TypeNames = new GameTypeNames(typeof(Hero).Assembly);

    private readonly ServerOptions _options;
    private readonly Logger _logger;
    private readonly TextWriter _output;
    private readonly BanList _bans;
    private readonly SaveGameFolder _saves;
    private readonly Guid _gameId = Guid.NewGuid();
    private readonly HashSet<PendingJoinRequest> _announcedRequests = new HashSet<PendingJoinRequest>();
    private LobbyState _lastLobby = new LobbyState(new List<LobbyPlayer>(), false);
    private DiscoveryResponder _discovery;
    private int _stopped;

    /// <summary>
    /// The build players need: the same as the game's with this content.
    /// </summary>
    public static string BuildFingerprint => BuildFingerprints.OfGame(typeof(Hero).Assembly);

    public GameServer Server { get; private set; }

    /// <summary>
    /// The players asking to join, when the console decides. Null with <see cref="ServerOptions.AcceptEveryone"/>.
    /// </summary>
    public HostJoinRequests JoinRequests { get; }

    /// <summary>
    /// The TCP port players join on, once started.
    /// </summary>
    public int Port { get; private set; }

    /// <summary>
    /// The UDP port the game is announced on, once started, or null if it isn't announced.
    /// </summary>
    public int? LanPort => _discovery?.Port;

    public DedicatedServer(ServerOptions options, Logger logger, TextWriter output)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? new NullLogger();
        _output = output ?? throw new ArgumentNullException(nameof(output));
        string savesDirectory = options.SavesDirectory ?? "saves";
        _bans = LoadBans(Path.Combine(savesDirectory, "bans.json"));
        _saves = new SaveGameFolder(savesDirectory, new StateJsonSerializer(TypeNames), BuildFingerprint);
        JoinRequests = options.AcceptEveryone ? null : new HostJoinRequests(_bans);
    }

    private BanList LoadBans(string path)
    {
        try
        {
            return new BanList(path);
        }
        catch (Exception exception) when (exception is IOException or Newtonsoft.Json.JsonException or UnauthorizedAccessException)
        {
            _logger.Warning($"The ban list at {path} couldn't be read, so bans are kept only until the server stops: {exception.Message}");
            return new BanList();
        }
    }

    /// <summary>
    /// Loads the save, if any, and starts listening.
    /// </summary>
    /// <exception cref="SaveGameException">The save to load doesn't exist or can't be loaded.</exception>
    /// <exception cref="System.Net.Sockets.SocketException">The port can't be listened on.</exception>
    public async Task StartAsync()
    {
        if (Server is not null)
            throw new InvalidOperationException("The server already started");

        (World World, Dictionary<string, Guid> Preferences) saved = _options.LoadSave is null ? default : LoadWorld(_options.LoadSave);
        WorldGenerator generator = new WorldGenerator();
        WorldProperties properties = generator.CreateWorldProperties();
        GameServerSettings settings = new GameServerSettings(BuildFingerprint) { EndsWhenHostLeaves = false };
        JoinApprover approver = JoinRequests ?? (JoinApprover)new AcceptUnbannedApprover(_bans);
        Server = new GameServer(new TcpTransport("0.0.0.0", _options.Port), settings, generator.GenerateWithCharacters,
                                (seed, name) => StarterCharacters.CreateDraft(properties, seed, name), TypeNames, approver, _logger);
        //Queued before the server starts listening, so it is in place before anyone asks to join. It runs on the server's loop,
        //which only starts with the server: it is awaited after.
        Task loading = saved.World is null ? Task.CompletedTask : Server.LoadGameAsync(saved.World, saved.Preferences);

        try
        {
            Port = ((TcpTransportListener)Server.Start()).Port;
        }
        catch
        {
            await Server.StopAsync("The port couldn't be listened on");
            throw;
        }
        await loading;

        Write($"Listening on TCP port {Port} (build {BuildFingerprint}).");
        if (saved.World is not null)
            Write($"Playing the save '{_options.LoadSave}' with the original party: {string.Join(", ", saved.World.Players.Select(x => x.Name))}.");
        if (_options.AnnounceOnLan)
            StartAnnouncing();
        Write(_options.AcceptEveryone ? "Everyone who isn't banned joins without asking." : "Players asking to join wait for accept, reject or ban.");
    }

    private (World World, Dictionary<string, Guid> Preferences) LoadWorld(string name)
    {
        SaveGameInfo info = _saves.List().FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase))
                            ?? throw new SaveGameException(SaveGameError.NotFound, $"There is no save called '{name}' in {_saves.Directory}");
        SaveGame save = _saves.Load(info);
        try
        {
            return (World.RestoreState(save.World, new WorldGenerator().CreateWorldProperties()), save.World.PlayerCharacters);
        }
        catch (Exception exception)
        {
            _logger.Error($"The save '{name}' couldn't be restored: {exception}");
            throw new SaveGameException(SaveGameError.WorldNotRestorable, "This save can't be loaded by this version of the game", exception);
        }
    }

    private void StartAnnouncing()
    {
        DiscoveryResponder responder = new DiscoveryResponder(Announce, new DiscoverySettings { Port = _options.LanPort }, _logger);
        try
        {
            responder.Start();
            _discovery = responder;
            Write($"Announced in the local network on UDP port {responder.Port} as '{_options.Name}'.");
        }
        catch (System.Net.Sockets.SocketException exception)
        {
            Write($"The game can't be announced in the local network (UDP port {_options.LanPort}): {exception.Message}");
            _ = responder.DisposeAsync();
        }
    }

    private GameAnnouncement Announce()
    {
        LobbyState lobby = Server.Lobby;
        int maxPlayers = new GameServerSettings(string.Empty).MaxPlayers;
        int capacity = Math.Min(maxPlayers, lobby.SavedParty?.Count ?? maxPlayers);
        return new GameAnnouncement(_gameId, _options.Name, GameProtocol.Version, BuildFingerprint, lobby.Players.Count, capacity, Port, !lobby.InGame);
    }

    /// <summary>
    /// Writes what changed since the last call: players joining, leaving, leading the lobby, asking to join, and games starting and ending.
    /// </summary>
    public void Update()
    {
        if (Server is null)
            return;

        LobbyState lobby = Server.Lobby;
        if (!ReferenceEquals(lobby, _lastLobby))
        {
            WriteLobbyChanges(_lastLobby, lobby);
            _lastLobby = lobby;
        }

        if (JoinRequests is null)
            return;

        List<PendingJoinRequest> pending = JoinRequests.Pending.ToList();
        _announcedRequests.IntersectWith(pending);
        for (int i = 0; i < pending.Count; i++)
        {
            if (_announcedRequests.Add(pending[i]))
                Write($"{pending[i].Request.PlayerName} ({pending[i].Request.RemoteAddress}) asks to join: accept {i + 1}, reject {i + 1} or ban {i + 1}.");
        }
    }

    private void WriteLobbyChanges(LobbyState before, LobbyState after)
    {
        foreach (LobbyPlayer player in after.Players)
        {
            LobbyPlayer previous = before.Players.FirstOrDefault(x => x.PlayerId == player.PlayerId);
            if (previous is null)
                Write(player.Connected ? $"{player.Name} joined." : $"{player.Name} is one of the game's players, away.");
            else if (previous.Connected != player.Connected)
                Write(player.Connected ? $"{player.Name} is back." : $"{player.Name} left: their character does nothing until they come back, or the game waits if nobody with a living character is left.");

            if (player.IsHost && previous?.IsHost != true)
                Write($"{player.Name} leads the lobby.");
        }
        foreach (LobbyPlayer player in before.Players.Where(x => after.Players.All(y => y.PlayerId != x.PlayerId)))
        {
            Write($"{player.Name} left.");
        }

        if (!before.InGame && after.InGame)
            Write("The game started.");
        else if (before.InGame && !after.InGame)
            Write("The game ended: everyone is back in the lobby.");
    }

    /// <summary>
    /// Runs a console command.
    /// </summary>
    /// <returns>False when the command asks the server to stop.</returns>
    public async Task<bool> ExecuteAsync(string line)
    {
        string[] words = (line ?? string.Empty).Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
            return true;

        string argument = words.Length > 1 ? words[1].Trim() : null;
        switch (words[0].ToLowerInvariant())
        {
            case "help":
                WriteHelp();
                break;
            case "status":
                WriteStatus();
                break;
            case "requests":
                WriteRequests();
                break;
            case "accept":
            case "reject":
            case "ban":
                Decide(words[0].ToLowerInvariant(), argument);
                break;
            case "bans":
                Write(_bans.Addresses.Count == 0 ? "Nobody is banned." : $"Banned: {string.Join(", ", _bans.Addresses)}");
                break;
            case "unban":
                Unban(argument);
                break;
            case "save":
                await SaveAsync(argument);
                break;
            case "saves":
                WriteSaves();
                break;
            case "stop":
            case "quit":
                return false;
            default:
                Write($"Unknown command '{words[0]}'. Write help for the list.");
                break;
        }
        return true;
    }

    private void WriteHelp()
    {
        Write("status              Players, and whether a game is on");
        Write("requests            Players asking to join");
        Write("accept|reject|ban N The Nth player asking to join (1 when left out)");
        Write("bans / unban ADDR   Banned addresses, and removing one");
        Write("save NAME           Save the game being played");
        Write("saves               The saves, newest first");
        Write("stop                Stop the server (players are disconnected)");
    }

    private void WriteStatus()
    {
        LobbyState lobby = Server.Lobby;
        string lan = _discovery is null ? "not announced in the local network" : $"announced on UDP port {_discovery.Port}";
        Write($"TCP port {Port}, {lan}. {(lobby.InGame ? $"A game is being played{DescribeTime(Server.TimeMode)}." : "In the lobby.")}");
        if (lobby.Players.Count == 0)
        {
            Write("Nobody is here.");
            return;
        }
        foreach (LobbyPlayer player in lobby.Players)
        {
            string state = player.IsHost ? "leads the lobby" : player.Ready ? "ready" : "not ready";
            Write($"  {player.Name}: {(player.Connected ? state : "away")}");
        }
    }

    private static string DescribeTime(TimeMode? timeMode)
    {
        return timeMode switch
        {
            TimeMode.Continuous => " in continuous time",
            TimeMode.TurnBased => " in turn-based time",
            _ => string.Empty,
        };
    }

    private void WriteRequests()
    {
        if (JoinRequests is null)
        {
            Write("Everyone who isn't banned joins without asking.");
            return;
        }

        List<PendingJoinRequest> pending = JoinRequests.Pending.ToList();
        if (pending.Count == 0)
            Write("Nobody is asking to join.");
        for (int i = 0; i < pending.Count; i++)
        {
            Write($"  {i + 1}. {pending[i].Request.PlayerName} ({pending[i].Request.RemoteAddress})");
        }
    }

    private void Decide(string decision, string argument)
    {
        if (JoinRequests is null)
        {
            Write("Everyone who isn't banned joins without asking.");
            return;
        }

        List<PendingJoinRequest> pending = JoinRequests.Pending.ToList();
        int number = 1;
        if ((argument is not null && !int.TryParse(argument, out number)) || number < 1 || number > pending.Count)
        {
            Write(pending.Count == 0 ? "Nobody is asking to join." : $"Write a number from 1 to {pending.Count}.");
            return;
        }

        PendingJoinRequest request = pending[number - 1];
        string who = $"{request.Request.PlayerName} ({request.Request.RemoteAddress})";
        switch (decision)
        {
            case "accept":
                JoinRequests.Accept(request);
                Write($"{who} was accepted.");
                break;
            case "reject":
                JoinRequests.Reject(request);
                Write($"{who} was rejected.");
                break;
            default:
                JoinRequests.Ban(request);
                Write($"{who} was banned.");
                break;
        }
    }

    private void Unban(string address)
    {
        if (address is null || !_bans.Contains(address))
        {
            Write(address is null ? "Write the address to unban." : $"{address} isn't banned.");
            return;
        }

        _bans.Unban(address);
        Write($"{address} isn't banned any more.");
    }

    private async Task SaveAsync(string name)
    {
        try
        {
            WorldState world = await Server.CaptureSaveAsync() ?? throw new SaveGameException(SaveGameError.NoGame, "There is no game to save");
            LobbyState lobby = Server.Lobby;
            string host = lobby.Players.FirstOrDefault(x => x.IsHost)?.Name ?? lobby.Players.FirstOrDefault()?.Name;
            SaveGameInfo info = await Task.Run(() => _saves.Save(name, false, host, lobby.Players.Select(x => x.CharacterName ?? x.Name).ToList(), world));
            Write($"Saved as '{info.Name}'.");
        }
        catch (SaveGameException exception)
        {
            Write(exception.Message);
        }
    }

    private void WriteSaves()
    {
        List<SaveGameInfo> saves = _saves.List();
        if (saves.Count == 0)
            Write("There are no saves.");
        foreach (SaveGameInfo save in saves)
        {
            Write($"  {save.Name}  {save.SavedAt.ToLocalTime():yyyy-MM-dd HH:mm}  {string.Join(", ", save.Players)}");
        }
    }

    private void Write(string text)
    {
        _output.WriteLine(text);
        _logger.Info(text);
    }

    /// <summary>
    /// Stops the server: every player is disconnected, told why.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _stopped, 1) == 1)
            return;

        if (_discovery is not null)
            await _discovery.DisposeAsync();
        if (Server is not null)
            await Server.StopAsync(DisconnectReasons.ServerShuttingDown);
        GC.SuppressFinalize(this);
    }
}
