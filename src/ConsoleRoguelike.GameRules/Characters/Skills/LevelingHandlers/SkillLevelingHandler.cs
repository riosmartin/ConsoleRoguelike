using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public interface SkillLevelingHandler
{
    public void OnSkillLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag);

}