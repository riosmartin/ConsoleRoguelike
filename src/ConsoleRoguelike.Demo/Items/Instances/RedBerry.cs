using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class RedBerry : BaseBerry
{
    public RedBerry(int currentCondition, int quality) : base(currentCondition, quality, CharacterResource.RedMana)
    {

    }
}