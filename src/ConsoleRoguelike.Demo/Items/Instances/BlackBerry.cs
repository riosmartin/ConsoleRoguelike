using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class BlackBerry : BaseBerry
{
    public BlackBerry(int currentCondition, int quality) : base(currentCondition, quality, CharacterResource.BlackMana)
    {

    }
}