namespace ConsoleRoguelike.GameRules.Tests.Characters.Abilities;

public class AbilityScalingTests
{
    [Theory]
    [InlineData(0, 0, 1f)]
    [InlineData(20, 0, 2f)]
    [InlineData(0, 50, 2f)]
    [InlineData(10, 25, 2f)]
    [InlineData(20, 50, 3f)]
    public void GetDefaultScaling_AddsIntelligenceAndSkillBonuses(int intelligence, int skill, float expected)
    {
        Assert.Equal(expected, AbilityScaling.GetDefaultScaling(intelligence, skill), 5);
    }

    [Theory]
    [InlineData(10, 0, 0, 10)]
    [InlineData(10, 20, 50, 30)]
    [InlineData(7, 1, 0, 7)]
    [InlineData(5, 10, 25, 10)]
    public void GetScaledValue_MultipliesByDefaultScalingAndTruncates(int value, int intelligence, int skill, int expected)
    {
        Assert.Equal(expected, AbilityScaling.GetScaledValue(value, intelligence, skill));
    }
}
