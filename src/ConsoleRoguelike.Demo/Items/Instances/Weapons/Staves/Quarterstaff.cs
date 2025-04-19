using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Staves;

public class Quarterstaff : BaseStaff
{
    public Quarterstaff(Guid id, 
                        ItemCondition condition, 
                        ItemQuality quality) : base(id, 
                                                    condition, 
                                                    quality, 
                                                    0.9f, 
                                                    14, 
                                                    80, 
                                                    12)
    {

    }
}