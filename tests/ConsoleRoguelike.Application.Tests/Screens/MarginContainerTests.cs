using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;

namespace ConsoleRoguelike.Application.Tests.Screens;

[Collection(SadConsoleCollection.Name)]
public class MarginContainerTests
{
    public MarginContainerTests()
    {
        HeadlessGameHost.Start();
    }

    [Fact]
    public void Constructor_WrapsTheContainedScreenInABorder()
    {
        ScreenSurface contained = new ScreenSurface(10, 4);

        MarginContainer container = new MarginContainer("Box", contained);

        Assert.Equal(14, container.Width);
        Assert.Equal(6, container.Height);
        Assert.Same(contained, container.ContainedScreen);
        Assert.Equal(new Point(2, 1), contained.Position);
        Assert.Contains(contained, container.Children);
        Assert.Equal(201, container.Surface[0, 0].Glyph);
        Assert.Equal(188, container.Surface[13, 5].Glyph);
    }

    [Fact]
    public void SetTitle_PrintsItCenteredOnTheTopBorder()
    {
        MarginContainer container = new MarginContainer(string.Empty, new ScreenSurface(16, 4));

        container.SetTitle("LOGS");

        Assert.Equal("LOGS", container.Title);
        Assert.Contains("LOGS", container.Surface.GetString(0, 0, container.Width));
    }

    [Fact]
    public void EmptyTitle_LeavesTheBorderPlain()
    {
        MarginContainer container = new MarginContainer(string.Empty, new ScreenSurface(16, 4));

        Assert.All(Enumerable.Range(1, container.Width - 2), x => Assert.Equal(205, container.Surface[x, 0].Glyph));
    }

    [Fact]
    public void Constructor_NullContainedScreen_ThrowsArgumentNullException()
    {
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() => new MarginContainer("Box", null));

        Assert.Equal("containedScreen", exception.ParamName);
    }
}
