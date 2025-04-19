using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;

public class LochaberAxe : BaseAxe
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public LochaberAxe(Guid id, 
                       ItemCondition condition, 
                       ItemQuality quality) : base(id,
                                                   condition, 
                                                   quality, 
                                                   2.7f,
                                                   162,
                                                   _bodyParts,
                                                   140,
                                                   84)
    {

    }
}