using ConsoleRoguelike.Shared.Logging;
using ConsoleRoguelike.Shared.Tests.Fixtures;

namespace ConsoleRoguelike.Shared.Tests.Logging;

/// <summary>
/// <see cref="LoggerExtensions"/> and <see cref="NullLogger"/>.
/// </summary>
public sealed class LoggersTests : IDisposable
{
    private readonly TemporaryDirectory _directory = new TemporaryDirectory();

    public void Dispose()
    {
        _directory.Dispose();
    }

    [Fact]
    public void Extensions_LogWithTheMatchingLevel()
    {
        string filePath = _directory.Combine("session.log");
        FileLogger logger = new FileLogger(filePath);

        logger.Info("info message");
        logger.Warning("warning message");
        logger.Error("error message");

        string[] lines = File.ReadAllLines(filePath);
        Assert.EndsWith("[Info] info message", lines[0]);
        Assert.EndsWith("[Warning] warning message", lines[1]);
        Assert.EndsWith("[Error] error message", lines[2]);
    }

    [Fact]
    public void NullLogger_DiscardsMessages()
    {
        Logger logger = new NullLogger();

        logger.Warning("ignored");
        logger.Log(LogLevel.Error, "ignored");

        Assert.Empty(Directory.GetFileSystemEntries(_directory.Path));
    }
}
