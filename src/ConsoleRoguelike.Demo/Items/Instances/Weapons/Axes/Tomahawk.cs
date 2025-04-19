using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;

public class Tomahawk : BaseAxe
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Tomahawk(Guid id, 
                    ItemCondition condition, 
                    ItemQuality quality) : base(id,
                                                condition, 
                                                quality, 
                                                0.9f,
                                                50, 
                                                _bodyParts, 
                                                50,
                                                28)
    {

    }
}