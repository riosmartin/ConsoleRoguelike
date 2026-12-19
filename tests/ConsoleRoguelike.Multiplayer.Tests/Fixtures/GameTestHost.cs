using ConsoleRoguelike.Multiplayer.Client;
using ConsoleRoguelike.Multiplayer.Server;
using ConsoleRoguelike.Networking.Client;
using ConsoleRoguelike.Networking.Connections;
using ConsoleRoguelike.Networking.Server;
using ConsoleRoguelike.Networking.Transports;

namespace ConsoleRoguelike.Multiplayer.Tests.Fixtures;

/// <summary>
/// A game server and its clients over in-memory transport, optionally using TCP for remote guests. It drives each client's <see cref="GameClient.Update"/> the way
/// the game loop will, keeps the events every client received, and compares their worlds with the server's.
/// </summary>
public class GameTestHost : IAsyncDisposable
{
    public const string Build = "test-build";
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    public static readonly ConnectionSettings Connection = new ConnectionSettings
    {
        HeartbeatInterval = TimeSpan.FromMilliseconds(100),
        Timeout = TimeSpan.FromSeconds(5),
    };

    private readonly List<GameClient> _clients = new List<GameClient>();
    private readonly StateJsonSerializer _serializer = new StateJsonSerializer(DemoContent.TypeNames);

    public InMemoryTransport Transport { get; } = new InMemoryTransport();
    private readonly TcpTransport _guestTransport;

    /// <summary>
    /// What the server sent, recorded on its side of the connections.
    /// </summary>
    public RecordingTransport Recording { get; }
    public GameServer Server { get; }

    /// <summary>
    /// The server's clock: continuous time only moves when the test ticks it.
    /// </summary>
    public ManualTickClock Clock { get; } = new ManualTickClock();
    public Dictionary<GameClient, List<Event>> Events { get; } = new Dictionary<GameClient, List<Event>>();

    /// <param name="dedicated">A dedicated server: the game goes on when its host leaves.</param>
    /// <param name="timeMode">How time passes when a new game starts.</param>
    /// <param name="serverConnection">The server's limits, when the test needs others.</param>
    /// <param name="verificationInterval">How often the clients verify their copy. Every update unless the test says otherwise.</param>
    /// <param name="useTcpGuests">Use the host's combined in-memory and loopback TCP transports for guests.</param>
    public GameTestHost(Func<List<string>, World> createWorld = null, JoinApprover hostApprover = null, int maxPlayers = 8, ConsoleRoguelike.Shared.Logging.Logger logger = null, bool dedicated = false,
                        TimeMode timeMode = TimeMode.TurnBased, ConnectionSettings serverConnection = null, TimeSpan? verificationInterval = null, bool useTcpGuests = false)
    {
        GameServerSettings settings = new GameServerSettings(Build) { MaxPlayers = maxPlayers, HandshakeTimeout = TimeSpan.FromSeconds(2), Connection = serverConnection ?? Connection, EndsWhenHostLeaves = !dedicated, StartingTimeMode = timeMode,
                                                                    VerificationInterval = verificationInterval ?? TimeSpan.Zero };
        if (useTcpGuests)
        {
            Server = new GameServer(new CombinedTransport(Transport, new TcpTransport("127.0.0.1", 0)), settings, createWorld ?? TestGames.CreateWorld, DemoContent.TypeNames, hostApprover, logger, Clock);
            CombinedTransportListener listener = (CombinedTransportListener)Server.Start();
            _guestTransport = new TcpTransport("127.0.0.1", ((TcpTransportListener)listener.Listeners[1]).Port);
        }
        else
        {
            Recording = new RecordingTransport(Transport);
            Server = new GameServer(Recording, settings, createWorld ?? TestGames.CreateWorld, DemoContent.TypeNames, hostApprover, logger, Clock);
            Server.Start();
        }
    }

    public async ValueTask DisposeAsync()
    {
        foreach (GameClient client in _clients)
        {
            await client.DisposeAsync();
        }
        await Server.DisposeAsync();
    }

    public GameClient CreateClient()
    {
        Transport transport = _guestTransport is not null && _clients.Count > 0 ? _guestTransport : Transport;
        GameClient client = new GameClient(transport, Connection, DemoContent.TypeNames, DemoContent.CreateProperties());
        _clients.Add(client);
        Events[client] = new List<Event>();
        return client;
    }

    public async Task<JoinResult> TryJoinAsync(GameClient client, string name)
    {
        return await client.JoinAsync(name, Build).WaitAsync(Timeout);
    }

