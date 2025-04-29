using ConsoleRoguelike.GameRules.Characters.Attributes.LevelingHandlers;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public class AgilityLevelingHandler : AttributeLevelingHandler
{

    public void OnAttributeLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag)
    {
        int delta = newValue - oldValue;
        //Stealth power bonus is derived as a % bonus in the Stealth associated actions screen.
        character.AlterResourceMaxValue(CharacterResource.Sp, delta , eventBag);
        character.AlterStat(CharacterStat.Dodge, delta, eventBag);
        character.AlterStat(CharacterStat.TrapAvoiding, delta, eventBag);
    }
}