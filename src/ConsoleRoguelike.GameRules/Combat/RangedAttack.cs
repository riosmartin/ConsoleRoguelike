namespace ConsoleRoguelike.GameRules.Combat;

public class RangedAttack
{
    public int Damage { get; private set; }
    public int Range { get; private set; }
    public DamageType DamageType { get; private set; }
    public int SpCost { get; }

    public RangedAttack(int damage, int range, DamageType damageType, int spCost)
    {
        Damage = damage;
        Range = range;
        DamageType = damageType;
        SpCost = spCost;
    }

    public Attack GetAttack()
    {
        return new Attack(AttackType.Ranged, DamageType, Damage);
    }
}