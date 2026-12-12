using ConsoleRoguelike.Networking.Messages;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;

namespace ConsoleRoguelike.Networking.Discovery;

/// <summary>
/// Looks for games on the local network: it broadcasts <see cref="DiscoverGames"/> every search interval and keeps the games that answer.
/// A game that stops answering leaves the list after the game lifetime. A game whose answers come from several of its host's addresses
/// (this computer's own and its address on the network, for example) is listed once, with an address other computers can use
/// when there is one. The list can be read from any thread.
/// </summary>
public class LanGameFinder : IAsyncDisposable
{
    private readonly DiscoverySettings _settings;
    private readonly List<IPEndPoint> _targets;
    private readonly MessageSerializer _serializer = DiscoveryProtocol.CreateSerializer();
    private readonly ConcurrentDictionary<Guid, DiscoveredGame> _games = new ConcurrentDictionary<Guid, DiscoveredGame>();
    private readonly CancellationTokenSource _stop = new CancellationTokenSource();
    private UdpClient _udp;
    private int _disposed;
    private Task _receiving;
    private Task _searching;

    /// <param name="targets">Where searches go. By default, every broadcast address of this computer's networks and itself
    /// (<see cref="DiscoveryProtocol.GetSearchTargets"/>).</param>
    public LanGameFinder(DiscoverySettings settings = null, List<IPEndPoint> targets = null)
    {
        _settings = settings ?? new DiscoverySettings();
        _targets = targets ?? DiscoveryProtocol.GetSearchTargets(_settings.Port);
    }

    /// <summary>
    /// The games that answered lately, by name.
    /// </summary>
    public List<DiscoveredGame> Games
    {
        get
        {
            DateTime oldest = DateTime.UtcNow - _settings.GameLifetime;
            return _games.Values.Where(x => x.SeenAt >= oldest).OrderBy(x => x.Announcement.Name, StringComparer.OrdinalIgnoreCase).ThenBy(x => x.Address.ToString()).ToList();
        }
    }

    public void Start()
    {
        if (_udp is not null)
            throw new InvalidOperationException("The finder already started");

        _udp = new UdpClient(new IPEndPoint(IPAddress.Any, 0)) { EnableBroadcast = true };
        _receiving = Task.Run(() => ReceiveAsync(_stop.Token));
        _searching = Task.Run(() => SearchAsync(_stop.Token));
    }

    private async Task SearchAsync(CancellationToken cancellationToken)
    {
        byte[] search = _serializer.Serialize(new DiscoverGames());
        while (!cancellationToken.IsCancellationRequested)
        {
            foreach (IPEndPoint target in _targets)
            {
                try
                {
                    await _udp.SendAsync(search, search.Length, target);
                }
                catch (SocketException)
                {
                    //A network that can't be reached (or broadcast on) doesn't stop the search on the others. It happens on every
                    //search, so it isn't logged.
                }
                catch (ObjectDisposedException)
                {
                    return;
                }
            }

            try
            {
                await Task.Delay(_settings.SearchInterval, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }

    private async Task ReceiveAsync(CancellationToken cancellationToken)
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
                //A search sent to a port nobody listens on comes back as an error on Windows.
                continue;
            }

            if (DiscoveryProtocol.Read(_serializer, received.Buffer, _settings.MaxDatagramSize) is GameAnnouncement announcement && IsValid(announcement))
            {
                IPAddress address = received.RemoteEndPoint.Address;
                _games.AddOrUpdate(announcement.GameId,
                                   _ => new DiscoveredGame(address, announcement, DateTime.UtcNow),
                                   (_, known) => new DiscoveredGame(IPAddress.IsLoopback(address) && !IPAddress.IsLoopback(known.Address) ? known.Address : address, announcement, DateTime.UtcNow));
            }
        }
    }

    private static bool IsValid(GameAnnouncement announcement)
    {
        return announcement.GameId != Guid.Empty && announcement.Name is not null && announcement.TcpPort is > 0 and <= 65535 && announcement.Players >= 0 && announcement.MaxPlayers >= 0;
    }

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 1)
            return;

        _stop.Cancel();
        _udp?.Dispose();
        if (_receiving is not null)
            await _receiving;
        if (_searching is not null)
            await _searching;
        _stop.Dispose();
        GC.SuppressFinalize(this);
    }
}
