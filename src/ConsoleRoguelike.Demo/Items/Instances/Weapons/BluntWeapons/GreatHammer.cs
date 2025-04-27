using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.BluntWeapons;

public class GreatHammer : BaseBluntWeapon
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public GreatHammer(Guid id,
                       ItemCondition condition,
                       ItemQuality quality) : base(id,
                                                   condition,
                                                   quality,
                                                   3f,
                                                   186,
                                                   _bodyParts,
                                                   150,
                                                   93)
    {

    }
}