using System.Threading.Channels;

namespace ConsoleRoguelike.Networking.Transports;

public class InMemoryTransportListener : TransportListener
{
    private readonly Channel<TransportConnection> _pendingConnections = Channel.CreateUnbounded<TransportConnection>();
    private readonly Action<InMemoryTransportListener> _onDisposed;

    public InMemoryTransportListener(Action<InMemoryTransportListener> onDisposed)
    {
        _onDisposed = onDisposed;
    }

    public void Enqueue(TransportConnection connection)
    {
        if (!_pendingConnections.Writer.TryWrite(connection))
            throw new IOException("The in-memory listener is closed");
    }

    public async Task<TransportConnection> AcceptAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _pendingConnections.Reader.ReadAsync(cancellationToken);
        }
        catch (ChannelClosedException exception)
        {
            throw new ObjectDisposedException(nameof(InMemoryTransportListener), exception);
        }
    }

    public void Dispose()
    {
        if (_pendingConnections.Writer.TryComplete())
            _onDisposed?.Invoke(this);
    }
}
