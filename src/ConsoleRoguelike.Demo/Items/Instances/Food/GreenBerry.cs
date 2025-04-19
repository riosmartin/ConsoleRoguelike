using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class GreenBerry : BaseBerry
{
    public GreenBerry(Guid id,
                      ItemCondition condition,
                      ItemQuality quality) : base(id, condition, quality, CharacterResource.GreenMana)
    {

    }
}