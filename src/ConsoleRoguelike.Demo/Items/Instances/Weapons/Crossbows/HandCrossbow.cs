using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Crossbows;

public class HandCrossbow : BaseCrossbow
{
    public override bool IsTwoHanded => false;

    public HandCrossbow(Guid id,
                        ItemCondition condition,
                        ItemQuality quality,
                        Material material) : base(id,
                                                    condition,
                                                    quality,
                                                    material,                                                    1f,
                                                    43,
                                                    70,
                                                    30,
                                                    6)
    {

    }
}