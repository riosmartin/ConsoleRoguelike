using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class ShortSword : BaseEquipment, Item, MeleeWeapon
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };
    public int MeleeDamage { get; private set; }
    public override BodyPart[] BodyParts => _bodyParts;

    public ShortSword(int condition, int quality) : base(Guid.NewGuid(), ItemCategory.WeaponBladed, new ResourceI(condition, 100), quality, 2, 35)
    {
        MeleeDamage = 4;
    }

    public Attack GetMeleeAttack()
    {
        return new Attack(MeleeDamage, DamageType.Physical);
    }
}