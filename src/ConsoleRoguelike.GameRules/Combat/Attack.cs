namespace ConsoleRoguelike.GameRules.Combat;

public class Attack
{
    public AttackType AttackType { get; private set; }
    public int Damage { get; private set; }

    public Attack(int damage)
    {
        Damage = damage;
        AttackType = AttackType.Melee;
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