using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class BlackBerry : BaseBerry
{
    public BlackBerry(ItemCondition condition, ItemQuality quality) : base(condition, quality, CharacterResource.BlackMana)
    {

    }
}