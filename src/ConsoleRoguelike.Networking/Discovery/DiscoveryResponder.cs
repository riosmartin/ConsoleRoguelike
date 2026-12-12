using ConsoleRoguelike.Networking.Messages;
using ConsoleRoguelike.Shared.Logging;
using System.Net;
using System.Net.Sockets;

namespace ConsoleRoguelike.Networking.Discovery;

/// <summary>
/// A host's side of discovery: it listens on the UDP port and answers every <see cref="DiscoverGames"/> with the announcement of the game
/// as it is at that moment. Several hosts on one computer can listen on the same port.
/// </summary>
public class DiscoveryResponder : IAsyncDisposable
{
    private readonly Func<GameAnnouncement> _announce;
    private readonly DiscoverySettings _settings;
    private readonly Logger _logger;
    private readonly MessageSerializer _serializer = DiscoveryProtocol.CreateSerializer();
    private readonly CancellationTokenSource _stop = new CancellationTokenSource();
    private UdpClient _udp;
    private int _disposed;
    private Task _loop;

    /// <summary>
    /// The UDP port it listens on: the settings' one, or a free one when that is 0.
    /// </summary>
    public int Port { get; private set; }

    public DiscoveryResponder(Func<GameAnnouncement> announce, DiscoverySettings settings = null, Logger logger = null)
    {
        _announce = announce ?? throw new ArgumentNullException(nameof(announce));
        _settings = settings ?? new DiscoverySettings();
        _logger = logger ?? new NullLogger();
    }

    /// <exception cref="SocketException">The port can't be listened on.</exception>
    public void Start()
    {
        if (_udp is not null)
            throw new InvalidOperationException("The responder already started");

        _udp = new UdpClient(AddressFamily.InterNetwork);
        _udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        _udp.Client.Bind(new IPEndPoint(IPAddress.Any, _settings.Port));
        Port = ((IPEndPoint)_udp.Client.LocalEndPoint).Port;
        _loop = Task.Run(() => ListenAsync(_stop.Token));
    }

    private async Task ListenAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            UdpReceiveResult received;
            try
            {
                received = await _udp.ReceiveAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (ObjectDisposedException)
            {
                return;
            }
            catch (SocketException)
            {
                //On Windows an earlier answer to a closed port is reported on the next receive; it says nothing about this one.
                continue;
            }

            if (DiscoveryProtocol.Read(_serializer, received.Buffer, _settings.MaxDatagramSize) is not DiscoverGames)
                continue;

            try
            {
                byte[] answer = _serializer.Serialize(_announce());
                await _udp.SendAsync(answer, answer.Length, received.RemoteEndPoint);
            }
            catch (Exception exception) when (exception is SocketException or ObjectDisposedException)
            {
                _logger.Info($"The answer to a search from {received.RemoteEndPoint} couldn't be sent: {exception.Message}");
            }
            catch (Exception exception)
            {
                _logger.Warning($"The game couldn't be announced: {exception.Message}");
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 1)
            return;

        _stop.Cancel();
        _udp?.Dispose();
        if (_loop is not null)
            await _loop;
        _stop.Dispose();
        GC.SuppressFinalize(this);
    }
}
