using ConsoleRoguelike.Application.Shared;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Application.Screens.Skills;

public class SkillWithAbilities : Parent<CharacterAbility>
{
    public CharacterSkill Skill { get; private set; }
    public List<CharacterAbility> Children { get; private set; }

    public SkillWithAbilities(CharacterSkill skill, List<CharacterAbility> children)
    {
        Skill = skill;
        Children = children ?? throw new ArgumentNullException(nameof(children));
    }
}