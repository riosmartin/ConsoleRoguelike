using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Multiplayer;
using ConsoleRoguelike.Multiplayer.Client;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Multiplayer.Saves;
using ConsoleRoguelike.Multiplayer.Serialization;
using ConsoleRoguelike.Multiplayer.Server;
using ConsoleRoguelike.Networking.Client;
using ConsoleRoguelike.Networking.Discovery;
using ConsoleRoguelike.Networking.Server;
using ConsoleRoguelike.Networking.Transports;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.Application.Sessions;

/// <summary>
/// A game through a server, in its three forms: single player (a server only this process can reach), hosting (a server reachable
/// over TCP too, with this player's client in memory) and joining another host (a client over TCP). It owns the server, if any,
/// and the client, and creates the session the screens play with.
/// </summary>
public class OnlineGame : IAsyncDisposable
{
    public const int DefaultPort = 47700;
    public const string SinglePlayerName = "Potamia";
    public static readonly int MaxPlayers = new GameServerSettings(string.Empty).MaxPlayers;

    private static readonly GameTypeNames TypeNames = new GameTypeNames(typeof(Hero).Assembly);

    public GameClient Client { get; }

    /// <summary>
    /// The server, when this game runs it (single player and hosting).
    /// </summary>
    public GameServer Server { get; }

    /// <summary>
    /// The join requests waiting for this player to decide, when it hosts.
    /// </summary>
    public HostJoinRequests JoinRequests { get; }

    /// <summary>
    /// The TCP port others join on, when hosting.
    /// </summary>
    public int Port { get; }

    public PlayerRole Role { get; }

    /// <summary>
    /// The name this player joined with.
    /// </summary>
    public string PlayerName { get; private set; }

    /// <summary>
    /// The save this game was loaded from, if any.
    /// </summary>
    public SaveGameInfo LoadedSave { get; private set; }
    public bool IsSinglePlayer => Role == PlayerRole.SinglePlayer;
    public bool IsHost => Role == PlayerRole.Host;
    public NetworkGameSession Session { get; private set; }

    /// <summary>
    /// When hosting, what answers the searches for games on the local network. Null if its port couldn't be listened on:
    /// the game can still be joined by address.
    /// </summary>
    public DiscoveryResponder Discovery { get; private set; }

    private int _disposed;
    private readonly Guid _gameId = Guid.NewGuid();

    /// <summary>
    /// Whether a game found on the local network has the same protocol version and build as this client.
    /// </summary>
    public static bool IsCompatible(GameAnnouncement announcement)
    {
        return announcement.ProtocolVersion == GameProtocol.Version && announcement.BuildFingerprint == BuildFingerprint;
    }

    /// <summary>
    /// The build this game plays with, used for the version check.
    /// </summary>
    public static string BuildFingerprint => BuildFingerprints.OfGame(typeof(Hero).Assembly);

    private OnlineGame(GameClient client, GameServer server, HostJoinRequests joinRequests, int port, PlayerRole role)
    {
        Client = client;
        Server = server;
        JoinRequests = joinRequests;
        Port = port;
        Role = role;
    }

    /// <summary>
    /// A single-player game: the server only accepts this process.
    /// </summary>
    /// <param name="savedWorld">The world to play instead of a new one, when loading a save.</param>
    /// <param name="startingTimeMode">How time passes when a new game starts; by default, as <see cref="GameServerSettings"/> says.</param>
    public static OnlineGame CreateSinglePlayer(Logger logger, World savedWorld = null, IReadOnlyDictionary<string, Guid> characterPreferences = null,
                                                TimeMode? startingTimeMode = null)
    {
        InMemoryTransport transport = new InMemoryTransport();
        GameServer server = CreateServer(transport, new AcceptEveryoneApprover(), logger, singlePlayer: true, startingTimeMode: startingTimeMode);
        if (savedWorld is not null)
            _ = server.LoadGameAsync(savedWorld, characterPreferences);
        server.Start();
        return new OnlineGame(CreateClient(transport, logger), server, null, 0, PlayerRole.SinglePlayer);
    }

