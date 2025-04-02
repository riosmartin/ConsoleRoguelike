using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class BlackPotion : BaseManaPotion
{
    public BlackPotion(int currentCondition, int quality) : base(currentCondition, quality, CharacterResource.BlackMana)
    {

    }
}