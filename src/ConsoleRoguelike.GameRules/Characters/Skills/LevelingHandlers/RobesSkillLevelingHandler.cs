using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public class RobesSkillLevelingHandler : SkillLevelingHandler
{
    public void OnSkillLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag)
    {
        int delta = newValue - oldValue;
        character.AlterStat(CharacterStat.ManaRegeneration, delta * 0.5f, eventBag);
        character.AlterStat(CharacterStat.MagicalResistance, delta * 0.2f, eventBag);
        character.AlterStat(CharacterStat.PhantasmalResistance, delta * 0.2f, eventBag);
    }
}
