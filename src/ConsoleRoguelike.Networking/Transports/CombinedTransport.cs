namespace ConsoleRoguelike.Networking.Transports;

/// <summary>
/// Listens on several transports at once (the host's game: TCP for the other players and in memory for its own client),
/// and connects through the first one.
/// </summary>
public class CombinedTransport : Transport
{
    private readonly List<Transport> _transports;

    public CombinedTransport(params Transport[] transports)
    {
        if (transports is null || transports.Length == 0)
            throw new ArgumentException("A combined transport needs at least one transport", nameof(transports));

        _transports = transports.ToList();
    }

    public TransportListener Listen()
    {
        return new CombinedTransportListener(_transports.Select(x => x.Listen()).ToList());
    }

    public Task<Stream> ConnectAsync(CancellationToken cancellationToken = default)
    {
        return _transports[0].ConnectAsync(cancellationToken);
    }
}
