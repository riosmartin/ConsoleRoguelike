using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;

public class CrabBow : BaseBow
{
    public CrabBow(Guid id, 
                   ItemCondition condition, 
                   ItemQuality quality) : base(id,
                                               condition, 
                                               quality,
                                               1.6f,
                                               69,
                                               120,
                                               52,
                                               9)
    {

    }
}