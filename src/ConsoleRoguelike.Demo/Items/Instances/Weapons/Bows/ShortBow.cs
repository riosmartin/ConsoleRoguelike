using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;

public class ShortBow : BaseBow
{
    public ShortBow(Guid id, 
                    ItemCondition condition, 
                    ItemQuality quality) : base(id,
                                                condition, 
                                                quality,
                                                0.5f,
                                                22,
                                                60,
                                                26,
                                                6)
    {

    }
}