using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public class SneakingSkillLevelingHandler : SkillLevelingHandler
{

    public void OnSkillLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag)
    {
        int delta = newValue - oldValue;
        character.AlterStat(CharacterStat.Stealth, delta, eventBag);
        character.AlterStat(CharacterStat.StealthDetection, delta, eventBag);
        character.AlterStat(CharacterStat.BackstabPower, delta, eventBag);
        character.AlterStat(CharacterStat.TrapDetection, delta, eventBag);
        character.AlterStat(CharacterStat.Stealing, delta, eventBag);
    }
}