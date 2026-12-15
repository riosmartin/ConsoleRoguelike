using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.BluntWeapons;

public class GreatHammer : BaseBluntWeapon
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand };
    public override bool IsTwoHanded => true;

    public GreatHammer(Guid id,
                       ItemCondition condition,
                       ItemQuality quality, 
                       Material material) : base(id,
                                                   condition,
                                                   quality,
                                                   material,
                                                   3f,
                                                   186,
                                                   _bodyParts,
                                                   150,
                                                   93)
    {

    }
}