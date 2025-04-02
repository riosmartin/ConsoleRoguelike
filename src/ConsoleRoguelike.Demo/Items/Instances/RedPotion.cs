using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class RedPotion : BaseManaPotion
{
    public RedPotion(int currentCondition, int quality) : base(currentCondition, quality, CharacterResource.RedMana)
    {

    }
}