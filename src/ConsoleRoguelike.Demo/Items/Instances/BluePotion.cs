using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class BluePotion : BaseManaPotion
{
    public BluePotion(int currentCondition, int quality) : base(currentCondition, quality, CharacterResource.BlueMana)
    {

    }
}