using ConsoleRoguelike.Shared.Logging;
using ConsoleRoguelike.Shared.Tests.Fixtures;

namespace ConsoleRoguelike.Shared.Tests.Logging;

public sealed class FileLoggerTests : IDisposable
{
    private static readonly DateTime FixedTime = new DateTime(2026, 3, 4, 5, 6, 7, 89);

    private readonly TemporaryDirectory _directory = new TemporaryDirectory();

    public void Dispose()
    {
        _directory.Dispose();
    }

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new FileLogger(null));
        Assert.Throws<ArgumentNullException>(() => new FileLogger(_directory.Combine("a.log"), null));
    }

    [Fact]
    public void Constructor_CreatesTheMissingFolderButNotTheFile()
    {
        string filePath = _directory.Combine("nested", "folder", "session.log");

        FileLogger logger = new FileLogger(filePath);

        Assert.Equal(filePath, logger.FilePath);
        Assert.True(Directory.Exists(_directory.Combine("nested", "folder")));
        Assert.False(File.Exists(filePath));
    }

    [Fact]
    public void Log_WritesATimestampedLineWithTheLevel()
    {
        string filePath = _directory.Combine("session.log");
        FileLogger logger = new FileLogger(filePath, () => FixedTime);

        logger.Log(LogLevel.Warning, "Something odd");

        Assert.Equal(new[] { "2026-03-04 05:06:07.089 [Warning] Something odd" }, File.ReadAllLines(filePath));
    }

    [Fact]
    public void Log_AppendsEveryMessageInOrder()
    {
        string filePath = _directory.Combine("session.log");
        FileLogger logger = new FileLogger(filePath, () => FixedTime);

        logger.Log(LogLevel.Info, "first");
        logger.Log(LogLevel.Error, "second");

        Assert.Equal(new[] { "2026-03-04 05:06:07.089 [Info] first", "2026-03-04 05:06:07.089 [Error] second" }, File.ReadAllLines(filePath));
    }

    [Fact]
    public void Log_ExistingFile_KeepsItsContent()
    {
        string filePath = _directory.Combine("session.log");
        File.WriteAllText(filePath, "previous line" + Environment.NewLine);

        new FileLogger(filePath, () => FixedTime).Log(LogLevel.Info, "new line");

        Assert.Equal(new[] { "previous line", "2026-03-04 05:06:07.089 [Info] new line" }, File.ReadAllLines(filePath));
    }

    [Fact]
    public void Log_FromSeveralThreads_KeepsEveryLineWhole()
    {
        string filePath = _directory.Combine("session.log");
        FileLogger logger = new FileLogger(filePath, () => FixedTime);

        Parallel.For(0, 100, i => logger.Log(LogLevel.Info, $"message {i}"));

        string[] lines = File.ReadAllLines(filePath);
        Assert.Equal(100, lines.Length);
        Assert.Equal(Enumerable.Range(0, 100).Select(i => $"2026-03-04 05:06:07.089 [Info] message {i}").OrderBy(x => x), lines.OrderBy(x => x));
    }
}
