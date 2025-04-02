using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class GreenPotion : BaseManaPotion
{
    public GreenPotion(int currentCondition, int quality) : base(currentCondition, quality, CharacterResource.GreenMana)
    {

    }
}