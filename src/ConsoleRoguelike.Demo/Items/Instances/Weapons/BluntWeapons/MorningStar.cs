using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.BluntWeapons;

public class MorningStar : BaseBluntWeapon
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public MorningStar(Guid id,
                       ItemCondition condition,
                       ItemQuality quality,
                       Material material) : base(id,
                                                   condition,
                                                   quality,
                                                   material,
                                                   1.3f,
                                                   77,
                                                   _bodyParts,
                                                   73,
                                                   43)
    {

    }
}