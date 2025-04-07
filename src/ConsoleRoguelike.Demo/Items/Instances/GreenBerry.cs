using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class GreenBerry : BaseBerry
{
    public GreenBerry(ItemCondition condition, ItemQuality quality) : base(condition, quality, CharacterResource.GreenMana)
    {

    }
}