namespace ConsoleRoguelike.Networking.Tests.Connections;

/// <summary>
/// What a server can limit in what its clients send: the size of each message and how many arrive a second.
/// Breaking either closes the connection as a protocol error.
/// </summary>
public class ReceiveLimitsTests : IAsyncDisposable
{
    private readonly JsonMessageSerializer _serializer = NetworkTestSetup.Serializer();
    private readonly Inbox<object> _messages = new Inbox<object>();
    private readonly Inbox<ConnectionClosure> _closures = new Inbox<ConnectionClosure>();
    private readonly InMemoryStream _rawEnd;
    private readonly InMemoryStream _connectionEnd;
    private Connection _connection;

    public ReceiveLimitsTests()
    {
        (_connectionEnd, _rawEnd) = InMemoryStream.CreatePair();
    }

    private void Start(ConnectionSettings settings)
    {
        _connection = new Connection(_connectionEnd, _serializer, settings, "test");
        _connection.MessageReceived += (sender, message) => _messages.Add(message);
        _connection.Closed += (sender, closure) => _closures.Add(closure);
        _connection.Start();
    }

    private async Task SendRawAsync(object message)
    {
        await MessageFraming.WriteFrameAsync(_rawEnd, _serializer.Serialize(message));
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
            await _connection.CloseAsync("Test over");
        _rawEnd.Dispose();
    }

    [Fact]
    public async Task MessageBeyondTheReceivedSize_IsAProtocolError_EvenUnderTheGeneralLimit()
    {
        Start(NetworkTestSetup.Connection with { MaxReceivedMessageSize = 100 });

        await SendRawAsync(new Chat("short"));
        Assert.Equal(new Chat("short"), await _messages.NextAsync());
        await SendRawAsync(new Chat(new string('x', 200)));

        Assert.Equal(CloseReason.ProtocolError, (await _closures.NextAsync()).Reason);
    }

    [Fact]
    public async Task ReceivedSizeLimit_DoesNotLimitWhatItSends()
    {
        Start(NetworkTestSetup.Connection with { MaxReceivedMessageSize = 100 });

        Assert.True(await _connection.SendAsync(new Chat(new string('x', 1000))));
    }

    [Fact]
    public async Task TooManyMessagesASecond_IsAProtocolError()
    {
        Start(NetworkTestSetup.Connection with { MaxReceivedMessagesPerSecond = 5, HeartbeatInterval = TimeSpan.FromSeconds(1) });

        try
        {
            for (int i = 0; i < 30; i++)
            {
                await SendRawAsync(new Chat($"{i}"));
            }
        }
        catch (IOException)
        {
            //The connection closed before all of them were written.
        }

        ConnectionClosure closure = await _closures.NextAsync();
        Assert.Equal(CloseReason.ProtocolError, closure.Reason);
        Assert.Equal("More than 5 messages a second", closure.Detail);
    }

    [Fact]
    public async Task ABurstOfTwiceTheRate_IsAccepted()
    {
        Start(NetworkTestSetup.Connection with { MaxReceivedMessagesPerSecond = 5, HeartbeatInterval = TimeSpan.FromSeconds(1) });

        for (int i = 0; i < 10; i++)
        {
            await SendRawAsync(new Chat($"{i}"));
        }

        for (int i = 0; i < 10; i++)
        {
            Assert.Equal(new Chat($"{i}"), await _messages.NextAsync());
        }
        Assert.True(_connection.IsOpen);
    }

    [Fact]
    public async Task WithoutLimits_ManyMessagesAreFine()
    {
        Start(NetworkTestSetup.Connection);

        for (int i = 0; i < 200; i++)
        {
            await SendRawAsync(new Chat($"{i}"));
        }

        for (int i = 0; i < 200; i++)
        {
            Assert.Equal(new Chat($"{i}"), await _messages.NextAsync());
        }
        Assert.True(_connection.IsOpen);
    }
}
