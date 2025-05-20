using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Crossbows;

public class LeverCrossbow : BaseCrossbow
{
    public LeverCrossbow(Guid id,
                         ItemCondition condition,
                         ItemQuality quality,
                         Material material) : base(id,
                                                     condition,
                                                     quality,
                                                     material,
                                                     2.7f,
                                                     120,
                                                     110,
                                                     49,
                                                     8)
    {

    }
}