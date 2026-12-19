using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Skills.Abilities;

public class RedManaCapacityAbility : PassiveAbility
{
    public CharacterSkill ParentSkill => CharacterSkill.RedMagic;
    public int MinimumSkillRequired => 10;
    public IReadOnlyList<CharacterMutator> Mutations { get; } = Array.AsReadOnly<CharacterMutator>(new CharacterMutator[]
    {
        new MaxResourceValueMutator(CharacterResource.RedMana, 5)
    });
}