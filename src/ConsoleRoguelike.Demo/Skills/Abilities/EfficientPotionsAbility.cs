using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Skills.Abilities;

public class EfficientPotionsAbility : PassiveAbility
{
    public CharacterSkill ParentSkill => CharacterSkill.Alchemy;
    public int MinimumSkillRequired => 25;
    public IReadOnlyList<CharacterMutator> Mutations { get; } = new CharacterMutator[]
    {
        new StatMutator(CharacterStat.PotionEfficiency, 25)
    };
}