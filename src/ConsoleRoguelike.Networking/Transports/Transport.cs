namespace ConsoleRoguelike.Networking.Transports;

/// <summary>
/// How bytes travel between the server and its clients (TCP, in memory...). Each connection is a duplex stream of bytes,
/// in order and without losses; messages are framed on top of it (<see cref="Framing.MessageFraming"/>).
/// </summary>
public interface Transport
{
    /// <summary>
    /// Starts accepting connections, on the server side.
    /// </summary>
    TransportListener Listen();

    /// <summary>
    /// Connects to the server, on the client side.
    /// </summary>
    Task<Stream> ConnectAsync(CancellationToken cancellationToken = default);
}
