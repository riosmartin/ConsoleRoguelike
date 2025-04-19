using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class BlackBerry : BaseBerry
{
    public BlackBerry(Guid id,
                      ItemCondition condition,
                      ItemQuality quality) : base(id, condition, quality, CharacterResource.BlackMana)
    {

    }
}