using System.Net;
using System.Net.Sockets;

namespace ConsoleRoguelike.Networking.Transports;

public class TcpTransportListener : TransportListener
{
    private readonly TcpListener _listener;

    /// <summary>
    /// The port it listens on, also when it was given port 0.
    /// </summary>
    public int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;

    public TcpTransportListener(IPAddress address, int port)
    {
        _listener = new TcpListener(address, port);
        _listener.Start();
    }

    public async Task<TransportConnection> AcceptAsync(CancellationToken cancellationToken = default)
    {
        TcpClient client = await _listener.AcceptTcpClientAsync(cancellationToken);
        client.NoDelay = true;
        return new TransportConnection(client.GetStream(), ((IPEndPoint)client.Client.RemoteEndPoint).Address.ToString());
    }

    public void Dispose()
    {
        _listener.Stop();
    }
}
