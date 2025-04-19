using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class RedBerry : BaseBerry
{
    public RedBerry(Guid id,
                    ItemCondition condition,
                    ItemQuality quality) : base(id, condition, quality, CharacterResource.RedMana)
    {

    }
}