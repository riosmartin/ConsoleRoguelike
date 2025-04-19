using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Potions;

public class RedPotion : BaseManaPotion
{
    public RedPotion(Guid id,
                     ItemCondition condition,
                     ItemQuality quality) : base(id, condition, quality, CharacterResource.RedMana)
    {

    }
}