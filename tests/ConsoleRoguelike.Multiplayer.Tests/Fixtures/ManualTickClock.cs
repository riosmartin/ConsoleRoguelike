using ConsoleRoguelike.Multiplayer.Server;

namespace ConsoleRoguelike.Multiplayer.Tests.Fixtures;

/// <summary>
/// A clock that ticks when the test says, also while it is stopped, to imitate a tick that was already on its way.
/// </summary>
public class ManualTickClock : TickClock
{
    public event TickClock.TickedNotification Ticked;

    private volatile bool _running;
    private int _starts;

    public bool IsRunning => _running;
    public int Starts => Volatile.Read(ref _starts);

    /// <summary>
    /// The interval it was last started with.
    /// </summary>
    public TimeSpan Interval { get; private set; }

    public void Start(TimeSpan interval)
    {
        Interval = interval;
        Interlocked.Increment(ref _starts);
        _running = true;
    }

    public void Stop()
    {
        _running = false;
    }

    public void Tick()
    {
        Ticked?.Invoke();
    }

    public void Dispose()
    {
        Stop();
        GC.SuppressFinalize(this);
    }
}
