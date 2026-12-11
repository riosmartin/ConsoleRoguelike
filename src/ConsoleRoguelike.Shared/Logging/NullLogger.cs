namespace ConsoleRoguelike.Shared.Logging;

/// <summary>
/// Logger that discards every message. Used when no log session has been started.
/// </summary>
public class NullLogger : Logger
{
    public void Log(LogLevel level, string message)
    {

    }
}
