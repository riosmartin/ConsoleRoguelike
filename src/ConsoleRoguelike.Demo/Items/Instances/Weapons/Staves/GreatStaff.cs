using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Staves;

public class GnarledStaff : BaseStaff
{
    public GnarledStaff(Guid id, 
                        ItemCondition condition, 
                        ItemQuality quality) : base(id, 
                                                    condition, 
                                                    quality, 
                                                    1.2f, 
                                                    20, 
                                                    100, 
                                                    16)
    {

    }
}