using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class ShortSword : BaseSword
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public ShortSword(Guid id, 
                      ItemCondition condition, 
                      ItemQuality quality) : base(id, 
                                                  condition, 
                                                  quality, 
                                                  1.1f, 
                                                  61, 
                                                  _bodyParts, 
                                                  45,
                                                  25)
    {

    }
}