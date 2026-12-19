using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public class CraftingProfessionSkillLevelingHandler : SkillLevelingHandler
{
    public void OnSkillLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag)
    {
        //Quality bonuses are specific to the recipe category and calculated by CraftingQuality.
    }
}