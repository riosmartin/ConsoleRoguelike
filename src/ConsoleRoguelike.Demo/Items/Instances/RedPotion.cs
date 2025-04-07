using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class RedPotion : BaseManaPotion
{
    public RedPotion(ItemCondition condition, ItemQuality quality) : base(condition, quality, CharacterResource.RedMana)
    {

    }
}