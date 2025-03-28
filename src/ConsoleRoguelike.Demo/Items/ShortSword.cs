using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.Demo.Items;

public class ShortSword : BaseEquipment, Item, MeleeWeapon
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };
    public int MeleeDamage { get; private set; }
    public override BodyPart[] BodyParts => _bodyParts;

    public ShortSword(int condition = 100) : base(Guid.NewGuid(), new ResourceI(condition, 100), 42, 2, 35)
    {
        MeleeDamage = 4;
    }

    public Attack GetMeleeAttack()
    {
        return new Attack(MeleeDamage);
    }
}