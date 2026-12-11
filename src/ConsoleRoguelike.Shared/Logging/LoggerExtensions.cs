namespace ConsoleRoguelike.Shared.Logging;

public static class LoggerExtensions
{
    public static void Info(this Logger logger, string message)
    {
        logger.Log(LogLevel.Info, message);
    }

    public static void Warning(this Logger logger, string message)
    {
        logger.Log(LogLevel.Warning, message);
    }

    public static void Error(this Logger logger, string message)
    {
        logger.Log(LogLevel.Error, message);
    }
}
