using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;

public class LongBow : BaseBow
{
    public LongBow(Guid id, 
                   ItemCondition condition, 
                   ItemQuality quality) : base(id,
                                               condition, 
                                               quality,
                                               1.1f,
                                               47,
                                               100,
                                               43,
                                               8)
    {

    }
}