namespace ConsoleRoguelike.Shared.Logging;

/// <summary>
/// Appends every message as a timestamped line to a log file, creating the file and its folder when needed.
/// </summary>
public class FileLogger : Logger
{
    private readonly object _fileLock = new object();
    private readonly Func<DateTime> _clock;

    public string FilePath { get; }

    public FileLogger(string filePath) : this(filePath, () => DateTime.Now)
    {

    }

    public FileLogger(string filePath, Func<DateTime> clock)
    {
        FilePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));

        string? directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
    }

    public void Log(LogLevel level, string message)
    {
        string line = $"{_clock():yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}{Environment.NewLine}";

        lock (_fileLock)
        {
            File.AppendAllText(FilePath, line);
        }
    }
}
