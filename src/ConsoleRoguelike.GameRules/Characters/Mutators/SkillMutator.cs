using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Mutators;

public class SkillMutator : CharacterMutator
{
    public CharacterSkill Skill { get; private set; }
    public float Value { get; private set; }

    public SkillMutator(CharacterSkill skill, float value)
    {
        if (value == 0)
            throw new ArgumentException($"Mutator value must be nonzero");
        Skill = skill;
        Value = value;
    }

    public void Mutate(Character character, EventBag eventBag)
    {
        character.AlterSkill(Skill, Value, eventBag);
    }

    public void Unmutate(Character character, EventBag eventBag)
    {
        character.AlterSkill(Skill, -Value, eventBag);
    }
}