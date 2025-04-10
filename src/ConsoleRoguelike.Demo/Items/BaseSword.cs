using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BaseSword : BaseMeleeWeapon
{
    public BaseSword(Guid id, 
                     ItemCondition condition, 
                     ItemQuality quality, 
                     float weight, 
                     int baseValue, 
                     BodyPart[] bodyParts,
                     int baseSpCost,
                     int meleeDamage) : base(id, ItemCategory.WeaponBladed, condition, quality, weight, baseValue, bodyParts, baseSpCost, meleeDamage)
    {

    }

    public override Attack GetMeleeAttack(Humanoid attacker, Attackable defender)
    {
        return new Attack(attacker, AttackType.Melee, DamageType.Physical, MeleeDamage);
    }

    public override int GetMeleeSpCost(Humanoid attacker)
    {
        return _baseSpCost;
    }
}