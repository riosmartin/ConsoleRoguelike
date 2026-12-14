namespace ConsoleRoguelike.Networking.Tests.Server;

/// <summary>
/// A server and its clients over the in-memory transport (and a few over TCP and over a slow, splitting transport):
/// the handshake, the approval, messages after joining, and leaving.
/// </summary>
public class NetworkServerTests : IAsyncDisposable
{
    private readonly InMemoryTransport _transport = new InMemoryTransport();
    private readonly NetworkServer _server;
    private readonly ManualApprover _approver = new ManualApprover();
    private readonly Inbox<NetworkPeer> _joined = new Inbox<NetworkPeer>();
    private readonly Inbox<(NetworkPeer Peer, object Message)> _received = new Inbox<(NetworkPeer, object)>();
    private readonly Inbox<(NetworkPeer Peer, ConnectionClosure Closure)> _left = new Inbox<(NetworkPeer, ConnectionClosure)>();
    private readonly List<NetworkClient> _clients = new List<NetworkClient>();

    public NetworkServerTests()
    {
        _server = new NetworkServer(_transport, NetworkTestSetup.Serializer(), NetworkTestSetup.Server, _approver);
        _server.PeerJoined += _joined.Add;
        _server.MessageReceived += (peer, message) => _received.Add((peer, message));
        _server.PeerLeft += (peer, closure) => _left.Add((peer, closure));
    }

    public async ValueTask DisposeAsync()
    {
        foreach (NetworkClient client in _clients)
        {
            await client.DisposeAsync();
        }
        await _server.DisposeAsync();
    }

    private NetworkClient CreateClient(Transport transport = null)
    {
        NetworkClient client = new NetworkClient(transport ?? _transport, NetworkTestSetup.Serializer(), NetworkTestSetup.Connection);
        _clients.Add(client);
        return client;
    }

    private async Task<JoinResult> JoinApprovedAsync(NetworkClient client, string name, int playerId)
    {
        Task<JoinResult> join = client.JoinAsync(NetworkTestSetup.Hello(name));
        (await _approver.NextRequestAsync()).Decision.SetResult(JoinDecision.Accept(playerId));
        return await join.WaitAsync(Inbox<object>.Timeout);
    }

    private static async Task<object> ReadRawSkippingPingsAsync(Stream raw, JsonMessageSerializer serializer)
    {
        while (true)
        {
            byte[] frame = await MessageFraming.ReadFrameAsync(raw, 1024).WaitAsync(Inbox<object>.Timeout);
            if (frame is null)
                return null;

            object message = serializer.Deserialize(frame);
            if (message is not Ping)
                return message;
        }
    }

    [Fact]
    public async Task Join_Approved_TheClientIsWelcomedAsThePlayerTheApproverChose()
    {
        _server.Start();
        NetworkClient client = CreateClient();
        Inbox<bool> awaiting = new Inbox<bool>();
        client.AwaitingApproval += () => awaiting.Add(true);

        Task<JoinResult> join = client.JoinAsync(NetworkTestSetup.Hello("Ana"));
        PendingJoin request = await _approver.NextRequestAsync();
        Assert.True(await awaiting.NextAsync());
        Assert.False(join.IsCompleted);
        request.Decision.SetResult(JoinDecision.Accept(7));
        JoinResult result = await join.WaitAsync(Inbox<object>.Timeout);

        Assert.Equal(new JoinRequest("Ana", InMemoryTransport.RemoteAddress), request.Request);
        Assert.Equal(new JoinResult(true, 7, null, null), result);
        Assert.Equal(7, client.PlayerId);
        NetworkPeer peer = await _joined.NextAsync();
        Assert.Equal(7, peer.PlayerId);
        Assert.Equal("Ana", peer.PlayerName);
        Assert.Same(peer, Assert.Single(_server.Peers));
    }

    [Theory]
    [InlineData(NetworkTestSetup.ProtocolVersion + 1, NetworkTestSetup.BuildFingerprint, "Ana", RejectionReason.DifferentProtocol)]
    [InlineData(NetworkTestSetup.ProtocolVersion, "build-2", "Ana", RejectionReason.DifferentBuild)]
    [InlineData(NetworkTestSetup.ProtocolVersion, NetworkTestSetup.BuildFingerprint, "", RejectionReason.InvalidName)]
    [InlineData(NetworkTestSetup.ProtocolVersion, NetworkTestSetup.BuildFingerprint, "   ", RejectionReason.InvalidName)]
    [InlineData(NetworkTestSetup.ProtocolVersion, NetworkTestSetup.BuildFingerprint, "A name much too long for anyone", RejectionReason.InvalidName)]
    [InlineData(NetworkTestSetup.ProtocolVersion, NetworkTestSetup.BuildFingerprint, "Bad\nName", RejectionReason.InvalidName)]
    public async Task Join_WithAnotherProtocolOrBuildOrAnInvalidName_IsRejectedWithoutAskingTheApprover(int protocol, string build, string name, RejectionReason reason)
    {
        _server.Start();
        NetworkClient client = CreateClient();

        JoinResult result = await client.JoinAsync(new Hello(protocol, build, name)).WaitAsync(Inbox<object>.Timeout);

        Assert.Equal(new JoinResult(false, 0, reason, null), result);
        Assert.Equal(0, _approver.RequestCount);
        await Task.Delay(100);
        Assert.False(client.IsConnected);
        Assert.Empty(_server.Peers);
    }

