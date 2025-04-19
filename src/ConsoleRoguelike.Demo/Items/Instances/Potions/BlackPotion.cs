using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Potions;

public class BlackPotion : BaseManaPotion
{
    public BlackPotion(Guid id,
                       ItemCondition condition,
                       ItemQuality quality) : base(id, condition, quality, CharacterResource.BlackMana)
    {

    }
}