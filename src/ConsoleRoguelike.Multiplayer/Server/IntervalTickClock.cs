namespace ConsoleRoguelike.Multiplayer.Server;

/// <summary>
/// Ticks every interval it was started with, while it is started. Ticks that are late don't pile up.
/// </summary>
public class IntervalTickClock : TickClock
{
    public event TickClock.TickedNotification Ticked;

    private readonly object _lock = new object();
    private CancellationTokenSource _running;
    private bool _disposed;

    public void Start(TimeSpan interval)
    {
        if (interval < TimeSpan.FromMilliseconds(1))
            throw new ArgumentOutOfRangeException(nameof(interval), "The interval must be at least a millisecond");

        lock (_lock)
        {
            //The server can still be handling what was left when it stopped.
            if (_disposed)
                return;

            _running?.Cancel();
            _running = new CancellationTokenSource();
            _ = TickAsync(new PeriodicTimer(interval), _running.Token);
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
