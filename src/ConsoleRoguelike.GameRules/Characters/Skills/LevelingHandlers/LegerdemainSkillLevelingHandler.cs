using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public class LegerdemainSkillLevelingHandler : SkillLevelingHandler
{

    public void OnSkillLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag)
    {
        int delta = newValue - oldValue;
        character.AlterStat(CharacterStat.Lockpicking, delta, eventBag);
        character.AlterStat(CharacterStat.Stealing, delta, eventBag);
        character.AlterStat(CharacterStat.Stealth, delta, eventBag);
        character.AlterStat(CharacterStat.TrapDisarming, delta, eventBag);
    }
}