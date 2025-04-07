using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class BlueBerry : BaseBerry
{
    public BlueBerry(ItemCondition condition, ItemQuality quality) : base(condition, quality, CharacterResource.BlueMana)
    {

    }
}