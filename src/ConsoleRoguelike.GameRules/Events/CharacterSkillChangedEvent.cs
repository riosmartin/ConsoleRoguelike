using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterSkillChangedEvent : Event
{
    public Character Character { get; }
    public CharacterSkill Skill { get; }
    public int Delta { get; }

    public CharacterSkillChangedEvent(Character character, CharacterSkill skill, int delta)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Skill = skill;
        Delta = delta;
    }
}