namespace ConsoleRoguelike.GameRules.Combat;

public record AttackResult
{
    public int DamageDealt { get; }
    public AttackResultType Type { get; }

    public AttackResult(AttackResultType type, int damageDealt)
    {
        Type = type;
        DamageDealt = damageDealt;
    }

    public AttackResult(int damageDealt) : this (AttackResultType.Hit, damageDealt)
    {
        
    }
    public static AttackResult Dodged => new AttackResult(AttackResultType.Dodged, 0);
    public static AttackResult Blocked => new AttackResult(AttackResultType.Blocked, 0);
    public static AttackResult Ignored => new AttackResult(AttackResultType.Ignored, 0);
}