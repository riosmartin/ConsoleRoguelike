namespace ConsoleRoguelike.Networking.Transports;

/// <summary>
/// Accepts the connections of the clients, until it is disposed.
/// </summary>
public interface TransportListener : IDisposable
{
    Task<TransportConnection> AcceptAsync(CancellationToken cancellationToken = default);
}
