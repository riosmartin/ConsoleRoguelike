using ConsoleRoguelike.Shared.Logging;
using ConsoleRoguelike.Shared.Tests.Fixtures;
using System.Text.RegularExpressions;

namespace ConsoleRoguelike.Shared.Tests.Logging;

public sealed class LogSystemTests : IDisposable
{
    private static readonly DateTime StartTime = new DateTime(2026, 12, 10, 15, 30, 12);

    private readonly TemporaryDirectory _directory = new TemporaryDirectory();

    public void Dispose()
    {
        _directory.Dispose();
    }

    [Fact]
    public void CreateSessionId_StartsWithTheStartTimeFollowedByARandomPart()
    {
        string sessionId = LogSystem.CreateSessionId(StartTime);

        Assert.Matches(new Regex("^20261210-153012-[0-9a-f]{8}$"), sessionId);
    }

    [Fact]
    public void CreateSessionId_IsUniqueEvenForTheSameStartTime()
    {
        HashSet<string> sessionIds = Enumerable.Range(0, 100).Select(_ => LogSystem.CreateSessionId(StartTime)).ToHashSet();

        Assert.Equal(100, sessionIds.Count);
    }

    [Fact]
    public void StartSession_WritesToAFileNamedAfterTheSessionId()
    {
        string logsDirectory = _directory.Combine("logs");

        LogSystem logSystem = LogSystem.StartSession(logsDirectory, () => StartTime);

        Assert.StartsWith("20261210-153012-", logSystem.SessionId);
        Assert.Equal(logsDirectory, logSystem.LogsDirectory);
        Assert.Equal(Path.Combine(logsDirectory, logSystem.SessionId + ".log"), logSystem.LogFilePath);
        Assert.Equal(logSystem.LogFilePath, Assert.IsType<FileLogger>(logSystem.Logger).FilePath);
    }

    [Fact]
    public void StartSession_CreatesTheLogsFolderAndLogsTheSessionStart()
    {
        string logsDirectory = _directory.Combine("logs");

        LogSystem logSystem = LogSystem.StartSession(logsDirectory, () => StartTime);

        Assert.True(Directory.Exists(logsDirectory));
        Assert.Equal(new[] { $"2026-12-10 15:30:12.000 [Info] Session {logSystem.SessionId} started" }, File.ReadAllLines(logSystem.LogFilePath));
    }

    [Fact]
    public void StartSession_EveryLogOfTheSessionIsAppendedToItsFile()
    {
        LogSystem logSystem = LogSystem.StartSession(_directory.Path, () => StartTime);

        logSystem.Logger.Warning("first warning");
        logSystem.Logger.Warning("second warning");

        string[] lines = File.ReadAllLines(logSystem.LogFilePath);
        Assert.Equal(3, lines.Length);
        Assert.EndsWith("[Warning] first warning", lines[1]);
        Assert.EndsWith("[Warning] second warning", lines[2]);
    }

    [Fact]
    public void StartSession_TwoSessions_WriteToSeparateFiles()
    {
        LogSystem first = LogSystem.StartSession(_directory.Path);
        LogSystem second = LogSystem.StartSession(_directory.Path);

        first.Logger.Info("from the first session");

        Assert.NotEqual(first.SessionId, second.SessionId);
        Assert.Equal(2, Directory.GetFiles(_directory.Path, "*.log").Length);
        Assert.DoesNotContain(File.ReadAllLines(second.LogFilePath), x => x.Contains("from the first session"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void StartSession_NoLogsDirectory_ThrowsArgumentException(string logsDirectory)
    {
        Assert.ThrowsAny<ArgumentException>(() => LogSystem.StartSession(logsDirectory));
    }

    [Fact]
    public void StartSession_NullClock_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => LogSystem.StartSession(_directory.Path, null));
    }

    [Fact]
    public void FindLogsDirectory_InsideTheProject_ReturnsTheLogsFolderNextToSrcAndDocs()
    {
        Directory.CreateDirectory(_directory.Combine("project", "src", "Game", "bin", "Debug"));
        Directory.CreateDirectory(_directory.Combine("project", "docs"));

        string logsDirectory = LogSystem.FindLogsDirectory(_directory.Combine("project", "src", "Game", "bin", "Debug"));

        Assert.Equal(_directory.Combine("project", "logs"), logsDirectory);
    }

    [Fact]
    public void FindLogsDirectory_FromTheProjectRoot_ReturnsItsLogsFolder()
    {
        Directory.CreateDirectory(_directory.Combine("project", "src"));
        Directory.CreateDirectory(_directory.Combine("project", "docs"));

        Assert.Equal(_directory.Combine("project", "logs"), LogSystem.FindLogsDirectory(_directory.Combine("project")));
    }

    [Fact]
    public void FindLogsDirectory_FolderWithOnlySrc_IsNotTheProjectRoot()
    {
        Directory.CreateDirectory(_directory.Combine("other", "src", "bin"));

        Assert.Equal(_directory.Combine("other", "src", "bin", "logs"), LogSystem.FindLogsDirectory(_directory.Combine("other", "src", "bin")));
    }

    [Fact]
    public void FindLogsDirectory_FromTheTestOutput_FindsThisRepositoryLogsFolder()
    {
        string logsDirectory = LogSystem.FindLogsDirectory(AppContext.BaseDirectory);
        string projectRoot = Path.GetDirectoryName(logsDirectory);

        Assert.Equal("logs", Path.GetFileName(logsDirectory));
        Assert.True(Directory.Exists(Path.Combine(projectRoot, "src")));
        Assert.True(Directory.Exists(Path.Combine(projectRoot, "docs")));
        Assert.True(File.Exists(Path.Combine(projectRoot, "src", "ConsoleRoguelike.sln")));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void FindLogsDirectory_NoStartDirectory_ThrowsArgumentException(string startDirectory)
    {
        Assert.ThrowsAny<ArgumentException>(() => LogSystem.FindLogsDirectory(startDirectory));
    }
}
