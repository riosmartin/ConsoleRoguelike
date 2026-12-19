using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Skills.Abilities;

public class BlueManaCapacityAbility : PassiveAbility
{
    public CharacterSkill ParentSkill => CharacterSkill.BlueMagic;
    public int MinimumSkillRequired => 2;
    public IReadOnlyList<CharacterMutator> Mutations { get; } = Array.AsReadOnly<CharacterMutator>(new CharacterMutator[]
    {
        new MaxResourceValueMutator(CharacterResource.BlueMana, 2)
    });
}