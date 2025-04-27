using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.BluntWeapons;

public class WarHammer : BaseBluntWeapon
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public WarHammer(Guid id,
                     ItemCondition condition,
                     ItemQuality quality) : base(id,
                                                 condition,
                                                 quality,
                                                 1.6f,
                                                 95,
                                                 _bodyParts,
                                                 86,
                                                 51)
    {

    }
}