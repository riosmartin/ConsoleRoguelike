using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.BluntWeapons;

public class GreatFlail : BaseBluntWeapon
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public GreatFlail(Guid id,
                      ItemCondition condition,
                      ItemQuality quality) : base(id,
                                                  condition,
                                                  quality,
                                                  4.2f,
                                                  271,
                                                  _bodyParts,
                                                  175,
                                                  113)
    {

    }
}