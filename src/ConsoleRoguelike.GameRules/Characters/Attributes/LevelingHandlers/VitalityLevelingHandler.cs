using ConsoleRoguelike.GameRules.Characters.Attributes.LevelingHandlers;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public class VitalityLevelingHandler : AttributeLevelingHandler
{

    public void OnAttributeLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag)
    {
        int delta = newValue - oldValue;
        //Stealth power bonus is derived as a % bonus in the Stealth associated actions screen.
        character.AlterResourceMaxValue(CharacterResource.Hp, delta , eventBag);
        character.AlterStat(CharacterStat.PoisonResistance, delta / 4f, eventBag);
        character.AlterStat(CharacterStat.DiseaseResistance, delta / 4f, eventBag);
        character.AlterStat(CharacterStat.BleedingResistance, delta / 4f, eventBag);
    }
}