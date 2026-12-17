using ConsoleRoguelike.Multiplayer.Server;

namespace ConsoleRoguelike.Application.Tests.Fixtures;

/// <summary>
/// A server's clock that ticks when the test says.
/// </summary>
public class ManualTickClock : TickClock
{
    public event TickClock.TickedNotification Ticked;

    public void Start(TimeSpan interval)
    {

    }

    public void Stop()
    {

    }

    public void Tick()
    {
        Ticked?.Invoke();
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }
}
