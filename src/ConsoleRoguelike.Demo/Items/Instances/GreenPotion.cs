using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class GreenPotion : BaseManaPotion
{
    public GreenPotion(ItemCondition condition, ItemQuality quality) : base(condition, quality, CharacterResource.GreenMana)
    {

    }
}