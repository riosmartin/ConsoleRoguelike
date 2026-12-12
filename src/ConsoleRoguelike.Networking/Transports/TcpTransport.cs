using System.Net;
using System.Net.Sockets;

namespace ConsoleRoguelike.Networking.Transports;

/// <summary>
/// Connections over TCP. The server listens on the address and port; clients connect to them.
/// With port 0 the server listens on a free port, which <see cref="TcpTransportListener.Port"/> tells.
/// </summary>
public class TcpTransport : Transport
{
    public string Host { get; }
    public int Port { get; }

    public TcpTransport(string host, int port)
    {
        Host = host ?? throw new ArgumentNullException(nameof(host));
        Port = port;
    }

    public TransportListener Listen()
    {
        return new TcpTransportListener(IPAddress.Parse(Host), Port);
    }

    public async Task<Stream> ConnectAsync(CancellationToken cancellationToken = default)
    {
        TcpClient client = new TcpClient { NoDelay = true };
        try
        {
            await client.ConnectAsync(Host, Port, cancellationToken);
            return client.GetStream();
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }
}
