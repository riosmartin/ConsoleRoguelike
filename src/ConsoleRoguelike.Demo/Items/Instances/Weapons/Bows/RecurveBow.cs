using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;

public class RecurveBow : BaseBow
{
    public RecurveBow(Guid id, 
                      ItemCondition condition, 
                      ItemQuality quality,
                      Material material) : base(id,
                                                  condition, 
                                                  quality,
                                                  material,
                                                  0.8f,
                                                  34,
                                                  80,
                                                  34,
                                                  7)
    {

    }
}