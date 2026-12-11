namespace ConsoleRoguelike.GameRules.Tests.Items;

public class ItemConditionAndQualityTests
{
    [Fact]
    public void ItemCondition_HasMaxValueOfOneHundredAndNoNegatives()
    {
        ItemCondition condition = new ItemCondition(30);

        Assert.Equal(30, condition.CurrentValue);
        Assert.Equal(100, condition.MaxValue);
        Assert.False(condition.AllowNegative);
    }

    [Fact]
    public void ItemQuality_HasMaxValueOfOneHundredAndNoNegatives()
    {
        ItemQuality quality = new ItemQuality(70);

        Assert.Equal(70, quality.CurrentValue);
        Assert.Equal(100, quality.MaxValue);
        Assert.False(quality.AllowNegative);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void ItemCondition_OutOfRangeValue_ThrowsArgumentException(int value)
    {
        Assert.Throws<ArgumentException>(() => new ItemCondition(value));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void ItemQuality_OutOfRangeValue_ThrowsArgumentException(int value)
    {
        Assert.Throws<ArgumentException>(() => new ItemQuality(value));
    }
}
