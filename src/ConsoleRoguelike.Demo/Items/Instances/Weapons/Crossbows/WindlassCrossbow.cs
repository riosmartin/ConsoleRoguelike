using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Crossbows;

public class WindlassCrossbow : BaseCrossbow
{
    public WindlassCrossbow(Guid id,
                            ItemCondition condition,
                            ItemQuality quality,
                            Material material) : base(id,
                                                        condition,
                                                        quality,
                                                        material,
                                                        4.5f,
                                                        204,
                                                        150,
                                                        68,
                                                        9)
    {

    }
}