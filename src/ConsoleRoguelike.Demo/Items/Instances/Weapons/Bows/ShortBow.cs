using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;

public class ShortBow : BaseBow
{
    public ShortBow(Guid id, 
                    ItemCondition condition, 
                    ItemQuality quality,
                    Material material) : base(id,
                                                condition, 
                                                quality,
                                                material,
                                                0.5f,
                                                22,
                                                60,
                                                26,
                                                6)
    {

    }
}