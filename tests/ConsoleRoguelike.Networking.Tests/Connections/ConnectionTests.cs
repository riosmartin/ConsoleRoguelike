using System.Buffers.Binary;

namespace ConsoleRoguelike.Networking.Tests.Connections;

/// <summary>
/// One connection, whose other end is either another <see cref="Connection"/> or a raw stream the test writes frames to.
/// </summary>
public class ConnectionTests : IAsyncDisposable
{
    private readonly JsonMessageSerializer _serializer = NetworkTestSetup.Serializer();
    private readonly Inbox<object> _messages = new Inbox<object>();
    private readonly Inbox<ConnectionClosure> _closures = new Inbox<ConnectionClosure>();
    private readonly InMemoryStream _rawEnd;
    private readonly Connection _connection;

    public ConnectionTests()
    {
        (InMemoryStream first, InMemoryStream second) = InMemoryStream.CreatePair();
        _rawEnd = second;
        _connection = Create(first, NetworkTestSetup.Connection, _messages, _closures);
    }

    private Connection Create(Stream stream, ConnectionSettings settings, Inbox<object> messages, Inbox<ConnectionClosure> closures)
    {
        Connection connection = new Connection(stream, _serializer, settings, "test");
        connection.MessageReceived += (sender, message) => messages.Add(message);
        connection.Closed += (sender, closure) => closures.Add(closure);
        return connection;
    }

    private Connection StartOtherEnd(Inbox<object> messages, Inbox<ConnectionClosure> closures)
    {
        Connection other = Create(_rawEnd, NetworkTestSetup.Connection, messages, closures);
        other.Start();
        return other;
    }

