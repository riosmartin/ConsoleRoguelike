using ConsoleRoguelike.Application.Shared;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;

namespace ConsoleRoguelike.Application.Tests.Shared;

[Collection(SadConsoleCollection.Name)]
public class ColoredLabelTests
{
    public ColoredLabelTests()
    {
        HeadlessGameHost.Start();
    }

    private static string Text(ColoredLabel label)
    {
        return new string(label.Surface.GetString(0, 0, label.Width).Select(x => x == '\0' ? ' ' : x).ToArray());
    }

    [Fact]
    public void Constructor_WithText_IsAsWideAsTheText()
    {
        ColoredLabel label = new ColoredLabel(new ColoredString("hello"));

        Assert.Equal(5, label.Width);
        Assert.Equal(1, label.Height);
        Assert.Equal("hello", label.DisplayText.String);
        Assert.False(label.TabStop);
    }

    [Fact]
    public void Constructor_WithLength_StartsEmpty()
    {
        ColoredLabel label = new ColoredLabel(12);

        Assert.Equal(12, label.Width);
        Assert.Null(label.DisplayText);
    }

    [Fact]
    public void Resize_AlwaysKeepsASingleRow()
    {
        ColoredLabel label = new ColoredLabel(5);

        label.Resize(9, 4);

        Assert.Equal(9, label.Width);
        Assert.Equal(1, label.Height);
    }

    [Theory]
    [InlineData(HorizontalAlignment.Left, "ab      ")]
    [InlineData(HorizontalAlignment.Center, "   ab   ")]
    [InlineData(HorizontalAlignment.Right, "      ab")]
    public void UpdateAndRedraw_PrintsTheTextWithItsAlignment(HorizontalAlignment alignment, string expected)
    {
        ColoredLabel label = new ColoredLabel(8) { Alignment = alignment, DisplayText = new ColoredString("ab") };

        label.UpdateAndRedraw(TimeSpan.Zero);

        Assert.Equal(expected, Text(label));
        Assert.False(label.IsDirty);
    }

    [Fact]
    public void UpdateAndRedraw_WhenNotDirty_DoesNotRedraw()
    {
        ColoredLabel label = new ColoredLabel(4) { DisplayText = new ColoredString("ab") };
        label.UpdateAndRedraw(TimeSpan.Zero);
        label.Surface.Clear();

        label.UpdateAndRedraw(TimeSpan.Zero);

        Assert.Equal("    ", Text(label));
    }

    [Fact]
    public void Decorations_CanBeConfigured()
    {
        ColoredLabel label = new ColoredLabel(4) { ShowUnderline = true, ShowStrikethrough = true, DecoratorUnderline = new CellDecorator(Color.Red, 95, Mirror.None), DecoratorStrikethrough = new CellDecorator(Color.Blue, 45, Mirror.None) };

        Assert.True(label.ShowUnderline);
        Assert.True(label.ShowStrikethrough);
        Assert.Equal(95, label.DecoratorUnderline.Glyph);
        Assert.Equal(45, label.DecoratorStrikethrough.Glyph);
    }
}
