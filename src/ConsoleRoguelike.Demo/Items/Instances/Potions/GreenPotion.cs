using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Potions;

public class GreenPotion : BaseManaPotion
{
    public GreenPotion(Guid id,
                       ItemCondition condition,
                       ItemQuality quality) : base(id, condition, quality, CharacterResource.GreenMana)
    {

    }
}