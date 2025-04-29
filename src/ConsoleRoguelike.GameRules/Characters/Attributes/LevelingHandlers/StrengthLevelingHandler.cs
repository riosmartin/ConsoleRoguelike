using ConsoleRoguelike.GameRules.Characters.Attributes.LevelingHandlers;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public class StrengthLevelingHandler : AttributeLevelingHandler
{

    public void OnAttributeLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag)
    {
        int delta = newValue - oldValue;
        //Melee damage is factored on Melee Weapons
        character.AlterStat(CharacterStat.ThrowingPower, delta, eventBag);
        character.AlterStat(CharacterStat.CarryingCapacity, delta, eventBag);
    }
}