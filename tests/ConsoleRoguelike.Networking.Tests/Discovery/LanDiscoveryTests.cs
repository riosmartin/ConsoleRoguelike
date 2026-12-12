using ConsoleRoguelike.Networking.Discovery;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ConsoleRoguelike.Networking.Tests.Discovery;

/// <summary>
/// Finding games with real UDP on the loopback address: responders on free ports, and a finder sending its searches to them.
/// </summary>
public class LanDiscoveryTests : IAsyncLifetime
{
    private static readonly DiscoverySettings Fast = new DiscoverySettings
    {
        Port = 0,
        SearchInterval = TimeSpan.FromMilliseconds(50),
        GameLifetime = TimeSpan.FromMilliseconds(500),
    };

    private readonly List<IAsyncDisposable> _disposables = new List<IAsyncDisposable>();

    public Task InitializeAsync()
    {
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        foreach (IAsyncDisposable disposable in _disposables)
        {
            await disposable.DisposeAsync();
        }
    }

    private static readonly Guid AnasGame = Guid.NewGuid();

    private static GameAnnouncement Announcement(string name = "Ana's game", int players = 1, bool inLobby = true, Guid? gameId = null)
    {
        return new GameAnnouncement(gameId ?? AnasGame, name, 1, "build", players, 8, 47700, inLobby);
    }

    private DiscoveryResponder Responder(Func<GameAnnouncement> announce)
    {
        DiscoveryResponder responder = new DiscoveryResponder(announce, Fast);
        _disposables.Add(responder);
        responder.Start();
        return responder;
    }

    private LanGameFinder Finder(params int[] ports)
    {
        LanGameFinder finder = new LanGameFinder(Fast, ports.Select(x => new IPEndPoint(IPAddress.Loopback, x)).ToList());
        _disposables.Add(finder);
        finder.Start();
        return finder;
    }

    private static async Task UntilAsync(Func<bool> condition)
    {
        DateTime limit = DateTime.UtcNow + Inbox<object>.Timeout;
        while (!condition())
        {
            if (DateTime.UtcNow > limit)
                throw new TimeoutException("The condition didn't hold in time");
            await Task.Delay(10);
        }
    }

    [Fact]
    public async Task Finder_FindsAResponder_WithItsAnnouncementAndAddress()
    {
        DiscoveryResponder responder = Responder(() => Announcement());

        LanGameFinder finder = Finder(responder.Port);
        await UntilAsync(() => finder.Games.Count == 1);

        DiscoveredGame game = finder.Games[0];
        Assert.Equal(Announcement(), game.Announcement);
        Assert.Equal(IPAddress.Loopback, game.Address);
        Assert.True(responder.Port > 0);
    }

    [Fact]
    public async Task Responder_AnnouncesTheGameAsItIsWhenAsked()
    {
        int players = 1;
        DiscoveryResponder responder = Responder(() => Announcement(players: players, inLobby: players < 3));
        LanGameFinder finder = Finder(responder.Port);
        await UntilAsync(() => finder.Games.Count == 1);

        players = 3;

        await UntilAsync(() => finder.Games.Single().Announcement.Players == 3);
        Assert.False(finder.Games.Single().Announcement.InLobby);
    }

    [Fact]
    public async Task Finder_ListsSeveralGamesByName()
    {
        Guid bosGame = Guid.NewGuid();
        DiscoveryResponder bo = Responder(() => Announcement("Bo's game", gameId: bosGame) with { TcpPort = 47800 });
        DiscoveryResponder ana = Responder(() => Announcement("Ana's game"));

        LanGameFinder finder = Finder(bo.Port, ana.Port);
        await UntilAsync(() => finder.Games.Count == 2);

        Assert.Equal(new[] { "Ana's game", "Bo's game" }, finder.Games.Select(x => x.Announcement.Name));
    }

    [Fact]
    public async Task Finder_ForgetsGamesThatStopAnswering()
    {
        DiscoveryResponder responder = Responder(() => Announcement());
        LanGameFinder finder = Finder(responder.Port);
        await UntilAsync(() => finder.Games.Count == 1);

        await responder.DisposeAsync();

        await UntilAsync(() => finder.Games.Count == 0);
    }

    [Fact]
    public async Task Responder_AnswersOnlySearches()
    {
        DiscoveryResponder responder = Responder(() => Announcement());
        using UdpClient client = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        IPEndPoint target = new IPEndPoint(IPAddress.Loopback, responder.Port);
        MessageSerializer serializer = DiscoveryProtocol.CreateSerializer();

        await client.SendAsync(Encoding.UTF8.GetBytes("not a message"), 13, target);
        byte[] announcement = serializer.Serialize(Announcement());
        await client.SendAsync(announcement, announcement.Length, target);
        byte[] search = serializer.Serialize(new DiscoverGames());
        await client.SendAsync(search, search.Length, target);

        UdpReceiveResult answer = await client.ReceiveAsync().WaitAsync(Inbox<object>.Timeout);
        Assert.Equal(Announcement(), serializer.Deserialize(answer.Buffer));
        await Assert.ThrowsAsync<TimeoutException>(() => client.ReceiveAsync().WaitAsync(TimeSpan.FromMilliseconds(300)));
    }

