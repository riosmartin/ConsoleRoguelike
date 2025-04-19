using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class Rondel : BaseDagger
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Rondel(Guid id,
                  ItemCondition condition, 
                  ItemQuality quality) : base(id, 
                                              condition, 
                                              quality, 
                                              0.4f,
                                              19, 
                                              _bodyParts, 
                                              29,
                                              14)
    {

    }
}