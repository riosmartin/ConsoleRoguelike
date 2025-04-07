using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class BluePotion : BaseManaPotion
{
    public BluePotion(ItemCondition condition, ItemQuality quality) : base(condition, quality, CharacterResource.BlueMana)
    {

    }
}