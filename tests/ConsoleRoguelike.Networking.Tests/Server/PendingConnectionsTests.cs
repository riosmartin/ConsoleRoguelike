namespace ConsoleRoguelike.Networking.Tests.Server;

/// <summary>
/// The limits on clients that haven't joined yet (saying hello, or waiting for approval): in total and from one address.
/// Every in-memory client comes from the same address.
/// </summary>
public class PendingConnectionsTests : IAsyncDisposable
{
    private readonly InMemoryTransport _transport = new InMemoryTransport();
    private readonly ManualApprover _approver = new ManualApprover();
    private readonly List<NetworkClient> _clients = new List<NetworkClient>();
    private NetworkServer _server;

    private void Start(int total, int perAddress)
    {
        _server = new NetworkServer(_transport, NetworkTestSetup.Serializer(), NetworkTestSetup.Server with { MaxPendingConnections = total, MaxPendingConnectionsPerAddress = perAddress }, _approver);
        _server.Start();
    }

    public async ValueTask DisposeAsync()
    {
        foreach (NetworkClient client in _clients)
        {
            await client.DisposeAsync();
        }
        if (_server is not null)
            await _server.DisposeAsync();
    }

    //Joining as soon as a place is free: a client hears Welcome just before the server frees its place.
    private async Task<(Task<JoinResult> Join, PendingJoin Request)> JoinWhenThereIsRoomAsync(string name, Func<ValueTask> afterFirstRefusal = null)
    {
        DateTime limit = DateTime.UtcNow + Inbox<object>.Timeout;
        // An attempt refused before approval produces no request. Keep the same read for the next attempt.
        Task<PendingJoin> request = _approver.NextRequestAsync();
        while (true)
        {
            Task<JoinResult> join = Join(name);
            if (await Task.WhenAny(request, join) == request)
                return (join, await request);
            Assert.False((await join).Joined);
            Assert.True(DateTime.UtcNow < limit, "No place was freed");
            if (afterFirstRefusal is not null)
            {
                await afterFirstRefusal();
                afterFirstRefusal = null;
            }
            await Task.Delay(20);
        }
    }

    private Task<JoinResult> Join(string name)
    {
        NetworkClient client = new NetworkClient(_transport, NetworkTestSetup.Serializer(), NetworkTestSetup.Connection);
        _clients.Add(client);
        return client.JoinAsync(NetworkTestSetup.Hello(name));
    }

    [Theory]
    [InlineData(2, 10)]
    [InlineData(10, 2)]
    public async Task BeyondTheLimit_NewConnectionsAreClosed_UntilOneOfThePendingJoins(int total, int perAddress)
    {
        Start(total, perAddress);
        Task<JoinResult> ana = Join("Ana");
        Task<JoinResult> bo = Join("Bo");
        List<PendingJoin> requests = new List<PendingJoin> { await _approver.NextRequestAsync(), await _approver.NextRequestAsync() };
        PendingJoin anaRequest = requests.Single(x => x.Request.PlayerName == "Ana");

        JoinResult cy = await Join("Cy").WaitAsync(Inbox<object>.Timeout);

        Assert.False(cy.Joined);
        Assert.Null(cy.RejectionReason);

        anaRequest.Decision.SetResult(JoinDecision.Accept(1));
        Assert.True((await ana.WaitAsync(Inbox<object>.Timeout)).Joined);
        (Task<JoinResult> dan, PendingJoin danRequest) = await JoinWhenThereIsRoomAsync("Dan");
        Assert.Equal("Dan", danRequest.Request.PlayerName);
        danRequest.Decision.SetResult(JoinDecision.Accept(4));
        Assert.True((await dan.WaitAsync(Inbox<object>.Timeout)).Joined);
        Assert.False(bo.IsCompleted);
    }

    [Fact]
    public async Task ClientsThatLeaveWhilePending_FreeTheirPlace()
    {
        Start(10, 1);
        await using NetworkClient first = new NetworkClient(_transport, NetworkTestSetup.Serializer(), NetworkTestSetup.Connection);
        Task<JoinResult> ana = first.JoinAsync(NetworkTestSetup.Hello("Ana"));
        await _approver.NextRequestAsync();

        // Force one refusal while Ana still holds the slot, then retry as she disconnects.
        (Task<JoinResult> join, PendingJoin bo) = await JoinWhenThereIsRoomAsync("Bo", first.DisposeAsync);

        Assert.Equal("Bo", bo.Request.PlayerName);
        Assert.False((await ana.WaitAsync(Inbox<object>.Timeout)).Joined);
        bo.Decision.SetResult(JoinDecision.Accept(2));
        Assert.True((await join.WaitAsync(Inbox<object>.Timeout)).Joined);
    }
}
