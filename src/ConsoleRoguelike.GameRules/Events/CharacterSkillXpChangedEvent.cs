using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterSkillXpChangedEvent : Event
{
    public Character Character { get; }
    public CharacterSkill Skill { get; }
    public int Delta { get; }
    public int NewValue { get; }

    public CharacterSkillXpChangedEvent(Character character, CharacterSkill skill, int delta, int newValue)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Skill = skill;
        Delta = delta;
        NewValue = newValue;
    }
}