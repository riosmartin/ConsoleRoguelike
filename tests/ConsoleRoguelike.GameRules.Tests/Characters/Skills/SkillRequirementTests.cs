namespace ConsoleRoguelike.GameRules.Tests.Characters.Skills;

public class SkillRequirementTests
{
    [Fact]
    public void Constructor_AssignsSkillAndAmount()
    {
        SkillRequirement requirement = new SkillRequirement(CharacterSkill.Sneaking, 25);

        Assert.Equal(CharacterSkill.Sneaking, requirement.Skill);
        Assert.Equal(25, requirement.RequiredAmount);
    }

    [Fact]
    public void SameSkillAndAmount_AreEqual()
    {
        Assert.Equal(new SkillRequirement(CharacterSkill.Bows, 5), new SkillRequirement(CharacterSkill.Bows, 5));
        Assert.NotEqual(new SkillRequirement(CharacterSkill.Bows, 5), new SkillRequirement(CharacterSkill.Bows, 6));
    }
}
