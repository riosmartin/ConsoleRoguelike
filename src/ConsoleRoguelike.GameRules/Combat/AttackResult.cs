namespace ConsoleRoguelike.GameRules.Combat;

public record AttackResult
{
    public int DamageDealt { get; private set; }

    public AttackResult(int damageDealt)
    {
        DamageDealt = damageDealt;
    }
}