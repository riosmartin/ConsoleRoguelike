using ConsoleRoguelike.Application.Utils;

namespace ConsoleRoguelike.Application.Tests.Utils;

public class StringSplitTests
{
    [Fact]
    public void SplitElegantly_ShortText_ReturnsASingleChunk()
    {
        Assert.Equal(new[] { "hello world" }, "hello world".SplitElegantly(20));
    }

    [Fact]
    public void SplitElegantly_LongText_WrapsOnWordBoundaries()
    {
        List<string> result = "the quick brown fox jumps".SplitElegantly(10);

        Assert.Equal(new[] { "the quick", "brown fox", "jumps" }, result);
        Assert.All(result, x => Assert.True(x.Length <= 10));
    }

    [Fact]
    public void SplitElegantly_ChunkCanFillTheWholeWidth()
    {
        Assert.Equal(new[] { "ab cd", "ef" }, "ab cd ef".SplitElegantly(5));
    }

    [Fact]
    public void SplitElegantly_EmptyText_ReturnsNoChunks()
    {
        Assert.Empty("".SplitElegantly(10));
    }

    [Fact]
    public void SplitElegantly_FirstWordFillingTheWidth_DoesNotProduceAnEmptyChunk()
    {
        Assert.Equal(new[] { "abcde", "fg" }, "abcde fg".SplitElegantly(5));
    }

    [Fact]
    public void SplitElegantly_LaterWordFillingTheWidth_GetsItsOwnChunk()
    {
        Assert.Equal(new[] { "ab", "cdefg", "h" }, "ab cdefg h".SplitElegantly(5));
    }

    [Fact]
    public void SplitElegantly_WordLongerThanTheWidth_IsKeptWholeOnItsOwnChunk()
    {
        Assert.Equal(new[] { "ab", "abcdefgh", "cd" }, "ab abcdefgh cd".SplitElegantly(5));
        Assert.Equal(new[] { "abcdefgh", "cd" }, "abcdefgh cd".SplitElegantly(5));
    }

    [Fact]
    public void SplitElegantly_SingleWordFillingTheWidth_ReturnsOnlyThatWord()
    {
        Assert.Equal(new[] { "abcde" }, "abcde".SplitElegantly(5));
    }

    [Fact]
    public void SplitElegantly_ColoredStringFirstWordFillingTheWidth_DoesNotProduceAnEmptyChunk()
    {
        List<ColoredString> result = new ColoredString("abcde fg").SplitElegantly(5);

        Assert.Equal(new[] { "abcde", "fg" }, result.Select(x => x.String));
    }

    [Fact]
    public void SplitElegantly_ColoredStringWordLongerThanTheWidth_IsKeptWholeOnItsOwnChunk()
    {
        List<ColoredString> result = new ColoredString("abcdefgh cd").SplitElegantly(5);

        Assert.Equal(new[] { "abcdefgh", "cd" }, result.Select(x => x.String));
    }

    [Fact]
    public void SplitElegantly_ColoredString_KeepsTheGlyphColors()
    {
        ColoredString text = new ColoredString("ab cd ef", Color.Red, Color.Black);

        List<ColoredString> result = text.SplitElegantly(5);

        Assert.Equal(new[] { "ab cd", "ef" }, result.Select(x => x.String));
        Assert.Equal(Color.Red, result[1][0].Foreground);
    }

    [Fact]
    public void Split_ColoredString_SplitsOnTheSeparator()
    {
        ColoredString text = new ColoredString("one two three");

        List<ColoredString> words = text.Split(' ');

        Assert.Equal(new[] { "one", "two", "three" }, words.Select(x => x.String));
    }

    [Fact]
    public void Split_ColoredString_KeepsTheGlyphColors()
    {
        ColoredString text = new ColoredString("ab cd", Color.Red, Color.Black);

        List<ColoredString> words = text.Split(' ');

        Assert.All(words.SelectMany(x => x), x => Assert.Equal(Color.Red, x.Foreground));
    }

    [Fact]
    public void Split_ColoredStringWithoutSeparator_ReturnsTheWholeString()
    {
        Assert.Equal(new[] { "word" }, new ColoredString("word").Split(' ').Select(x => x.String));
    }

    [Fact]
    public void SplitElegantly_ColoredString_WrapsOnWordBoundaries()
    {
        ColoredString text = new ColoredString("the quick brown fox jumps");

        List<ColoredString> result = text.SplitElegantly(10);

        Assert.Equal(new[] { "the quick", "brown fox", "jumps" }, result.Select(x => x.String));
    }
}
