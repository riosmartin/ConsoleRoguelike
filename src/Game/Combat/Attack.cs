namespace GameRules.Combat;

public class Attack
{
    public int Damage { get; private set; }

    public Attack(int damage)
    {
        Damage = damage;
    }
}