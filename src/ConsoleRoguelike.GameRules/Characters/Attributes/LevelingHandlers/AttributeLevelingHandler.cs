using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Attributes.LevelingHandlers;

public interface AttributeLevelingHandler
{
    public void OnAttributeLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag);

}