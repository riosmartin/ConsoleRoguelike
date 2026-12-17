namespace ConsoleRoguelike.Networking.Tests.Connections;

/// <summary>
/// What a connection sends waits in an ordered, limited queue, so who sends doesn't wait for the other side to read.
/// </summary>
public class OutgoingQueueTests
{
    private readonly JsonMessageSerializer _serializer = NetworkTestSetup.Serializer();

    private Connection Create(Stream stream, ConnectionSettings settings = null)
    {
        return new Connection(stream, _serializer, settings ?? NetworkTestSetup.Connection, "test");
    }

    [Fact]
    public async Task Send_WritesInOrder_MixedWithSendAsync()
    {
        (InMemoryStream first, InMemoryStream second) = InMemoryStream.CreatePair();
        await using Connection connection = Create(first);

        Assert.True(connection.Send(new Chat("1")));
        Task<bool> sent = connection.SendAsync(new Chat("2"));
        Assert.True(connection.Send(new Chat("3")));

        foreach (string text in new[] { "1", "2", "3" })
        {
            byte[] frame = await MessageFraming.ReadFrameAsync(second, 1024 * 1024).WaitAsync(Inbox<object>.Timeout);
            Assert.Equal(new Chat(text), _serializer.Deserialize(frame));
        }
        Assert.True(await sent);
    }

    [Fact]
    public async Task Send_DoesNotWaitForWhoDoesNotRead_AndAFullQueueClosesTheConnection()
    {
        await using Connection connection = Create(new StalledStream(), NetworkTestSetup.Connection with { MaxOutgoingQueueSize = 1000 });
        Inbox<ConnectionClosure> closures = new Inbox<ConnectionClosure>();
        connection.Closed += (sender, closure) => closures.Add(closure);
        Task<bool> waiting = connection.SendAsync(new Chat("First"));

        int queued = 0;
        while (queued < 1000 && connection.Send(new Chat(new string('x', 100))))
        {
            queued++;
        }

        Assert.InRange(queued, 1, 10);
        Assert.False(connection.IsOpen);
        Assert.Equal(CloseReason.ConnectionLost, (await closures.NextAsync()).Reason);
        Assert.False(await waiting.WaitAsync(Inbox<object>.Timeout));
    }

    [Fact]
    public async Task AMessageBiggerThanTheQueue_StillFitsInAnEmptyOne()
    {
        (InMemoryStream first, _) = InMemoryStream.CreatePair();
        await using Connection connection = Create(first, NetworkTestSetup.Connection with { MaxOutgoingQueueSize = 100 });

        Assert.True(await connection.SendAsync(new Chat(new string('x', 500))));
    }

    [Fact]
    public async Task WhoDoesNotRead_StillTimesOut()
    {
        Inbox<ConnectionClosure> closures = new Inbox<ConnectionClosure>();
        await using Connection connection = Create(new StalledStream(), NetworkTestSetup.Connection with { Timeout = TimeSpan.FromMilliseconds(300) });
        connection.Closed += (sender, closure) => closures.Add(closure);

        connection.Start();

        Assert.Equal(CloseReason.TimedOut, (await closures.NextAsync()).Reason);
    }
}
