using ConsoleRoguelike.Networking.Framing;
using ConsoleRoguelike.Networking.Messages;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.Networking.Connections;

/// <summary>
/// Messages over a stream, in both directions.
/// <list type="bullet">
/// <item>Received messages are reported in order through <see cref="MessageReceived"/>, from a background task.</item>
/// <item>Sends can come from any thread: they are written one at a time.</item>
/// <item>The heartbeat sends a <see cref="Ping"/> every interval and answers the other side's with a <see cref="Pong"/>.
/// If nothing arrives for longer than the timeout, the connection closes as <see cref="CloseReason.TimedOut"/>.</item>
/// <item>It closes only once, and <see cref="Closed"/> tells why.</item>
/// </list>
/// </summary>
public class Connection : IAsyncDisposable
{
    public delegate void MessageReceivedNotification(Connection connection, object message);
    public delegate void ClosedNotification(Connection connection, ConnectionClosure closure);

    public event MessageReceivedNotification MessageReceived;
    public event ClosedNotification Closed;

    private static readonly TimeSpan DisconnectSendTimeout = TimeSpan.FromSeconds(1);

    private readonly Stream _stream;
    private readonly MessageSerializer _serializer;
    private readonly ConnectionSettings _settings;
    private readonly Logger _logger;
    private readonly SemaphoreSlim _sendLock = new SemaphoreSlim(1, 1);
    private readonly CancellationTokenSource _cancellation = new CancellationTokenSource();
    private readonly TaskCompletionSource<ConnectionClosure> _completion = new TaskCompletionSource<ConnectionClosure>(TaskCreationOptions.RunContinuationsAsynchronously);
    private long _lastReceived;
    private double _messageAllowance;
    private long _allowanceUpdated;
    private int _started;
    private int _closed;
    private string _closingReason;

    public string RemoteAddress { get; }
    public bool IsOpen => Volatile.Read(ref _closed) == 0;

    /// <summary>
    /// Completes when the connection closes, with the reason.
    /// </summary>
    public Task<ConnectionClosure> Completion => _completion.Task;

    public Connection(Stream stream, MessageSerializer serializer, ConnectionSettings settings, string remoteAddress, Logger logger = null)
    {
        _stream = stream ?? throw new ArgumentNullException(nameof(stream));
        _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        RemoteAddress = remoteAddress;
        _logger = logger ?? new NullLogger();
    }

    /// <summary>
    /// Starts receiving messages and the heartbeat. Subscribe to the events first.
    /// </summary>
    public void Start()
    {
        if (Interlocked.Exchange(ref _started, 1) == 1)
            throw new InvalidOperationException("The connection was already started");

        Interlocked.Exchange(ref _lastReceived, Environment.TickCount64);
        _ = Task.Run(ReceiveLoopAsync);
        _ = Task.Run(HeartbeatLoopAsync);
    }

    /// <summary>
    /// Sends a message.
    /// </summary>
    /// <returns>False if the connection is closed, or was lost while sending (<see cref="Closed"/> tells why).</returns>
    public async Task<bool> SendAsync(object message)
    {
        if (!IsOpen)
            return false;

        byte[] payload = _serializer.Serialize(message);
        if (payload.Length > _settings.MaxMessageSize)
            throw new ArgumentException($"A {message.GetType().Name} message of {payload.Length} bytes is beyond the limit of {_settings.MaxMessageSize}", nameof(message));

        try
        {
            await _sendLock.WaitAsync(_cancellation.Token);
            try
            {
                await MessageFraming.WriteFrameAsync(_stream, payload, _cancellation.Token);
                return true;
            }
            finally
            {
                _sendLock.Release();
            }
        }
        catch (Exception exception) when (exception is IOException or ObjectDisposedException or OperationCanceledException)
        {
            Close(new ConnectionClosure(CloseReason.ConnectionLost, exception.Message));
            return false;
        }
    }