    public async Task<GameClient> JoinAsync(string name)
    {
        GameClient client = CreateClient();
        JoinResult result = await TryJoinAsync(client, name);
        Assert.True(result.Joined, $"{name} couldn't join: {result.RejectionReason} {result.Closure}");
        await UntilAsync(() => client.Lobby?.Players.Any(x => x.Name == name) == true, client);
        return client;
    }

    /// <summary>
    /// Joins the players in order (the first one is the host), makes the others ready, and starts the game.
    /// </summary>
    public async Task<List<GameClient>> StartGameAsync(params string[] names)
    {
        List<GameClient> clients = new List<GameClient>();
        foreach (string name in names)
        {
            clients.Add(await JoinAsync(name));
        }

        foreach (GameClient client in clients.Skip(1))
        {
            await client.SetReadyAsync(true);
        }
        await UntilAsync(() => Server.Lobby.Players.Count == names.Length && Server.Lobby.Players.Where(x => !x.IsHost).All(x => x.Ready));

        await clients[0].StartGameAsync();
        await UntilAsync(() => clients.All(x => x.World is not null), clients.ToArray());
        return clients;
    }

    /// <summary>
    /// Updates the clients, as frames of the game loop, until the condition holds.
    /// </summary>
    public async Task UntilAsync(Func<bool> condition, params GameClient[] clients)
    {
        DateTime limit = DateTime.UtcNow + Timeout;
        while (!condition())
        {
            if (DateTime.UtcNow > limit)
                throw new TimeoutException("The condition didn't hold in time");

            Update(clients);
            await Task.Delay(5);
        }
    }

    public void Update(params GameClient[] clients)
    {
        foreach (GameClient client in clients)
        {
            EventBag eventBag = new EventBag();
            while (client.Update(eventBag))
            {
            }
            Events[client].AddRange(eventBag.Events);
        }
    }

    /// <summary>
    /// Waits until the server handled everything sent to it and every client applied its last update.
    /// </summary>
    public async Task SettleAsync(params GameClient[] clients)
    {
        await Server.CaptureWorldAsync().WaitAsync(Timeout);
        int version = Server.Version;
        await UntilAsync(() => clients.All(x => x.Version >= version && !x.IsWaitingForResync), clients);
        await Task.Delay(20);
        Update(clients);
    }

    /// <summary>
    /// Ticks the clock once it runs, and waits until every client has what the tick did.
    /// </summary>
    public async Task TickAsync(params GameClient[] clients)
    {
        await UntilAsync(() => Clock.IsRunning, clients);
        Clock.Tick();
        await SettleAsync(clients);
    }

    /// <summary>
    /// Every client's whole world is the server's: maps, visibility, entities and progress.
    /// </summary>
    public async Task AssertInSyncAsync(params GameClient[] clients)
    {
        await SettleAsync(clients);
        string server = Canonical(await Server.CaptureWorldAsync());
        foreach (GameClient client in clients)
        {
            Assert.False(client.IsWaitingForResync);
            Assert.Equal(server, Canonical(client.World.CaptureState()));
        }
    }

    /// <summary>
    /// The current player's client.
    /// </summary>
    public static GameClient Current(IEnumerable<GameClient> clients)
    {
        return clients.Single(x => x.IsMyTurn);
    }

    private string Canonical(WorldState state)
    {
        return _serializer.SerializeCanonical(new
        {
            state.CurrentMapId,
            state.CurrentRound,
            state.TimeMode,
            state.Speed,
            state.Players,
            state.TurnQueue,
            state.HostileFactions,
            Maps = state.Maps.OrderBy(x => x.Id).Select(x => new
            {
                x.Id,
                x.Tiles,
                x.Visibility,
                VisibleTiles = x.VisibleTiles.OrderBy(point => point.X).ThenBy(point => point.Y).ToList(),
                Inhabitants = x.Inhabitants.OrderBy(inhabitant => inhabitant.Id).ToList(),
                Piles = x.ItemPiles.OrderBy(pile => pile.Position.X).ThenBy(pile => pile.Position.Y).ToList(),
                x.Transitions,
                x.BorderingMaps,
                x.NameId,
                x.PopulationRules,
                x.Premises,
                x.HasDaylight,
                x.IsWilderness,
                x.DepletedResources,
                x.LitInterior,
            }).ToList(),
            Entities = state.Entities.OrderBy(x => x.Id).ToList(),
        });
    }
}
