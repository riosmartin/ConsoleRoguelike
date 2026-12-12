namespace ConsoleRoguelike.Networking.Tests.Transports;

public class InMemoryTransportTests
{
    private readonly InMemoryTransport _transport = new InMemoryTransport();

    [Fact]
    public async Task Connect_WithoutAListener_Throws()
    {
        await Assert.ThrowsAsync<IOException>(() => _transport.ConnectAsync());
    }

    [Fact]
    public void Listen_Twice_Throws()
    {
        using TransportListener listener = _transport.Listen();

        Assert.Throws<InvalidOperationException>(() => _transport.Listen());
    }

    [Fact]
    public async Task ConnectedEnds_SendBytesBothWays()
    {
        using TransportListener listener = _transport.Listen();
        Stream client = await _transport.ConnectAsync();
        TransportConnection server = await listener.AcceptAsync().WaitAsync(Inbox<object>.Timeout);

        await client.WriteAsync(new byte[] { 1, 2, 3 });
        await server.Stream.WriteAsync(new byte[] { 9 });
        byte[] received = new byte[3];

        Assert.Equal(3, await server.Stream.ReadAsync(received));
        Assert.Equal(new byte[] { 1, 2, 3 }, received);
        Assert.Equal(1, await client.ReadAsync(received.AsMemory(0, 1)));
        Assert.Equal(9, received[0]);
        Assert.Equal(InMemoryTransport.RemoteAddress, server.RemoteAddress);
    }

    [Fact]
    public async Task Reading_WaitsForBytesAndTakesThemInOrderAcrossWrites()
    {
        using TransportListener listener = _transport.Listen();
        Stream client = await _transport.ConnectAsync();
        TransportConnection server = await listener.AcceptAsync();
        byte[] received = new byte[4];

        Task<int> read = server.Stream.ReadAsync(received).AsTask();
        await Task.Delay(50);
        Assert.False(read.IsCompleted);
        await client.WriteAsync(new byte[] { 1, 2 });
        await client.WriteAsync(new byte[] { 3, 4, 5 });

        //A read takes what has arrived, across writes, up to the buffer's size.
        int first = await read.WaitAsync(Inbox<object>.Timeout);
        byte[] rest = new byte[5 - first];
        Assert.Equal(rest.Length, await server.Stream.ReadAsync(rest));
        Assert.Equal(new byte[] { 1, 2, 3, 4, 5 }, received.Take(first).Concat(rest));
    }

    [Fact]
    public async Task DisposingOneEnd_EndsTheStreamOfTheOther()
    {
        using TransportListener listener = _transport.Listen();
        Stream client = await _transport.ConnectAsync();
        TransportConnection server = await listener.AcceptAsync();

        client.Dispose();

        Assert.Equal(0, await server.Stream.ReadAsync(new byte[1]).AsTask().WaitAsync(Inbox<object>.Timeout));
        await Assert.ThrowsAsync<IOException>(() => server.Stream.WriteAsync(new byte[1]).AsTask());
    }

    [Fact]
    public async Task DisposedListener_StopsAcceptingAndCanBeReplaced()
    {
        TransportListener listener = _transport.Listen();
        Task<TransportConnection> accept = listener.AcceptAsync();

        listener.Dispose();

        await Assert.ThrowsAsync<ObjectDisposedException>(() => accept.WaitAsync(Inbox<object>.Timeout));
        await Assert.ThrowsAsync<IOException>(() => _transport.ConnectAsync());
        using TransportListener another = _transport.Listen();
        Assert.NotNull(await _transport.ConnectAsync());
    }

    [Fact]
    public async Task Accept_CanBeCancelled()
    {
        using TransportListener listener = _transport.Listen();
        using CancellationTokenSource cancellation = new CancellationTokenSource();

        Task<TransportConnection> accept = listener.AcceptAsync(cancellation.Token);
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => accept);
    }
}