    [Fact]
    public async Task Finder_IgnoresAnswersThatAreNotGames()
    {
        using UdpClient fakeHost = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        LanGameFinder finder = Finder(((IPEndPoint)fakeHost.Client.LocalEndPoint).Port);
        MessageSerializer serializer = DiscoveryProtocol.CreateSerializer();
        UdpReceiveResult search = await fakeHost.ReceiveAsync().WaitAsync(Inbox<object>.Timeout);
        Assert.IsType<DiscoverGames>(serializer.Deserialize(search.Buffer));

        await fakeHost.SendAsync(Encoding.UTF8.GetBytes("{}"), 2, search.RemoteEndPoint);
        byte[] badPort = serializer.Serialize(Announcement() with { TcpPort = 0 });
        await fakeHost.SendAsync(badPort, badPort.Length, search.RemoteEndPoint);
        byte[] noName = serializer.Serialize(Announcement() with { Name = null });
        await fakeHost.SendAsync(noName, noName.Length, search.RemoteEndPoint);
        byte[] noId = serializer.Serialize(Announcement() with { GameId = Guid.Empty });
        await fakeHost.SendAsync(noId, noId.Length, search.RemoteEndPoint);
        byte[] good = serializer.Serialize(Announcement("Real"));
        await fakeHost.SendAsync(good, good.Length, search.RemoteEndPoint);

        await UntilAsync(() => finder.Games.Count == 1);
        await Task.Delay(100);
        Assert.Equal("Real", Assert.Single(finder.Games).Announcement.Name);
    }

    [Fact]
    public void Read_KeepsOnlyDiscoveryMessagesOfAcceptableSize()
    {
        MessageSerializer serializer = DiscoveryProtocol.CreateSerializer();
        byte[] search = serializer.Serialize(new DiscoverGames());

        Assert.IsType<DiscoverGames>(DiscoveryProtocol.Read(serializer, search, 4096));
        Assert.Null(DiscoveryProtocol.Read(serializer, search, search.Length - 1));
        Assert.Null(DiscoveryProtocol.Read(serializer, Encoding.UTF8.GetBytes("garbage"), 4096));
        Assert.Null(DiscoveryProtocol.Read(serializer, serializer.Serialize(new Ping()), 4096));
    }

    [Fact]
    public void SearchTargets_IncludeTheBroadcastAddressAndThisComputer()
    {
        List<IPEndPoint> targets = DiscoveryProtocol.GetSearchTargets(DiscoverySettings.DefaultPort);

        Assert.Contains(new IPEndPoint(IPAddress.Broadcast, 47701), targets);
        Assert.Contains(new IPEndPoint(IPAddress.Loopback, 47701), targets);
        Assert.All(targets, x => Assert.Equal(AddressFamily.InterNetwork, x.AddressFamily));
    }

    [Fact]
    public async Task StartingTwice_Throws()
    {
        DiscoveryResponder responder = Responder(() => Announcement());
        LanGameFinder finder = Finder(responder.Port);

        Assert.Throws<InvalidOperationException>(responder.Start);
        Assert.Throws<InvalidOperationException>(finder.Start);
        Assert.Throws<ArgumentNullException>(() => new DiscoveryResponder(null));
        await Task.CompletedTask;
    }

    [Fact]
    public async Task Disposing_WithoutStarting_DoesNothing()
    {
        await new DiscoveryResponder(() => Announcement()).DisposeAsync();
        await new LanGameFinder().DisposeAsync();
    }

    [Fact]
    public async Task Finder_ListsAGameAnsweringFromSeveralAddressesOnce_WithTheAddressOthersCanUse()
    {
        using UdpClient fakeHost = new UdpClient(new IPEndPoint(IPAddress.Any, 0));
        int port = ((IPEndPoint)fakeHost.Client.LocalEndPoint).Port;
        IPAddress lanAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault(x => x.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(x));
        if (lanAddress is null)
            return;
        LanGameFinder finder = Finder(port);
        MessageSerializer serializer = DiscoveryProtocol.CreateSerializer();
        UdpReceiveResult search = await fakeHost.ReceiveAsync().WaitAsync(Inbox<object>.Timeout);
        byte[] answer = serializer.Serialize(Announcement());

        using UdpClient fromLan = new UdpClient(new IPEndPoint(lanAddress, 0));
        await fromLan.SendAsync(answer, answer.Length, new IPEndPoint(lanAddress, search.RemoteEndPoint.Port));
        await UntilAsync(() => finder.Games.Count == 1);
        await fakeHost.SendAsync(answer, answer.Length, new IPEndPoint(IPAddress.Loopback, search.RemoteEndPoint.Port));
        await Task.Delay(200);

        Assert.Equal(lanAddress, Assert.Single(finder.Games).Address);
    }
}