    [Fact]
    public async Task Join_RejectedByTheApprover_TellsTheClientWhy()
    {
        _server.Start();
        NetworkClient client = CreateClient();

        Task<JoinResult> join = client.JoinAsync(NetworkTestSetup.Hello());
        (await _approver.NextRequestAsync()).Decision.SetResult(JoinDecision.Reject(RejectionReason.Banned));

        Assert.Equal(RejectionReason.Banned, (await join.WaitAsync(Inbox<object>.Timeout)).RejectionReason);
        Assert.Equal(0, _joined.Count);
    }

    [Fact]
    public async Task ClientLeavingWhileWaitingForApproval_CancelsTheRequest()
    {
        _server.Start();
        NetworkClient client = CreateClient();
        _ = client.JoinAsync(NetworkTestSetup.Hello());
        PendingJoin request = await _approver.NextRequestAsync();

        await client.DisconnectAsync("Changed my mind");

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => request.Decision.Task.WaitAsync(Inbox<object>.Timeout));
        Assert.Equal(0, _joined.Count);
        Assert.Equal(0, _left.Count);
    }

    [Fact]
    public async Task AfterJoining_MessagesTravelBothWays()
    {
        _server.Start();
        NetworkClient client = CreateClient();
        Inbox<object> clientMessages = new Inbox<object>();
        client.MessageReceived += clientMessages.Add;
        await JoinApprovedAsync(client, "Ana", 1);
        NetworkPeer peer = await _joined.NextAsync();

        await client.SendAsync(new Chat("Hello server"));
        await peer.SendAsync(new Chat("Hello client"));

        (NetworkPeer from, object message) = await _received.NextAsync();
        Assert.Same(peer, from);
        Assert.Equal(new Chat("Hello server"), message);
        Assert.Equal(new Chat("Hello client"), await clientMessages.NextAsync());
    }

    [Fact]
    public async Task MessagesSentWhenThePeerJoins_ArriveAfterTheWelcome()
    {
        _server.PeerJoined += peer => peer.SendAsync(new Chat($"Welcome, {peer.PlayerName}")).Wait();
        _server.Start();
        NetworkClient client = CreateClient();
        Inbox<object> clientMessages = new Inbox<object>();
        client.MessageReceived += clientMessages.Add;

        await JoinApprovedAsync(client, "Ana", 1);

        Assert.Equal(new Chat("Welcome, Ana"), await clientMessages.NextAsync());
    }

    [Fact]
    public async Task MessagesSentRightAfterJoining_AreReportedAfterThePeerJoined()
    {
        List<string> order = new List<string>();
        _server.PeerJoined += peer => { lock (order) order.Add("joined"); };
        _server.MessageReceived += (peer, message) => { lock (order) order.Add(((Chat)message).Text); };
        _server.Start();
        NetworkClient client = CreateClient();

        await JoinApprovedAsync(client, "Ana", 1);
        for (int i = 0; i < 5; i++)
        {
            await client.SendAsync(new Chat(i.ToString()));
        }

        for (int i = 0; i < 5; i++)
        {
            await _received.NextAsync();
        }
        lock (order)
        {
            Assert.Equal(new[] { "joined", "0", "1", "2", "3", "4" }, order);
        }
    }

    [Fact]
    public async Task ClientDisconnecting_TheServerSeesThePeerLeaveWithTheReason()
    {
        _server.Start();
        NetworkClient client = CreateClient();
        await JoinApprovedAsync(client, "Ana", 1);
        NetworkPeer peer = await _joined.NextAsync();

        await client.DisconnectAsync("Bye");

        (NetworkPeer leaving, ConnectionClosure closure) = await _left.NextAsync();
        Assert.Same(peer, leaving);
        Assert.Equal(new ConnectionClosure(CloseReason.ClosedByPeer, "Bye"), closure);
        Assert.Empty(_server.Peers);
    }

    [Fact]
    public async Task ServerStopping_DisconnectsEveryClientWithTheReason()
    {
        _server.Start();
        NetworkClient client = CreateClient();
        Inbox<ConnectionClosure> disconnected = new Inbox<ConnectionClosure>();
        client.Disconnected += disconnected.Add;
        await JoinApprovedAsync(client, "Ana", 1);

        await _server.StopAsync("The host left");

        Assert.Equal(new ConnectionClosure(CloseReason.ClosedByPeer, "The host left"), await disconnected.NextAsync());
        Assert.False(client.IsConnected);
    }

    [Fact]
    public async Task SeveralClients_JoinAsTheirOwnPlayers()
    {
        _server.Start();
        NetworkClient ana = CreateClient();
        NetworkClient bo = CreateClient();

        Assert.Equal(1, (await JoinApprovedAsync(ana, "Ana", 1)).PlayerId);
        Assert.Equal(2, (await JoinApprovedAsync(bo, "Bo", 2)).PlayerId);
        await bo.SendAsync(new Chat("From Bo"));

        (NetworkPeer from, _) = await _received.NextAsync();
        Assert.Equal("Bo", from.PlayerName);
        Assert.Equal(new[] { 1, 2 }, _server.Peers.Select(x => x.PlayerId).OrderBy(x => x));
    }

    [Fact]
    public async Task ApproverGivingAPlayerIdInUse_RejectsTheSecondClient()
    {
        _server.Start();
        await JoinApprovedAsync(CreateClient(), "Ana", 1);

        JoinResult second = await JoinApprovedAsync(CreateClient(), "Bo", 1);

        Assert.Equal(RejectionReason.NameInUse, second.RejectionReason);
        Assert.Single(_server.Peers);
    }

    [Fact]
    public async Task ClientThatNeverSaysHello_IsDisconnectedAfterTheHandshakeTimeout()
    {
        _server.Start();
        Stream raw = await _transport.ConnectAsync();

        object message = await ReadRawSkippingPingsAsync(raw, NetworkTestSetup.Serializer());

        Assert.IsType<Disconnect>(message);
        raw.Dispose();
    }

    [Fact]
    public async Task ClientWhoseFirstMessageIsNotHello_IsDisconnected()
    {
        _server.Start();
        Stream raw = await _transport.ConnectAsync();
        JsonMessageSerializer serializer = NetworkTestSetup.Serializer();

        await MessageFraming.WriteFrameAsync(raw, serializer.Serialize(new Chat("Let me in")));

        Assert.Contains("Expected Hello", Assert.IsType<Disconnect>(await ReadRawSkippingPingsAsync(raw, serializer)).Reason);
        raw.Dispose();
    }

    [Fact]
    public async Task Join_WithNobodyListening_FailsWithALostConnection()
    {
        JoinResult result = await CreateClient(new InMemoryTransport()).JoinAsync(NetworkTestSetup.Hello());

        Assert.False(result.Joined);
        Assert.Equal(CloseReason.ConnectionLost, result.Closure.Reason);
    }

    [Fact]
    public async Task OverTcp_ClientsJoinAndExchangeMessages()
    {
        await using NetworkServer server = new NetworkServer(new TcpTransport("127.0.0.1", 0), NetworkTestSetup.Serializer(), NetworkTestSetup.Server, new AcceptEveryoneApprover());
        Inbox<(NetworkPeer Peer, object Message)> received = new Inbox<(NetworkPeer, object)>();
        server.MessageReceived += (peer, message) => received.Add((peer, message));
        TcpTransportListener listener = (TcpTransportListener)server.Start();
        NetworkClient client = CreateClient(new TcpTransport("127.0.0.1", listener.Port));

        JoinResult result = await client.JoinAsync(NetworkTestSetup.Hello()).WaitAsync(Inbox<object>.Timeout);
        await client.SendAsync(new Chat("Over TCP"));

        Assert.Equal(1, result.PlayerId);
        (NetworkPeer peer, object message) = await received.NextAsync();
        Assert.Equal(new Chat("Over TCP"), message);
        Assert.Equal("127.0.0.1", peer.RemoteAddress);
    }

    [Fact]
    public async Task OverASlowSplittingTransport_EveryMessageArrivesWholeAndInOrder()
    {
        SplittingTransport transport = new SplittingTransport(new InMemoryTransport());
        await using NetworkServer server = new NetworkServer(transport, NetworkTestSetup.Serializer(), NetworkTestSetup.Server, new AcceptEveryoneApprover());
        Inbox<(NetworkPeer Peer, object Message)> received = new Inbox<(NetworkPeer, object)>();
        server.MessageReceived += (peer, message) => received.Add((peer, message));
        server.Start();
        NetworkClient client = CreateClient(transport);

        JoinResult joined = await client.JoinAsync(NetworkTestSetup.Hello()).WaitAsync(Inbox<object>.Timeout);
        Assert.True(joined.Joined, joined.Closure?.Detail);
        for (int i = 0; i < 30; i++)
        {
            Assert.True(await client.SendAsync(new Chat($"Message {i} {new string('-', i * 7)}")), $"Message {i} could not be sent");
        }

        for (int i = 0; i < 30; i++)
        {
            Assert.Equal(new Chat($"Message {i} {new string('-', i * 7)}"), (await received.NextAsync()).Message);
        }
    }

    [Fact]
    public void StartingTwice_Throws()
    {
        _server.Start();

        Assert.Throws<InvalidOperationException>(() => _server.Start());
    }
}
