using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// Logger that keeps every message in memory so tests can assert what was logged.
/// </summary>
public class RecordingLogger : Logger
{
    public List<(LogLevel Level, string Message)> Entries { get; } = new List<(LogLevel, string)>();

    public void Log(LogLevel level, string message)
    {
        Entries.Add((level, message));
    }
}
