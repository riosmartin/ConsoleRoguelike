using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.BluntWeapons;

public class Mace : BaseBluntWeapon
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Mace(Guid id,
                ItemCondition condition,
                ItemQuality quality,
                Material material) : base(id,
                                            condition,
                                            quality,
                                            material,
                                            1.2f,
                                            69,
                                            _bodyParts,
                                            66,
                                            38)
    {

    }
}