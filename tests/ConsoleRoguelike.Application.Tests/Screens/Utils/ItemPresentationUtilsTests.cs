using ConsoleRoguelike.Application.Screens.Utils;

namespace ConsoleRoguelike.Application.Tests.Screens.Utils;

public class ItemPresentationUtilsTests
{
    public static TheoryData<int, Color> ThresholdColors => new TheoryData<int, Color>
    {
        { 100, Color.AnsiGreenBright },
        { 76, Color.AnsiGreenBright },
        { 75, Color.AnsiYellowBright },
        { 51, Color.AnsiYellowBright },
        { 50, Color.Orange },
        { 26, Color.Orange },
        { 25, Color.AnsiRedBright },
        { 0, Color.AnsiRedBright },
    };

    [Theory]
    [MemberData(nameof(ThresholdColors))]
    public void ColorFromCondition_UsesTheConditionThresholds(int condition, Color expected)
    {
        Assert.Equal(expected, ItemPresentationUtils.ColorFromCondition(condition));
    }

    [Theory]
    [MemberData(nameof(ThresholdColors))]
    public void ColorFromQuality_UsesTheQualityThresholds(int quality, Color expected)
    {
        Assert.Equal(expected, ItemPresentationUtils.ColorFromQuality(quality));
    }

    [Theory]
    [InlineData(0f, "<1%")]
    [InlineData(0.009f, "<1%")]
    [InlineData(0.02f, "2%")]
    [InlineData(0.255f, "25%")]
    [InlineData(0.5f, "50%")]
    [InlineData(1f, "100%")]
    public void GetStealChanceString_FormatsTheChanceAsATruncatedPercentage(float chance, string expected)
    {
        Assert.Equal(expected, ItemPresentationUtils.GetStealChanceString(chance));
    }
}
