using ConsoleRoguelike.Application.Utils;

namespace ConsoleRoguelike.Application.Tests.Utils;

public class StringAlignmentTests
{
    [Theory]
    [InlineData("ab", 6, "  ab  ")]
    [InlineData("abc", 6, " abc  ")]
    [InlineData("abc", 7, "  abc  ")]
    [InlineData("abcdef", 6, "abcdef")]
    public void Center_PadsTheTextOnBothSides(string text, int totalLength, string expected)
    {
        Assert.Equal(expected, StringAlignment.Center(text, totalLength));
    }

    [Fact]
    public void Left_PadsTheTextOnTheRight()
    {
        Assert.Equal("ab    ", StringAlignment.Left("ab", 6));
    }

    [Fact]
    public void Right_PadsTheTextOnTheLeft()
    {
        Assert.Equal("    ab", StringAlignment.Right("ab", 6));
    }

    [Theory]
    [InlineData("toolong", 3)]
    [InlineData("exact", 5)]
    public void Alignments_TextAsLongAsTheWidthOrLonger_AreNotTruncated(string text, int totalLength)
    {
        Assert.Equal(text, StringAlignment.Left(text, totalLength));
        Assert.Equal(text, StringAlignment.Right(text, totalLength));
        Assert.Equal(text, StringAlignment.Center(text, totalLength));
    }
}
