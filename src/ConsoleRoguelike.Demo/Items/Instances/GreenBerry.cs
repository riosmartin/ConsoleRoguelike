using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class GreenBerry : BaseBerry
{
    public GreenBerry(int currentCondition, int quality) : base(currentCondition, quality, CharacterResource.GreenMana)
    {

    }
}