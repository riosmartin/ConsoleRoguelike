using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Crossbows;

public class LeverCrossbow : BaseCrossbow
{
    public LeverCrossbow(Guid id,
                         ItemCondition condition,
                         ItemQuality quality) : base(id,
                                                     condition,
                                                     quality,
                                                     2.7f,
                                                     120,
                                                     110,
                                                     49,
                                                     8)
    {

    }
}