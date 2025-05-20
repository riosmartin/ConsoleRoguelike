using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Crossbows;

public class Arbalest : BaseCrossbow
{
    public Arbalest(Guid id,
                    ItemCondition condition,
                    ItemQuality quality,
                    Material material) : base(id,
                                                condition,
                                                quality,
                                                material,
                                                6f,
                                                279,
                                                170,
                                                79,
                                                10)
    {

    }
}