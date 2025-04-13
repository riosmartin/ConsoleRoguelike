using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Mutators;

public class BonusSkillMutator : CharacterMutator
{
    public CharacterSkill Skill { get; private set; }
    public int Value { get; private set; }

    public BonusSkillMutator(CharacterSkill skill, int value)
    {
        if (value == 0)
            throw new ArgumentException($"Mutator value must be nonzero");
        Skill = skill;
        Value = value;
    }

    public void Mutate(Character character, EventBag eventBag)
    {
        character.AlterBonusSkill(Skill, Value, eventBag);
    }

    public void Unmutate(Character character, EventBag eventBag)
    {
        character.AlterBonusSkill(Skill, -Value, eventBag);
    }
}