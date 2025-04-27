using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Crossbows;

public class HandCrossbow : BaseCrossbow
{
    public HandCrossbow(Guid id,
                        ItemCondition condition,
                        ItemQuality quality) : base(id,
                                                    condition,
                                                    quality,
                                                    1f,
                                                    43,
                                                    70,
                                                    30,
                                                    6)
    {

    }
}