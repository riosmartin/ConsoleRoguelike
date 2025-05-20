using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;

public class LongBow : BaseBow
{
    public LongBow(Guid id, 
                   ItemCondition condition, 
                   ItemQuality quality,
                   Material material) : base(id,
                                               condition, 
                                               quality,
                                               material,
                                               1.1f,
                                               47,
                                               100,
                                               43,
                                               8)
    {

    }
}