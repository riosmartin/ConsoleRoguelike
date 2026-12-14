using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;

public class ApocalypseAbility : CharacterAbility
{
    public CharacterSkill ParentSkill => CharacterSkill.RedMagic;
    public int MinimumSkillRequired => 100;
}
