namespace ConsoleRoguelike.Networking.Transports;

/// <summary>
/// Connections within the same process, with no network: for the host's own client, single player and the tests.
/// The server and the clients share the same instance.
/// </summary>
public class InMemoryTransport : Transport
{
    public const string RemoteAddress = "in-memory";

    private readonly object _lock = new object();
    private InMemoryTransportListener _listener;

    public TransportListener Listen()
    {
        lock (_lock)
        {
            if (_listener is not null)
                throw new InvalidOperationException("The in-memory transport is already listening");

            _listener = new InMemoryTransportListener(OnListenerDisposed);
            return _listener;
        }
    }

    public Task<Stream> ConnectAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_lock)
        {
            if (_listener is null)
                throw new IOException("Nobody is listening on the in-memory transport");

            (InMemoryStream client, InMemoryStream server) = InMemoryStream.CreatePair();
            _listener.Enqueue(new TransportConnection(server, RemoteAddress));
            return Task.FromResult<Stream>(client);
        }
    }

    private void OnListenerDisposed(InMemoryTransportListener listener)
    {
        lock (_lock)
        {
            if (_listener == listener)
                _listener = null;
        }
    }
}
