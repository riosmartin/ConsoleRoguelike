namespace ConsoleRoguelike.GameRules.Combat;

public class Attack
{
    public AttackType AttackType { get; private set; }
    public DamageType DamageType { get; private set; }
    public int Damage { get; private set; }

    public Attack(int damage, DamageType damageType)
    {
        Damage = damage;
        AttackType = AttackType.Melee;
        DamageType = damageType;
    }

    public void AddAttack(Attack attack)
    {
        Damage += attack.Damage;
    }

    public void MultiplyDamage(float factor)
    {
        Damage = (int) (Damage * factor);
    }
}