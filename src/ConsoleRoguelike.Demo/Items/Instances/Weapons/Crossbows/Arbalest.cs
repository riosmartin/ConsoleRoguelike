using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Crossbows;

public class Arbalest : BaseCrossbow
{
    public Arbalest(Guid id,
                    ItemCondition condition,
                    ItemQuality quality) : base(id,
                                                condition,
                                                quality,
                                                6f,
                                                279,
                                                170,
                                                79,
                                                10)
    {

    }
}