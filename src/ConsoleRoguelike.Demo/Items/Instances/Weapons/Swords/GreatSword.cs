using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class GreatSword : BaseSword
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public GreatSword(Guid id,
                      ItemCondition condition, 
                      ItemQuality quality) : base(id, 
                                                  condition,
                                                  quality,
                                                  2.4f,
                                                  142,
                                                  _bodyParts,
                                                  120,
                                                  72)
    {

    }
}