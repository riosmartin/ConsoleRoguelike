namespace ConsoleRoguelike.GameRules.Characters.Skills;

public struct SkillRequirement
{
    public CharacterSkill Skill { get; private set; }
    public int RequiredAmount { get; private set; }

    public SkillRequirement(CharacterSkill skill, int requiredAmount)
    {
        Skill = skill;
        RequiredAmount = requiredAmount;
    }
}