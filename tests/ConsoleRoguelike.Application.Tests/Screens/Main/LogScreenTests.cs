using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;

namespace ConsoleRoguelike.Application.Tests.Screens.Main;

[Collection(SadConsoleCollection.Name)]
public class LogScreenTests
{
    private readonly LogScreen _log;

    public LogScreenTests()
    {
        HeadlessGameHost.Start();
        _log = new LogScreen(40, 3);
    }

    private string Row(int y)
    {
        return _log.Surface.GetString(0, y, _log.Width).Replace('\0', ' ').TrimEnd();
    }

    [Fact]
    public void PrintMessage_WritesItOnTheLastRowAsAListEntry()
    {
        _log.PrintMessage("Hello");

        Assert.Equal(" - Hello", Row(2));
    }

    [Fact]
    public void PrintMessage_ShiftsOlderMessagesUp()
    {
        _log.PrintMessage("first");
        _log.PrintMessage("second");

        Assert.Equal(" - first", Row(1));
        Assert.Equal(" - second", Row(2));
    }

    [Fact]
    public void PrintMessage_KeepsMessagesThatScrollOffTheScreen()
    {
        _log.PrintMessage("one");
        _log.PrintMessage("two");
        _log.PrintMessage("three");
        _log.PrintMessage("four");

        Assert.DoesNotContain(ScreenText.Lines(_log), x => x.Contains("one"));
        Assert.Equal(new[] { "- two", "- three", "- four" }, ScreenText.Lines(_log));
        _log.Scroll(-1);
        Assert.Equal(new[] { "- one", "- two", "- three" }, ScreenText.Lines(_log));
    }

    [Fact]
    public void PrintMessage_InterpretsColorMarkup()
    {
        _log.PrintMessage("[c:r f:255,0,0]red[c:u] text");

        Assert.Equal(" - red text", Row(2));
        Assert.Equal(new Color(255, 0, 0), _log.Surface[3, 2].Foreground);
    }

    [Fact]
    public void Scrollbar_FollowsLogHistoryAndSurvivesTitleChanges()
    {
        MarginContainer frame = new MarginContainer("LOG", _log);
        int x = frame.Width - 2;
        _log.PrintMessage("one");
        Assert.Equal(Color.Black, frame.Surface[x, 1].Foreground);

        for (int i = 0; i < 5; i++)
            _log.PrintMessage($"message {i}");
        Assert.Equal(176, frame.Surface[x, 1].Glyph);
        Assert.Equal(219, frame.Surface[x, 3].Glyph);

        _log.Scroll(-10);
        Assert.Equal(219, frame.Surface[x, 1].Glyph);
        Assert.Equal(176, frame.Surface[x, 3].Glyph);
        frame.SetTitle("LOG - Ability");
        Assert.Equal(219, frame.Surface[x, 1].Glyph);

        _log.Scroll(10);
        Assert.Equal(219, frame.Surface[x, 3].Glyph);
    }

    [Fact]
    public void Scrollbar_DraggingHistoryAndReturningToTheBottomResumesFollowing()
    {
        MarginContainer frame = new MarginContainer("LOG", _log);
        for (int i = 0; i < 10; i++)
            _log.PrintMessage($"Message {i}");
        int x = frame.Width - 2;
        MouseInput.Drag(frame, frame, new Point(x, 3), new Point(x, 1));
        Assert.Equal(" - Message 0", Row(0));

        _log.PrintMessage("New message");
        Assert.Equal(" - Message 0", Row(0));
        MouseInput.Drag(frame, frame, new Point(x, 1), new Point(x, 3));
        Assert.Equal(" - New message", Row(2));
        _log.PrintMessage("Newest message");
        Assert.Equal(" - Newest message", Row(2));
    }
}
