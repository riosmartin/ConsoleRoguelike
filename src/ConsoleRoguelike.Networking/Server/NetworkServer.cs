using ConsoleRoguelike.Networking.Connections;
using ConsoleRoguelike.Networking.Messages;
using ConsoleRoguelike.Networking.Transports;
using ConsoleRoguelike.Shared.Logging;
using System.Collections.Concurrent;

namespace ConsoleRoguelike.Networking.Server;

/// <summary>
/// Accepts clients and lets them join:
/// <list type="number">
/// <item>The client must send <see cref="Hello"/> first, within the handshake timeout.</item>
/// <item>An invalid name is rejected at once (<see cref="Rejected"/>), as is a different protocol version or build when the version check is enabled.</item>
/// <item>Otherwise the client is told <see cref="AwaitingApproval"/>, and the <see cref="JoinApprover"/> decides.</item>
/// <item>Accepted clients get <see cref="Welcome"/> and become <see cref="NetworkPeer"/>s (<see cref="PeerJoined"/>); the others get <see cref="Rejected"/>.</item>
/// </list>
/// Connections beyond the pending limits (clients that haven't joined yet, in total and per address) are closed as soon as they arrive.
/// Events come from background tasks. A peer's messages are reported in order, and never before its <see cref="PeerJoined"/>.
/// </summary>
public class NetworkServer : IAsyncDisposable
{
    public delegate void PeerJoinedNotification(NetworkPeer peer);
    public delegate void PeerMessageNotification(NetworkPeer peer, object message);
    public delegate void PeerLeftNotification(NetworkPeer peer, ConnectionClosure closure);

    public event PeerJoinedNotification PeerJoined;
    public event PeerMessageNotification MessageReceived;
    public event PeerLeftNotification PeerLeft;

    private readonly Transport _transport;
    private readonly MessageSerializer _serializer;
    private readonly ServerSettings _settings;
    private readonly JoinApprover _approver;
    private readonly Logger _logger;
    private readonly CancellationTokenSource _cancellation = new CancellationTokenSource();
    private readonly ConcurrentDictionary<int, NetworkPeer> _peers = new ConcurrentDictionary<int, NetworkPeer>();
    private readonly ConcurrentDictionary<Connection, byte> _connections = new ConcurrentDictionary<Connection, byte>();
    private readonly Dictionary<string, int> _pendingByAddress = new Dictionary<string, int>();
    private bool _allowDifferentVersions;
    private int _pending;
    private TransportListener _listener;

    public IReadOnlyCollection<NetworkPeer> Peers => _peers.Values.ToList();

    /// <summary>
    /// Whether to allow different protocol versions and builds when checking a new client's hello.
    /// </summary>
    public bool AllowDifferentVersions
    {
        get => Volatile.Read(ref _allowDifferentVersions);
        set => Volatile.Write(ref _allowDifferentVersions, value);
    }

    public NetworkServer(Transport transport, MessageSerializer serializer, ServerSettings settings, JoinApprover approver, Logger logger = null)
    {
        _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _approver = approver ?? throw new ArgumentNullException(nameof(approver));
        _logger = logger ?? new NullLogger();
        _allowDifferentVersions = settings.AllowDifferentVersions;
    }

    /// <summary>
    /// Starts listening. Subscribe to the events first.
    /// </summary>
    public TransportListener Start()
    {
        if (_listener is not null)
            throw new InvalidOperationException("The server was already started");

        _listener = _transport.Listen();
        _ = Task.Run(AcceptLoopAsync);
        return _listener;
    }

    /// <summary>
    /// Stops accepting clients and disconnects every one, telling them why.
    /// </summary>
    public async Task StopAsync(string reason)
    {
        _cancellation.Cancel();
        _listener?.Dispose();
        await Task.WhenAll(_connections.Keys.Select(x => x.CloseAsync(reason)));
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync("The server stopped");
        GC.SuppressFinalize(this);
    }

    private async Task AcceptLoopAsync()
    {
        while (!_cancellation.IsCancellationRequested)
        {
            TransportConnection accepted;
            try
            {
                accepted = await _listener.AcceptAsync(_cancellation.Token);
            }
            catch (Exception exception) when (_cancellation.IsCancellationRequested || exception is ObjectDisposedException)
            {
                return;
            }
            catch (Exception exception)
            {
                _logger.Warning($"Accepting a connection failed: {exception.Message}");
                continue;
            }

            if (!TryAddPending(accepted.RemoteAddress))
            {
                _logger.Warning($"A connection from {accepted.RemoteAddress} was refused: too many clients are joining");
                accepted.Stream.Dispose();
                continue;
            }

            _ = Task.Run(async () =>
            {
                try
                {
                    await HandshakeAsync(accepted);
                }
                finally
                {
                    RemovePending(accepted.RemoteAddress);
                }
            });
        }
    }

    private bool TryAddPending(string address)
    {
        lock (_pendingByAddress)
        {
            int fromAddress = _pendingByAddress.GetValueOrDefault(address ?? string.Empty);
            if (_pending >= _settings.MaxPendingConnections || fromAddress >= _settings.MaxPendingConnectionsPerAddress)
                return false;

            _pendingByAddress[address ?? string.Empty] = fromAddress + 1;
            _pending++;
            return true;
        }
    }