    /// <summary>
    /// Tells the other side why with a <see cref="Disconnect"/>, if it can, and closes the connection.
    /// </summary>
    public async Task CloseAsync(string reason)
    {
        //The other side may end the connection as soon as it reads the Disconnect: it still counts as closed by this side.
        Interlocked.CompareExchange(ref _closingReason, reason, null);
        if (IsOpen)
            await SendAsync(new Disconnect(reason)).WaitAsync(DisconnectSendTimeout).ContinueWith(_ => { });

        Close(new ConnectionClosure(CloseReason.ClosedLocally, reason));
    }

    public async ValueTask DisposeAsync()
    {
        await CloseAsync("Closed");
        GC.SuppressFinalize(this);
    }

    private async Task ReceiveLoopAsync()
    {
        try
        {
            while (true)
            {
                byte[] frame = await MessageFraming.ReadFrameAsync(_stream, Math.Min(_settings.MaxMessageSize, _settings.MaxReceivedMessageSize ?? int.MaxValue), _cancellation.Token);
                if (frame is null)
                {
                    Close(new ConnectionClosure(CloseReason.ConnectionLost, "The other side ended the connection"));
                    return;
                }
                CountReceivedMessage();

                Interlocked.Exchange(ref _lastReceived, Environment.TickCount64);
                object message = _serializer.Deserialize(frame);
                switch (message)
                {
                    case Ping:
                        _ = SendAsync(new Pong());
                        break;
                    case Pong:
                        break;
                    case Disconnect disconnect:
                        Close(new ConnectionClosure(CloseReason.ClosedByPeer, disconnect.Reason));
                        return;
                    default:
                        Notify(message);
                        break;
                }
            }
        }
        catch (ProtocolException exception)
        {
            _logger.Warning($"Connection with {RemoteAddress} closed: {exception.Message}");
            Close(new ConnectionClosure(CloseReason.ProtocolError, exception.Message));
        }
        catch (Exception exception)
        {
            Close(new ConnectionClosure(CloseReason.ConnectionLost, exception.Message));
        }
    }

    //A token bucket: the allowance refills at the rate per second, up to twice the rate, and every message takes one.
    private void CountReceivedMessage()
    {
        if (_settings.MaxReceivedMessagesPerSecond is not int rate)
            return;

        long now = Environment.TickCount64;
        if (_allowanceUpdated == 0)
            _messageAllowance = 2.0 * rate;
        else
            _messageAllowance = Math.Min(2.0 * rate, _messageAllowance + (now - _allowanceUpdated) / 1000.0 * rate);
        _allowanceUpdated = now;

        if (_messageAllowance < 1)
            throw new ProtocolException($"More than {rate} messages a second");
        _messageAllowance--;
    }

    private void Notify(object message)
    {
        try
        {
            MessageReceived?.Invoke(this, message);
        }
        catch (Exception exception)
        {
            _logger.Error($"Handling a {message.GetType().Name} message from {RemoteAddress} failed: {exception}");
        }
    }

    private async Task HeartbeatLoopAsync()
    {
        try
        {
            while (IsOpen)
            {
                await Task.Delay(_settings.HeartbeatInterval, _cancellation.Token);
                if (Environment.TickCount64 - Interlocked.Read(ref _lastReceived) > _settings.Timeout.TotalMilliseconds)
                {
                    Close(new ConnectionClosure(CloseReason.TimedOut, $"Nothing arrived for more than {_settings.Timeout.TotalSeconds} seconds"));
                    return;
                }

                await SendAsync(new Ping());
            }
        }
        catch (OperationCanceledException)
        {

        }
    }

    private void Close(ConnectionClosure closure)
    {
        if (Interlocked.Exchange(ref _closed, 1) == 1)
            return;

        string closingReason = Volatile.Read(ref _closingReason);
        if (closingReason is not null)
            closure = new ConnectionClosure(CloseReason.ClosedLocally, closingReason);

        _cancellation.Cancel();
        _stream.Dispose();
        _completion.TrySetResult(closure);
        try
        {
            Closed?.Invoke(this, closure);
        }
        catch (Exception exception)
        {
            _logger.Error($"Handling the closing of the connection with {RemoteAddress} failed: {exception}");
        }
    }
}
