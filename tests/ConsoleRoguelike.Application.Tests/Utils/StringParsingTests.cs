using ConsoleRoguelike.Application.Utils;

namespace ConsoleRoguelike.Application.Tests.Utils;

public class StringParsingTests
{
    [Fact]
    public void SetColor_WrapsTextInColorMarkup()
    {
        Assert.Equal("[c:r f:1,2,3]text[c:u]", StringParsing.SetColor(new Color(1, 2, 3), "text"));
    }

    [Fact]
    public void Parse_PlainText_ReturnsTheSameCharacters()
    {
        Assert.Equal("plain text", StringParsing.Parse("plain text").String);
    }

    [Fact]
    public void Parse_ColorMarkup_RemovesTheMarkupAndColorsTheText()
    {
        ColoredString result = StringParsing.Parse(StringParsing.SetColor(new Color(10, 20, 30), "ab") + "c");

        Assert.Equal("abc", result.String);
        Assert.Equal(new Color(10, 20, 30), result[0].Foreground);
        Assert.Equal(new Color(10, 20, 30), result[1].Foreground);
        Assert.NotEqual(new Color(10, 20, 30), result[2].Foreground);
    }
}
