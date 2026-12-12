using ConsoleRoguelike.Networking.Connections;
using ConsoleRoguelike.Networking.Messages;
using ConsoleRoguelike.Networking.Transports;
using ConsoleRoguelike.Shared.Logging;
using System.Net.Sockets;

namespace ConsoleRoguelike.Networking.Client;

/// <summary>
/// Joins a server and exchanges messages with it. Subscribe to the events before <see cref="JoinAsync"/>: the server may send
/// messages right after <see cref="Welcome"/>. Events come from a background task, in order.
/// </summary>
public class NetworkClient : IAsyncDisposable
{
    public delegate void AwaitingApprovalNotification();
    public delegate void MessageNotification(object message);
    public delegate void DisconnectedNotification(ConnectionClosure closure);

    /// <summary>
    /// The server is waiting for the host to accept this client.
    /// </summary>
    public event AwaitingApprovalNotification AwaitingApproval;
    public event MessageNotification MessageReceived;

    /// <summary>
    /// The connection closed after joining.
    /// </summary>
    public event DisconnectedNotification Disconnected;

    private readonly Transport _transport;
    private readonly MessageSerializer _serializer;
    private readonly ConnectionSettings _settings;
    private readonly Logger _logger;
    private Connection _connection;
    private TaskCompletionSource<JoinResult> _joining;
    private bool _joined;

    public int? PlayerId { get; private set; }
    public bool IsConnected => _connection?.IsOpen ?? false;

    public NetworkClient(Transport transport, MessageSerializer serializer, ConnectionSettings settings, Logger logger = null)
    {
        _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _logger = logger ?? new NullLogger();
    }

    public async Task<JoinResult> JoinAsync(Hello hello, CancellationToken cancellationToken = default)
    {
        if (_connection is not null)
            throw new InvalidOperationException("The client already joined");

        Stream stream;
        try
        {
            stream = await _transport.ConnectAsync(cancellationToken);
        }
        catch (Exception exception) when (exception is IOException or SocketException)
        {
            return new JoinResult(false, 0, null, new ConnectionClosure(CloseReason.ConnectionLost, exception.Message));
        }

        _joining = new TaskCompletionSource<JoinResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        _connection = new Connection(stream, _serializer, _settings, "server", _logger);
        _connection.MessageReceived += OnMessage;
        _connection.Closed += OnClosed;
        _connection.Start();
        await _connection.SendAsync(hello);

        return await _joining.Task.WaitAsync(cancellationToken);
    }

    /// <returns>False if the connection is closed.</returns>
    public Task<bool> SendAsync(object message)
    {
        return _connection?.SendAsync(message) ?? Task.FromResult(false);
    }

    public Task DisconnectAsync(string reason)
    {
        return _connection?.CloseAsync(reason) ?? Task.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        await DisconnectAsync("The client closed");
        GC.SuppressFinalize(this);
    }

    private void OnMessage(Connection connection, object message)
    {
        if (_joined)
        {
            MessageReceived?.Invoke(message);
            return;
        }

        switch (message)
        {
            case Messages.AwaitingApproval:
                AwaitingApproval?.Invoke();
                break;
            case Welcome welcome:
                PlayerId = welcome.PlayerId;
                _joined = true;
                _joining.TrySetResult(new JoinResult(true, welcome.PlayerId, null, null));
                break;
            case Rejected rejected:
                _joining.TrySetResult(new JoinResult(false, 0, rejected.Reason, null));
                break;
            default:
                _ = connection.CloseAsync($"Received {message.GetType().Name} before joining");
                break;
        }
    }

    private void OnClosed(Connection connection, ConnectionClosure closure)
    {
        _joining.TrySetResult(new JoinResult(false, 0, null, closure));
        if (_joined)
            Disconnected?.Invoke(closure);
    }
}