    /// <summary>
    /// Hosts a game: others join over TCP on the port (0 for any free one), and this player joins in memory, as the host.
    /// </summary>
    /// <exception cref="System.Net.Sockets.SocketException">The port can't be listened on, for example because it is in use.</exception>
    /// <param name="savedWorld">The world to play instead of a new one, when loading a save.</param>
    /// <param name="discovery">Where the game is announced on the local network; by default, UDP port <see cref="DiscoverySettings.DefaultPort"/>.</param>
    /// <param name="startingTimeMode">How time passes when a new game starts; by default, as <see cref="GameServerSettings"/> says.</param>
    public static OnlineGame CreateHost(int port, BanList bans, Logger logger, World savedWorld = null, DiscoverySettings discovery = null,
                                        IReadOnlyDictionary<string, Guid> characterPreferences = null, bool allowDifferentVersions = false,
                                        TimeMode? startingTimeMode = null)
    {
        InMemoryTransport local = new InMemoryTransport();
        HostJoinRequests joinRequests = new HostJoinRequests(bans);
        GameServer server = CreateServer(new CombinedTransport(local, new TcpTransport("0.0.0.0", port)), joinRequests, logger,
                                         allowDifferentVersions: allowDifferentVersions, startingTimeMode: startingTimeMode);
        //Queued before the server starts listening, so it is in place before anyone asks to join.
        if (savedWorld is not null)
            _ = server.LoadGameAsync(savedWorld, characterPreferences);
        CombinedTransportListener listener;
        try
        {
            listener = (CombinedTransportListener)server.Start();
        }
        catch
        {
            _ = server.StopAsync("The port couldn't be listened on");
            throw;
        }
        int actualPort = ((TcpTransportListener)listener.Listeners[1]).Port;
        OnlineGame game = new OnlineGame(CreateClient(local, logger), server, joinRequests, actualPort, PlayerRole.Host);
        game.StartAnnouncing(discovery ?? new DiscoverySettings(), logger);
        return game;
    }

    private void StartAnnouncing(DiscoverySettings settings, Logger logger)
    {
        DiscoveryResponder responder = new DiscoveryResponder(Announce, settings, logger);
        try
        {
            responder.Start();
            Discovery = responder;
        }
        catch (System.Net.Sockets.SocketException exception)
        {
            logger?.Warning($"The game can't be announced on the local network (UDP port {settings.Port}): {exception.Message}");
            _ = responder.DisposeAsync();
        }
    }

    //Read from the network thread: the lobby is replaced whole by the server, never changed.
    private GameAnnouncement Announce()
    {
        LobbyState lobby = Server.Lobby;
        int capacity = Math.Min(MaxPlayers, lobby.SavedParty?.Count ?? MaxPlayers);
        return new GameAnnouncement(_gameId, PlayerName ?? string.Empty, GameProtocol.Version, BuildFingerprint, lobby.Players.Count, capacity, Port, !lobby.InGame, true)
        {
            AllowDifferentVersions = Server.AllowDifferentVersions,
        };
    }

    /// <summary>
    /// Another player's game, joined over TCP.
    /// </summary>
    public static OnlineGame CreateGuest(string address, int port, Logger logger)
    {
        return new OnlineGame(CreateClient(new TcpTransport(address, port), logger), null, null, port, PlayerRole.Guest);
    }

    /// <summary>
    /// A game from a save: single player if it was saved alone, hosted on the port otherwise. Join it with <see cref="SaveGameInfo.HostName"/>,
    /// whose character this player gets back.
    /// </summary>
    /// <exception cref="SaveGameException">The saved world can't be restored, as can happen with a save from an older build.</exception>
    /// <exception cref="System.Net.Sockets.SocketException">Hosting, the port can't be listened on.</exception>
    public static OnlineGame CreateFromSave(SaveGame save, int port, BanList bans, Logger logger, DiscoverySettings discovery = null, TimeMode? startingTimeMode = null)
    {
        World world;
        try
        {
            world = World.RestoreState(save.World, new WorldGenerator().CreateWorldProperties());
        }
        catch (Exception exception)
        {
            logger?.Error($"The save '{save.Info.Name}' couldn't be restored: {exception}");
            throw new SaveGameException(SaveGameError.WorldNotRestorable, "This save can't be loaded by this version of the game", exception);
        }
        OnlineGame game = save.Info.SinglePlayer
            ? CreateSinglePlayer(logger, world, save.World.PlayerCharacters, startingTimeMode)
            : CreateHost(port, bans, logger, world, discovery, save.World.PlayerCharacters, startingTimeMode: startingTimeMode);
        game.LoadedSave = save.Info;
        return game;
    }

