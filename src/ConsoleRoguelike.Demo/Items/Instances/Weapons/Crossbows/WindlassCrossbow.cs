using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Crossbows;

public class WindlassCrossbow : BaseCrossbow
{
    public WindlassCrossbow(Guid id,
                            ItemCondition condition,
                            ItemQuality quality) : base(id,
                                                        condition,
                                                        quality,
                                                        4.5f,
                                                        204,
                                                        150,
                                                        68,
                                                        9)
    {

    }
}