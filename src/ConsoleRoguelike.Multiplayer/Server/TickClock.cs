namespace ConsoleRoguelike.Multiplayer.Server;

/// <summary>
/// Says when a tick happens. Only the server knows it: the rules only know what a tick is.
/// </summary>
public interface TickClock : IDisposable
{
    public delegate void TickedNotification();

    /// <summary>
    /// Raised on any thread.
    /// </summary>
    public event TickedNotification Ticked;

    /// <summary>
    /// Starts counting from now: the first tick is a whole interval later.
    /// </summary>
    public void Start();

    public void Stop();
}
