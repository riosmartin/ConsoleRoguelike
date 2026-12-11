using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public class PerceptionSkillLevelingHandler : SkillLevelingHandler
{
    private const float VisionRangePerLevel = BaseCharacter.BaseVisionRange * 0.01f;

    public void OnSkillLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag)
    {
        int delta = newValue - oldValue;
        character.AlterStat(CharacterStat.StealthDetection, delta, eventBag);
        character.AlterStat(CharacterStat.TrapDetection, delta, eventBag);
        character.AlterStat(CharacterStat.VisionRange, delta * VisionRangePerLevel, eventBag);
    }
}