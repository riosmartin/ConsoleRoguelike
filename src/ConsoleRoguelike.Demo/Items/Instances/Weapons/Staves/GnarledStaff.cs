using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Staves;

public class GreatStaff : BaseStaff
{
    public GreatStaff(Guid id, 
                      ItemCondition condition, 
                      ItemQuality quality) : base(id, 
                                                  condition, 
                                                  quality, 
                                                  1.5f, 
                                                  40, 
                                                  120, 
                                                  20)
    {

    }
}