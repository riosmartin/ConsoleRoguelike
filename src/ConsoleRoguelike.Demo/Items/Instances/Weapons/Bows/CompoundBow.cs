using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;

public class CompoundBow : BaseBow
{
    public CompoundBow(Guid id, 
                       ItemCondition condition, 
                       ItemQuality quality) : base(id,
                                                   condition, 
                                                   quality,
                                                   2.2f,
                                                   96,
                                                   140,
                                                   61,
                                                   10)
    {

    }
}