using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

public class BlueMagicSkillLevelingHandler : SkillLevelingHandler
{

    public void OnSkillLevelChanged(int oldValue, int newValue, Character character, EventBag eventBag)
    {
        int delta = newValue - oldValue;
        character.AlterStat(CharacterStat.BlueSpellpower, delta, eventBag);
        character.AlterResourceMaxValue(CharacterResource.BlueMana, delta, eventBag);
    }
}