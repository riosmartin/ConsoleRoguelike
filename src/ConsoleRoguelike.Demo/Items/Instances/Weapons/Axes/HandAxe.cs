using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;

public class HandAxe : BaseAxe
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public HandAxe(Guid id, 
                   ItemCondition condition, 
                   ItemQuality quality) : base(id,
                                               condition, 
                                               quality, 
                                               1.2f,
                                               68,
                                               _bodyParts,
                                               56,
                                               32)
    {

    }
}