using ConsoleRoguelike.GameRules.Characters.Attributes.LevelingHandlers;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public class IntelligenceLevelingHandler : AttributeLevelingHandler
{

    public void OnAttributeLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag)
    {
        int delta = newValue - oldValue;
        //Crafting power bonus is derived as a % bonus in the crafting screen.
        //Spellcasting power bonus is derived as a % bonus in the spellcasting actions.
        character.AlterStat(CharacterStat.SkillLearning, delta, eventBag);
        character.AlterStat(CharacterStat.StealthDetection, delta, eventBag);
        character.AlterStat(CharacterStat.TrapDetection, delta, eventBag);
    }
}