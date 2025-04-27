using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public class PerceptionSkillLevelingHandler : SkillLevelingHandler
{

    public void OnSkillLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag)
    {
        int delta = newValue - oldValue;
        character.AlterStat(CharacterStat.StealthDetection, delta * 2, eventBag);
        character.AlterStat(CharacterStat.TrapDetection, delta * 2, eventBag);
        character.AlterStat(CharacterStat.VisionRange, delta, eventBag);
    }
}