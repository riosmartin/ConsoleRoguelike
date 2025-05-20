using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Crossbows;

public class LightCrossbow : BaseCrossbow
{
    public LightCrossbow(Guid id,
                         ItemCondition condition,
                         ItemQuality quality,
                         Material material) : base(id,
                                                     condition,
                                                     quality,
                                                     material,
                                                     2.1f,
                                                     91,
                                                     90,
                                                     39,
                                                     8)
    {

    }
}