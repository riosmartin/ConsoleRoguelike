using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class GreenBerry : BaseBerry
{
    public GreenBerry(Guid id,
                      ItemCondition condition, 
                      ItemQuality quality) : base(id, condition, quality, CharacterResource.GreenMana)
    {

    }
}