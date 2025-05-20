using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;

public class CrabBow : BaseBow
{
    public CrabBow(Guid id, 
                   ItemCondition condition, 
                   ItemQuality quality,
                   Material material) : base(id,
                                               condition, 
                                               quality,
                                               material,
                                               1.6f,
                                               69,
                                               120,
                                               52,
                                               9)
    {

    }
}