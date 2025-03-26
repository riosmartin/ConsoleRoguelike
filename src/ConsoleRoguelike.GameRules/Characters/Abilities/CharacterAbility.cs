using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.GameRules.Characters.Abilities;

public interface CharacterAbility : Ability
{
    public CharacterSkill ParentSkill { get; }
    public int MinimumSkillRequired { get; }
}