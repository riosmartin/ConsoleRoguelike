namespace ConsoleRoguelike.Shared.Logging;

/// <summary>
/// A logging session: created once at game start, it gets a unique ID and writes every log of the session
/// into "&lt;logs folder&gt;/&lt;session ID&gt;.log".
/// </summary>
public class LogSystem
{
    public const string LogsFolderName = "logs";
    public const string LogFileExtension = ".log";

    public string SessionId { get; }
    public string LogsDirectory { get; }
    public string LogFilePath { get; }
    public Logger Logger { get; }

    private LogSystem(string sessionId, string logsDirectory, Func<DateTime> clock)
    {
        SessionId = sessionId;
        LogsDirectory = logsDirectory;
        LogFilePath = Path.Combine(logsDirectory, sessionId + LogFileExtension);
        Logger = new FileLogger(LogFilePath, clock);
    }

    public static LogSystem StartSession(string logsDirectory)
    {
        return StartSession(logsDirectory, () => DateTime.Now);
    }

    public static LogSystem StartSession(string logsDirectory, Func<DateTime> clock)
    {
        if (string.IsNullOrWhiteSpace(logsDirectory))
            throw new ArgumentException("The logs directory is required", nameof(logsDirectory));
        if (clock is null)
            throw new ArgumentNullException(nameof(clock));

        LogSystem logSystem = new LogSystem(CreateSessionId(clock()), logsDirectory, clock);
        logSystem.Logger.Info($"Session {logSystem.SessionId} started");
        return logSystem;
    }

    /// <summary>
    /// Creates a unique session ID. It starts with the session start time so log files sort chronologically.
    /// </summary>
    public static string CreateSessionId(DateTime startTime)
    {
        return $"{startTime:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}".Substring(0, 24);
    }

    /// <summary>
    /// Finds the project's "logs" folder: it sits in the project root, which is the first folder,
    /// going up from <paramref name="startDirectory"/>, that contains both the "src" and "docs" folders.
    /// When no project root is found (e.g. the game runs outside the repository), "logs" is placed in <paramref name="startDirectory"/>.
    /// </summary>
    public static string FindLogsDirectory(string startDirectory)
    {
        if (string.IsNullOrWhiteSpace(startDirectory))
            throw new ArgumentException("The start directory is required", nameof(startDirectory));

        DirectoryInfo? directory = new DirectoryInfo(startDirectory);
        while (directory is not null)
        {
            if (Directory.Exists(Path.Combine(directory.FullName, "src")) && Directory.Exists(Path.Combine(directory.FullName, "docs")))
                return Path.Combine(directory.FullName, LogsFolderName);

            directory = directory.Parent;
        }

        return Path.Combine(Path.GetFullPath(startDirectory), LogsFolderName);
    }
}
