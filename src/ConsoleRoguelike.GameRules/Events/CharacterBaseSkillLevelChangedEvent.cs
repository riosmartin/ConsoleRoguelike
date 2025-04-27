using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterBaseSkillLevelChangedEvent : Event
{
    public Character Character { get; }
    public CharacterSkill Skill { get; }
    public int NewValue { get; }

    public CharacterBaseSkillLevelChangedEvent(Character character, CharacterSkill skill, int newValue)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Skill = skill;
        NewValue = newValue;
    }
}