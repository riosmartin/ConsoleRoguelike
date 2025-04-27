using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public class CraftingSkillLevelingHandler : SkillLevelingHandler
{

    public void OnSkillLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag)
    {
        int delta = newValue - oldValue;
        character.AlterStat(CharacterStat.CraftingPower, delta, eventBag);
        character.AlterStat(CharacterStat.RepairPower, delta, eventBag);
        //Deconstruction efficiency
    }
}