using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public class SurvivalSkillLevelingHandler : SkillLevelingHandler
{
    public void OnSkillLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag)
    {
        int delta = newValue - oldValue;
        character.AlterStat(CharacterStat.Digestion, delta * 0.25f, eventBag);
        character.AlterStat(CharacterStat.GatheringPower, delta, eventBag);
    }
}