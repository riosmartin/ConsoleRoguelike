using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.Application.Tests.Fixtures;

/// <summary>
/// Keeps every message logged.
/// </summary>
public class TestLogger : Logger
{
    public List<string> Messages { get; } = new List<string>();

    public void Log(LogLevel level, string message)
    {
        Messages.Add(message);
    }
}
