using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;

public class LightCrossbow : BaseCrossbow
{
    public LightCrossbow(Guid id, 
                         ItemCondition condition, 
                         ItemQuality quality) : base(id,
                                                     condition, 
                                                     quality,
                                                     2.1f,
                                                     91,
                                                     90,
                                                     39,
                                                     8)
    {

    }
}