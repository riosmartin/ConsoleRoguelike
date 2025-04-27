using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public class PersuasionSkillLevelingHandler : SkillLevelingHandler
{

    public void OnSkillLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag)
    {
        int delta = newValue - oldValue;
        character.AlterStat(CharacterStat.Bartering, delta, eventBag);
    }
}