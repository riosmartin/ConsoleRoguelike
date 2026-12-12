namespace ConsoleRoguelike.Networking.Tests.Transports;

/// <summary>
/// Real TCP connections on the loopback address, on a free port.
/// </summary>
public class TcpTransportTests
{
    [Fact]
    public async Task ListeningOnPortZero_UsesAFreePortThatClientsCanConnectTo()
    {
        using TcpTransportListener listener = (TcpTransportListener)new TcpTransport("127.0.0.1", 0).Listen();
        Assert.True(listener.Port > 0);

        using Stream client = await new TcpTransport("127.0.0.1", listener.Port).ConnectAsync();
        TransportConnection server = await listener.AcceptAsync().WaitAsync(Inbox<object>.Timeout);
        await MessageFraming.WriteFrameAsync(client, new byte[] { 1, 2 });
        await MessageFraming.WriteFrameAsync(server.Stream, new byte[] { 3 });

        Assert.Equal(new byte[] { 1, 2 }, await MessageFraming.ReadFrameAsync(server.Stream, 100).WaitAsync(Inbox<object>.Timeout));
        Assert.Equal(new byte[] { 3 }, await MessageFraming.ReadFrameAsync(client, 100).WaitAsync(Inbox<object>.Timeout));
        Assert.Equal("127.0.0.1", server.RemoteAddress);
        server.Stream.Dispose();
    }

    [Fact]
    public async Task ClosingOneEnd_EndsTheStreamOfTheOther()
    {
        using TcpTransportListener listener = (TcpTransportListener)new TcpTransport("127.0.0.1", 0).Listen();
        Stream client = await new TcpTransport("127.0.0.1", listener.Port).ConnectAsync();
        TransportConnection server = await listener.AcceptAsync();

        client.Dispose();

        Assert.Null(await MessageFraming.ReadFrameAsync(server.Stream, 100).WaitAsync(Inbox<object>.Timeout));
        server.Stream.Dispose();
    }
}
