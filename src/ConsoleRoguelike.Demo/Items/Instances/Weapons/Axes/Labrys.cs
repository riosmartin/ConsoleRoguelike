using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;

public class Labrys : BaseAxe
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Labrys(Guid id, 
                  ItemCondition condition, 
                  ItemQuality quality) : base(id,
                                              condition, 
                                              quality, 
                                              3.5f,
                                              219,
                                              _bodyParts,
                                              160,
                                              100)
    {

    }
}