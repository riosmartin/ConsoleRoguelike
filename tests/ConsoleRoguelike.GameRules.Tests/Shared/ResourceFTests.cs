namespace ConsoleRoguelike.GameRules.Tests.Shared;

public class ResourceFTests
{
    [Fact]
    public void Constructor_AssignsValues()
    {
        ResourceF resource = new ResourceF(2.5f, 10f, true);

        Assert.Equal(2.5f, resource.CurrentValue);
        Assert.Equal(10f, resource.MaxValue);
        Assert.True(resource.AllowNegative);
        Assert.Equal(7.5f, resource.AvailableCapacity);
    }

    [Fact]
    public void Constructor_NegativeCurrentValueWithoutAllowNegative_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new ResourceF(-0.1f, 10f));
    }

    [Fact]
    public void Constructor_NegativeCurrentValueWithAllowNegative_IsAccepted()
    {
        Assert.Equal(-1.5f, new ResourceF(-1.5f, 10f, true).CurrentValue);
    }

    [Fact]
    public void Constructor_NegativeMaxValue_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new ResourceF(-5f, -1f, true));
    }

    [Fact]
    public void Constructor_CurrentValueHigherThanMaxValue_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new ResourceF(10.5f, 10f));
    }

    [Fact]
    public void Ratio_ReturnsCurrentOverMax()
    {
        Assert.Equal(0.25f, new ResourceF(2.5f, 10f).Ratio());
    }

    [Theory]
    [InlineData(10f, true)]
    [InlineData(9.99f, false)]
    public void IsFull_ReturnsWhetherCurrentEqualsMax(float current, bool expected)
    {
        Assert.Equal(expected, new ResourceF(current, 10f).IsFull());
    }

    [Theory]
    [InlineData(5.5f, 5.5f)]
    [InlineData(15f, 10f)]
    [InlineData(-5f, 0f)]
    public void SetCurrentValue_ClampsBetweenZeroAndMax(float value, float expected)
    {
        ResourceF resource = new ResourceF(0f, 10f);

        resource.SetCurrentValue(value);

        Assert.Equal(expected, resource.CurrentValue);
    }

    [Fact]
    public void SetCurrentValue_AllowNegative_KeepsNegativeValues()
    {
        ResourceF resource = new ResourceF(0f, 10f, true);

        resource.SetCurrentValue(-7.5f);

        Assert.Equal(-7.5f, resource.CurrentValue);
    }

    [Theory]
    [InlineData(0.5f, 5.5f)]
    [InlineData(20f, 10f)]
    [InlineData(-20f, 0f)]
    public void AlterCurrentValue_AddsDeltaClampedBetweenZeroAndMax(float delta, float expected)
    {
        ResourceF resource = new ResourceF(5f, 10f);

        resource.AlterCurrentValue(delta);

        Assert.Equal(expected, resource.CurrentValue);
    }

    [Fact]
    public void AlterCurrentValue_AllowNegative_CanGoBelowZero()
    {
        ResourceF resource = new ResourceF(5f, 10f, true);

        resource.AlterCurrentValue(-7.5f);

        Assert.Equal(-2.5f, resource.CurrentValue);
    }

    [Theory]
    [InlineData(5f, 15f)]
    [InlineData(-4f, 6f)]
    [InlineData(-20f, 0f)]
    public void AlterMaxValue_AddsDeltaWithoutGoingBelowZero(float delta, float expected)
    {
        ResourceF resource = new ResourceF(0f, 10f);

        resource.AlterMaxValue(delta);

        Assert.Equal(expected, resource.MaxValue);
    }

    [Fact]
    public void AlterMaxValue_BelowCurrentValue_ClampsCurrentValue()
    {
        ResourceF resource = new ResourceF(10f, 10f);

        resource.AlterMaxValue(-2.5f);

        Assert.Equal(7.5f, resource.MaxValue);
        Assert.Equal(7.5f, resource.CurrentValue);
    }

    [Fact]
    public void AlterMaxValue_StillAboveCurrentValue_KeepsCurrentValue()
    {
        ResourceF resource = new ResourceF(2f, 10f);

        resource.AlterMaxValue(-5f);

        Assert.Equal(2f, resource.CurrentValue);
    }

    [Fact]
    public void AlterMaxValue_AllowNegative_KeepsNegativeCurrentValue()
    {
        ResourceF resource = new ResourceF(-1f, 10f, true);

        resource.AlterMaxValue(-5f);

        Assert.Equal(-1f, resource.CurrentValue);
    }

    [Fact]
    public void FillUp_SetsCurrentValueToMax()
    {
        ResourceF resource = new ResourceF(1f, 10f);

        resource.FillUp();

        Assert.Equal(10f, resource.CurrentValue);
    }
}
