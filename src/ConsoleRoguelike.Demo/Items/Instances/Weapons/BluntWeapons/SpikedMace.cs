using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.BluntWeapons;

public class SpikedMace : BaseBluntWeapon
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public SpikedMace(Guid id,
                      ItemCondition condition,
                      ItemQuality quality) : base(id,
                                                  condition,
                                                  quality,
                                                  1.4f,
                                                  83,
                                                  _bodyParts,
                                                  78,
                                                  46)
    {

    }
}