    private void RemovePending(string address)
    {
        lock (_pendingByAddress)
        {
            _pending--;
            int fromAddress = _pendingByAddress[address ?? string.Empty] - 1;
            if (fromAddress == 0)
                _pendingByAddress.Remove(address ?? string.Empty);
            else
                _pendingByAddress[address ?? string.Empty] = fromAddress;
        }
    }

    private async Task HandshakeAsync(TransportConnection accepted)
    {
        Connection connection = new Connection(accepted.Stream, _serializer, _settings.Connection, accepted.RemoteAddress, _logger);
        ClientState client = new ClientState();
        _connections.TryAdd(connection, 0);

        //Cancelled when the client leaves or the server stops. It outlives the handshake, so it is never disposed.
        CancellationTokenSource leftOrStopped = new CancellationTokenSource();
        CancellationTokenRegistration serverStop = _cancellation.Token.Register(leftOrStopped.Cancel);

        connection.MessageReceived += (sender, message) => OnMessage(connection, client, message);
        connection.Closed += (sender, closure) =>
        {
            _connections.TryRemove(connection, out _);
            OnClosed(client, closure);
            client.Hello.TrySetCanceled();
            leftOrStopped.Cancel();
            serverStop.Dispose();
        };
        connection.Start();

        try
        {
            Hello hello = await client.Hello.Task.WaitAsync(_settings.HandshakeTimeout, leftOrStopped.Token);
            RejectionReason? problem = Check(hello);
            if (problem.HasValue)
            {
                await RejectAsync(connection, problem.Value);
                return;
            }

            await connection.SendAsync(new AwaitingApproval());
            JoinDecision decision = await _approver.DecideAsync(new JoinRequest(hello.PlayerName, accepted.RemoteAddress), leftOrStopped.Token);
            if (!decision.Accepted)
            {
                await RejectAsync(connection, decision.RejectionReason);
                return;
            }

            NetworkPeer peer = new NetworkPeer(decision.PlayerId, hello.PlayerName, connection);
            if (!_peers.TryAdd(peer.PlayerId, peer))
            {
                _logger.Warning($"The approver gave {hello.PlayerName} the player id {peer.PlayerId}, which another client already has");
                await RejectAsync(connection, RejectionReason.NameInUse);
                return;
            }

            // The client can read Welcome and send a message before this send finishes.
            lock (client)
            {
                client.Peer = peer;
            }
            await connection.SendAsync(new Welcome(peer.PlayerId));
            AnnounceJoined(client, peer);
        }
        catch (TimeoutException)
        {
            await connection.CloseAsync("The client didn't say hello in time");
        }
        catch (OperationCanceledException)
        {
            //The client left or the server stopped during the handshake.
        }
    }

    private RejectionReason? Check(Hello hello)
    {
        if (!AllowDifferentVersions)
        {
            if (hello.ProtocolVersion != _settings.ProtocolVersion)
                return RejectionReason.DifferentProtocol;
            if (hello.BuildFingerprint != _settings.BuildFingerprint)
                return RejectionReason.DifferentBuild;
        }
        if (string.IsNullOrWhiteSpace(hello.PlayerName) || hello.PlayerName.Length > _settings.MaxPlayerNameLength || hello.PlayerName.Any(char.IsControl))
            return RejectionReason.InvalidName;
        return null;
    }

    private static async Task RejectAsync(Connection connection, RejectionReason reason)
    {
        await connection.SendAsync(new Rejected(reason));
        await connection.CloseAsync($"Rejected: {reason}");
    }

    private void OnMessage(Connection connection, ClientState client, object message)
    {
        lock (client)
        {
            if (client.Peer is null && !client.Hello.Task.IsCompleted)
            {
                if (message is Hello hello)
                    client.Hello.TrySetResult(hello);
                else
                    _ = connection.CloseAsync($"Expected {nameof(Hello)} but received {message.GetType().Name}");
                return;
            }

            if (!client.Announced)
            {
                // Once approved, messages wait until the peer is announced.
                if (client.Peer is null)
                    _ = connection.CloseAsync($"Received {message.GetType().Name} before joining");
                else
                    client.PendingMessages.Add(message);
                return;
            }

            MessageReceived?.Invoke(client.Peer, message);
        }
    }

    private void AnnounceJoined(ClientState client, NetworkPeer peer)
    {
        lock (client)
        {
            if (!peer.Connection.IsOpen)
            {
                //It left between Welcome and now: it never counted as joined.
                _peers.TryRemove(peer.PlayerId, out _);
                return;
            }

            PeerJoined?.Invoke(peer);
            client.Announced = true;
            foreach (object message in client.PendingMessages)
            {
                MessageReceived?.Invoke(peer, message);
            }
            client.PendingMessages.Clear();
        }
    }

    private void OnClosed(ClientState client, ConnectionClosure closure)
    {
        NetworkPeer peer;
        lock (client)
        {
            peer = client.Announced ? client.Peer : null;
        }

        if (peer is not null && _peers.TryRemove(peer.PlayerId, out _))
            PeerLeft?.Invoke(peer, closure);
    }

    /// <summary>
    /// What the server knows of one client during and after its handshake.
    /// </summary>
    private class ClientState
    {
        public TaskCompletionSource<Hello> Hello { get; } = new TaskCompletionSource<Hello>(TaskCreationOptions.RunContinuationsAsynchronously);
        public NetworkPeer Peer { get; set; }
        public bool Announced { get; set; }
        public List<object> PendingMessages { get; } = new List<object>();
    }
}
