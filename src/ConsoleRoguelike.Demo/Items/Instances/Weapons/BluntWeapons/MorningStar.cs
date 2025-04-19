using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class MorningStar : BaseBluntWeapon
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public MorningStar(Guid id, 
                       ItemCondition condition, 
                       ItemQuality quality) : base(id,
                                                   condition, 
                                                   quality, 
                                                   1.3f,
                                                   77, 
                                                   _bodyParts, 
                                                   73,
                                                   43)
    {

    }
}