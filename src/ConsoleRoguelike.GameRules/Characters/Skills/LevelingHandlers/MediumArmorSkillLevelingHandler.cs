using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public class MediumArmorSkillLevelingHandler : SkillLevelingHandler
{
    public void OnSkillLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag)
    {
        int delta = newValue - oldValue;
        character.AlterStat(CharacterStat.PhysicalResistance, delta * 0.25f, eventBag);
        character.AlterStat(CharacterStat.Dodge, delta * 0.1f, eventBag);
    }
}
