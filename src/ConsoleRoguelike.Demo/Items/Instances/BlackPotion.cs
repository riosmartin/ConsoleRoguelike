using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class BlackPotion : BaseManaPotion
{
    public BlackPotion(ItemCondition condition, ItemQuality quality) : base(condition, quality, CharacterResource.BlackMana)
    {

    }
}