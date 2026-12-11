namespace ConsoleRoguelike.GameRules.Tests.Shared;

public class ResourceITests
{
    [Fact]
    public void Constructor_AssignsValues()
    {
        ResourceI resource = new ResourceI(30, 50, true);

        Assert.Equal(30, resource.CurrentValue);
        Assert.Equal(50, resource.MaxValue);
        Assert.True(resource.AllowNegative);
        Assert.Equal(20, resource.AvailableCapacity);
    }

    [Fact]
    public void Constructor_NegativeCurrentValueWithoutAllowNegative_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new ResourceI(-1, 10));
    }

    [Fact]
    public void Constructor_NegativeCurrentValueWithAllowNegative_IsAccepted()
    {
        ResourceI resource = new ResourceI(-5, 10, true);

        Assert.Equal(-5, resource.CurrentValue);
    }

    [Fact]
    public void Constructor_NegativeMaxValue_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new ResourceI(-5, -1, true));
    }

    [Fact]
    public void Constructor_CurrentValueHigherThanMaxValue_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new ResourceI(11, 10));
    }

    [Theory]
    [InlineData(0, 10, 0f)]
    [InlineData(5, 10, 0.5f)]
    [InlineData(10, 10, 1f)]
    public void Ratio_ReturnsCurrentOverMax(int current, int max, float expected)
    {
        Assert.Equal(expected, new ResourceI(current, max).Ratio());
    }

    [Theory]
    [InlineData(10, true)]
    [InlineData(9, false)]
    public void IsFull_ReturnsWhetherCurrentEqualsMax(int current, bool expected)
    {
        Assert.Equal(expected, new ResourceI(current, 10).IsFull());
    }

    [Theory]
    [InlineData(5, 5)]
    [InlineData(15, 10)]
    [InlineData(-5, 0)]
    public void SetCurrentValue_ClampsBetweenZeroAndMax(int value, int expected)
    {
        ResourceI resource = new ResourceI(0, 10);

        resource.SetCurrentValue(value);

        Assert.Equal(expected, resource.CurrentValue);
    }

    [Fact]
    public void SetCurrentValue_AllowNegative_KeepsNegativeValues()
    {
        ResourceI resource = new ResourceI(0, 10, true);

        resource.SetCurrentValue(-7);

        Assert.Equal(-7, resource.CurrentValue);
    }

    [Theory]
    [InlineData(3, 8)]
    [InlineData(20, 10)]
    [InlineData(-20, 0)]
    public void AlterCurrentValue_AddsDeltaClampedBetweenZeroAndMax(int delta, int expected)
    {
        ResourceI resource = new ResourceI(5, 10);

        resource.AlterCurrentValue(delta);

        Assert.Equal(expected, resource.CurrentValue);
    }

    [Fact]
    public void AlterCurrentValue_AllowNegative_CanGoBelowZero()
    {
        ResourceI resource = new ResourceI(5, 10, true);

        resource.AlterCurrentValue(-20);

        Assert.Equal(-15, resource.CurrentValue);
    }

    [Theory]
    [InlineData(5, 15)]
    [InlineData(-4, 6)]
    [InlineData(-20, 0)]
    public void AlterMaxValue_AddsDeltaWithoutGoingBelowZero(int delta, int expected)
    {
        ResourceI resource = new ResourceI(0, 10);

        resource.AlterMaxValue(delta);

        Assert.Equal(expected, resource.MaxValue);
    }

    [Fact]
    public void AlterMaxValue_BelowCurrentValue_ClampsCurrentValue()
    {
        ResourceI resource = new ResourceI(10, 10);

        resource.AlterMaxValue(-4);

        Assert.Equal(6, resource.MaxValue);
        Assert.Equal(6, resource.CurrentValue);
    }

    [Fact]
    public void AlterMaxValue_StillAboveCurrentValue_KeepsCurrentValue()
    {
        ResourceI resource = new ResourceI(3, 10);

        resource.AlterMaxValue(-4);

        Assert.Equal(3, resource.CurrentValue);
    }

    [Fact]
    public void AlterMaxValue_Increase_KeepsCurrentValue()
    {
        ResourceI resource = new ResourceI(10, 10);

        resource.AlterMaxValue(5);

        Assert.Equal(10, resource.CurrentValue);
        Assert.Equal(15, resource.MaxValue);
    }

    [Fact]
    public void AlterMaxValue_AllowNegative_KeepsNegativeCurrentValue()
    {
        ResourceI resource = new ResourceI(-5, 10, true);

        resource.AlterMaxValue(-8);

        Assert.Equal(-5, resource.CurrentValue);
        Assert.Equal(2, resource.MaxValue);
    }

    [Fact]
    public void AlterMaxValue_ToZero_ClampsCurrentValueToZero()
    {
        ResourceI resource = new ResourceI(5, 10);

        resource.AlterMaxValue(-20);

        Assert.Equal(0, resource.MaxValue);
        Assert.Equal(0, resource.CurrentValue);
    }

    [Fact]
    public void FillUp_SetsCurrentValueToMax()
    {
        ResourceI resource = new ResourceI(2, 10);

        resource.FillUp();

        Assert.Equal(10, resource.CurrentValue);
        Assert.True(resource.IsFull());
    }
}
