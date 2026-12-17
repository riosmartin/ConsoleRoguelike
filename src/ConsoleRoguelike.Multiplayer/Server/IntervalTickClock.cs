namespace ConsoleRoguelike.Multiplayer.Server;

/// <summary>
/// Ticks every interval while it is started. Ticks that are late don't pile up.
/// </summary>
public class IntervalTickClock : TickClock
{
    public event TickClock.TickedNotification Ticked;

    private readonly TimeSpan _interval;
    private readonly object _lock = new object();
    private CancellationTokenSource _running;
    private bool _disposed;

    public IntervalTickClock(TimeSpan interval)
    {
        if (interval < TimeSpan.FromMilliseconds(1))
            throw new ArgumentOutOfRangeException(nameof(interval), "The interval must be at least a millisecond");

        _interval = interval;
    }

    public void Start()
    {
        lock (_lock)
        {
            //The server can still be handling what was left when it stopped.
            if (_disposed)
                return;

            _running?.Cancel();
            _running = new CancellationTokenSource();
            _ = TickAsync(new PeriodicTimer(_interval), _running.Token);
        }
    }

    public void Stop()
    {
        lock (_lock)
        {
            _running?.Cancel();
            _running = null;
        }
    }

    public void Dispose()
    {
        lock (_lock)
        {
            _disposed = true;
            _running?.Cancel();
            _running = null;
        }
        GC.SuppressFinalize(this);
    }

    private async Task TickAsync(PeriodicTimer timer, CancellationToken cancellationToken)
    {
        using (timer)
        {
            try
            {
                while (await timer.WaitForNextTickAsync(cancellationToken))
                {
                    Ticked?.Invoke();
                }
            }
            catch (OperationCanceledException)
            {

            }
        }
    }
}