    /// <summary>
    /// The folder with the saves this build reads and writes.
    /// </summary>
    public static SaveGameFolder CreateSaveFolder(string directory)
    {
        return new SaveGameFolder(directory, new StateJsonSerializer(TypeNames), BuildFingerprint);
    }

    /// <summary>
    /// Saves the game being played as a new save, from the server's world between two turns or ticks. Only the game's own server can,
    /// so only the host (or the single player) saves.
    /// </summary>
    /// <exception cref="SaveGameException">There is no game to save, or the save can't be written (a name already used, for example).</exception>
    public async Task<SaveGameInfo> SaveAsync(string name, SaveGameFolder folder)
    {
        if (Server is null)
            throw new SaveGameException(SaveGameError.NotTheHost, "Only the host can save the game");

        //Read on the caller's thread (the game's), which is the one that changes the client's world.
        List<string> players = Client.World?.Players.Select(x => x.Name).ToList() ?? throw new SaveGameException(SaveGameError.NoGame, "There is no game to save");
        WorldState world = await Server.CaptureSaveAsync() ?? throw new SaveGameException(SaveGameError.NoGame, "There is no game to save");
        return await Task.Run(() => folder.Save(name, IsSinglePlayer, PlayerName, players, world));
    }

    /// <summary>
    /// Pauses continuous time, as the pause menu does. Only in single player: the others keep playing behind a host's menu.
    /// </summary>
    public Task SetClockPausedAsync(bool paused)
    {
        return IsSinglePlayer && Server is not null ? Server.SetClockPausedAsync(paused) : Task.CompletedTask;
    }

    /// <summary>
    /// Joins the lobby with the player's name independently of their character's name.
    /// </summary>
    public Task<JoinResult> JoinAsync(string playerName)
    {
        PlayerName = playerName;
        return Client.JoinAsync(playerName, BuildFingerprint);
    }

    /// <summary>
    /// The session for the game the client is playing, created the first time. It follows the client's world through resyncs.
    /// </summary>
    public NetworkGameSession GetSession()
    {
        Session ??= new NetworkGameSession(Client);
        return Session;
    }

    /// <summary>
    /// Lets the session of the game that ended go: the next game gets a new one.
    /// </summary>
    public void EndSession()
    {
        Session?.Dispose();
        Session = null;
        LoadedSave = null;
    }

    /// <summary>
    /// Leaves the game: the host stops it for everyone, anyone else just disconnects.
    /// </summary>
    public async Task LeaveAsync()
    {
        if (Role == PlayerRole.Guest && Client.IsConnected)
            await Client.LeaveAsync("Left the game");
        await DisposeAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 1)
            return;

        EndSession();
        if (Discovery is not null)
            await Discovery.DisposeAsync();
        await Client.DisposeAsync();
        if (Server is not null)
            await Server.StopAsync(DisconnectReasons.HostLeft);
        GC.SuppressFinalize(this);
    }

    private static GameServer CreateServer(Transport transport, JoinApprover hostApprover, Logger logger, bool singlePlayer = false,
                                           bool allowDifferentVersions = false, TimeMode? startingTimeMode = null)
    {
        WorldGenerator generator = new WorldGenerator();
        WorldProperties properties = generator.CreateWorldProperties();
        GameServerSettings settings = singlePlayer
            ? new GameServerSettings(BuildFingerprint) { MaxPlayers = 1 }
            : new GameServerSettings(BuildFingerprint) { AllowDifferentVersions = allowDifferentVersions };
        if (startingTimeMode is { } timeMode)
            settings = settings with { StartingTimeMode = timeMode };
        return new GameServer(transport, settings, generator.GenerateWithCharacters,
                              (seed, name) => StarterCharacters.CreateDraft(properties, seed, name), TypeNames, hostApprover, logger);
    }

    private static GameClient CreateClient(Transport transport, Logger logger)
    {
        return new GameClient(transport, new Networking.Connections.ConnectionSettings(), TypeNames, new WorldGenerator().CreateWorldProperties(), logger);
    }
}
