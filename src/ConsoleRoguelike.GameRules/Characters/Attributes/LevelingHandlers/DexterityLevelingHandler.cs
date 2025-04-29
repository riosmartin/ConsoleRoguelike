using ConsoleRoguelike.GameRules.Characters.Attributes.LevelingHandlers;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public class DexterityLevelingHandler : AttributeLevelingHandler
{

    public void OnAttributeLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag)
    {
        int delta = newValue - oldValue;
        //Crafting power bonus is derived as a % bonus in the crafting screen.
        //Legerdemain power bonus is derived as a % bonus in the Legerdemain associated actions.
        character.AlterStat(CharacterStat.MeleeHit, delta, eventBag);
        character.AlterStat(CharacterStat.RangedHit, delta, eventBag);
        character.AlterStat(CharacterStat.ThrowingPrecision, delta, eventBag);
    }
}