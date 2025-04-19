using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;

public class RecurveBow : BaseBow
{
    public RecurveBow(Guid id, 
                      ItemCondition condition, 
                      ItemQuality quality) : base(id,
                                                  condition, 
                                                  quality,
                                                  0.8f,
                                                  34,
                                                  80,
                                                  34,
                                                  7)
    {

    }
}