    private async Task<object> ReadRawSkippingPingsAsync()
    {
        while (true)
        {
            byte[] frame = await MessageFraming.ReadFrameAsync(_rawEnd, 1024 * 1024).WaitAsync(Inbox<object>.Timeout);
            if (frame is null)
                return null;

            object message = _serializer.Deserialize(frame);
            if (message is not Ping)
                return message;
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _connection.CloseAsync("Test over");
        _rawEnd.Dispose();
    }

    [Fact]
    public async Task Messages_ArriveInOrderWithoutTheHeartbeat()
    {
        Connection other = StartOtherEnd(new Inbox<object>(), new Inbox<ConnectionClosure>());
        _connection.Start();

        for (int i = 0; i < 50; i++)
        {
            Assert.True(await other.SendAsync(new Chat(i.ToString())));
        }

        for (int i = 0; i < 50; i++)
        {
            Assert.Equal(new Chat(i.ToString()), await _messages.NextAsync());
        }
        await Task.Delay(200);
        Assert.False(_messages.TryNext(out _));
    }

    [Fact]
    public async Task SendsFromSeveralThreads_ArriveWholeAndInTheOrderOfEachThread()
    {
        Inbox<object> received = new Inbox<object>();
        StartOtherEnd(received, new Inbox<ConnectionClosure>());
        _connection.Start();

        await Task.WhenAll(Enumerable.Range(0, 4).Select(thread => Task.Run(async () =>
        {
            for (int i = 0; i < 25; i++)
            {
                await _connection.SendAsync(new Chat($"{thread}:{i}:{new string('x', 500)}"));
            }
        })));

        List<string> texts = new List<string>();
        for (int i = 0; i < 100; i++)
        {
            texts.Add(((Chat)await received.NextAsync()).Text);
        }
        Assert.Equal(100, texts.Distinct().Count());
        for (int thread = 0; thread < 4; thread++)
        {
            Assert.Equal(Enumerable.Range(0, 25), texts.Where(x => x.StartsWith($"{thread}:")).Select(x => int.Parse(x.Split(':')[1])));
        }
    }

    [Fact]
    public async Task Heartbeat_KeepsAQuietConnectionOpenBeyondTheTimeout()
    {
        ConnectionSettings settings = NetworkTestSetup.Connection with { Timeout = TimeSpan.FromMilliseconds(300) };
        (InMemoryStream first, InMemoryStream second) = InMemoryStream.CreatePair();
        Connection one = Create(first, settings, new Inbox<object>(), new Inbox<ConnectionClosure>());
        Connection two = Create(second, settings, new Inbox<object>(), new Inbox<ConnectionClosure>());
        one.Start();
        two.Start();

        await Task.Delay(1000);

        Assert.True(one.IsOpen);
        Assert.True(two.IsOpen);
        await one.CloseAsync("Done");
    }

    [Fact]
    public async Task Ping_IsAnsweredWithPong()
    {
        _connection.Start();

        await MessageFraming.WriteFrameAsync(_rawEnd, _serializer.Serialize(new Ping()));

        Assert.IsType<Pong>(await ReadRawSkippingPingsAsync());
        Assert.Equal(0, _messages.Count);
    }

    [Fact]
    public async Task OtherSideSilent_TimesOut()
    {
        (InMemoryStream first, InMemoryStream second) = InMemoryStream.CreatePair();
        Inbox<ConnectionClosure> closures = new Inbox<ConnectionClosure>();
        Connection connection = Create(first, NetworkTestSetup.Connection with { Timeout = TimeSpan.FromMilliseconds(300) }, new Inbox<object>(), closures);

        connection.Start();

        Assert.Equal(CloseReason.TimedOut, (await closures.NextAsync()).Reason);
        Assert.False(connection.IsOpen);
        second.Dispose();
    }

    [Fact]
    public async Task CloseAsync_TellsTheOtherSideWhy()
    {
        Inbox<ConnectionClosure> otherClosures = new Inbox<ConnectionClosure>();
        StartOtherEnd(new Inbox<object>(), otherClosures);
        _connection.Start();

        await _connection.CloseAsync("Leaving");

        Assert.Equal(new ConnectionClosure(CloseReason.ClosedLocally, "Leaving"), await _closures.NextAsync());
        Assert.Equal(new ConnectionClosure(CloseReason.ClosedByPeer, "Leaving"), await otherClosures.NextAsync());
        Assert.Equal(CloseReason.ClosedLocally, (await _connection.Completion).Reason);
    }

    [Fact]
    public async Task OtherSideEndingTheStream_IsALostConnection()
    {
        _connection.Start();

        _rawEnd.Dispose();

        Assert.Equal(CloseReason.ConnectionLost, (await _closures.NextAsync()).Reason);
    }

    [Fact]
    public async Task FrameBeyondTheLimit_IsAProtocolErrorAndClosesTheConnection()
    {
        _connection.Start();
        byte[] header = new byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(header, NetworkTestSetup.Connection.MaxMessageSize + 1);

        await _rawEnd.WriteAsync(header);

        Assert.Equal(CloseReason.ProtocolError, (await _closures.NextAsync()).Reason);
        Assert.Null(await ReadRawSkippingPingsAsync());
    }

    [Fact]
    public async Task MalformedMessage_IsAProtocolError()
    {
        _connection.Start();

        await MessageFraming.WriteFrameAsync(_rawEnd, new byte[] { 1, 2, 3 });

        Assert.Equal(CloseReason.ProtocolError, (await _closures.NextAsync()).Reason);
    }

    [Fact]
    public async Task SendingAMessageBeyondTheLimit_Throws()
    {
        _connection.Start();

        await Assert.ThrowsAsync<ArgumentException>(() => _connection.SendAsync(new Chat(new string('x', NetworkTestSetup.Connection.MaxMessageSize))));
        Assert.True(_connection.IsOpen);
    }

    [Fact]
    public async Task AfterClosing_SendsFailAndItClosesOnlyOnce()
    {
        _connection.Start();
        await _connection.CloseAsync("First");

        await _connection.CloseAsync("Second");
        _rawEnd.Dispose();

        Assert.False(await _connection.SendAsync(new Chat("Late")));
        Assert.Equal("First", (await _closures.NextAsync()).Detail);
        await Task.Delay(100);
        Assert.Equal(1, _closures.Count);
    }

    [Fact]
    public void Start_Twice_Throws()
    {
        _connection.Start();

        Assert.Throws<InvalidOperationException>(() => _connection.Start());
    }

    [Fact]
    public async Task AFailingMessageHandler_DoesNotCloseTheConnection()
    {
        bool failed = false;
        _connection.MessageReceived += (sender, message) =>
        {
            if (!failed)
            {
                failed = true;
                throw new InvalidOperationException("Handler bug");
            }
        };
        Connection other = StartOtherEnd(new Inbox<object>(), new Inbox<ConnectionClosure>());
        _connection.Start();

        await other.SendAsync(new Chat("First"));
        await other.SendAsync(new Chat("Second"));

        Assert.Equal(new Chat("First"), await _messages.NextAsync());
        Assert.Equal(new Chat("Second"), await _messages.NextAsync());
        Assert.True(_connection.IsOpen);
    }
}
