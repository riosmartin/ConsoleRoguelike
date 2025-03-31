namespace ConsoleRoguelike.GameRules.Combat;

public class MeleeAttack
{
    public DamageType DamageType { get; private set; }
    public int Damage { get; private set; }
    public int SpCost { get; }

    public MeleeAttack(DamageType damageType, int damage, int spCost)
    {
        DamageType = damageType;
        Damage = damage;
        SpCost = spCost;
    }

    public Attack GetAttack()
    {
        return new Attack(AttackType.Melee, DamageType, Damage);
    }
}