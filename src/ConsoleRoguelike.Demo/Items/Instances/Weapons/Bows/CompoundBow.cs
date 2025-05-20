using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;

public class CompoundBow : BaseBow
{
    public CompoundBow(Guid id, 
                       ItemCondition condition, 
                       ItemQuality quality,
                       Material material) : base(id,
                                                   condition, 
                                                   quality,
                                                   material,
                                                   2.2f,
                                                   96,
                                                   140,
                                                   61,
                                                   10)
    {

    }
}