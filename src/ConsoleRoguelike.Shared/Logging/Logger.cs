namespace ConsoleRoguelike.Shared.Logging;

public interface Logger
{
    public void Log(LogLevel level, string message);
}
