using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Staves;

public class GnarledStaff : BaseStaff
{
    public GnarledStaff(Guid id, 
                        ItemCondition condition, 
                        ItemQuality quality,
                        Material material) : base(id, 
                                                    condition, 
                                                    quality, 
                                                    material,
                                                    1.2f, 
                                                    20, 
                                                    100, 
                                                    16)
    {

    }
}