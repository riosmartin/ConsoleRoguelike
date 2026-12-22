namespace ConsoleRoguelike.GameRules.Combat;

public record AttackResult
{
    public int DamageAbsorbed { get; init; }
    public int DamageDealt { get; }
    public AttackResultType Type { get; }
    public bool IsCritical { get; }

    public AttackResult(AttackResultType type, int damageDealt, bool isCritical, int damageAbsorbed)
    {
        Type = type;
        DamageDealt = damageDealt;
        IsCritical = isCritical;
        DamageAbsorbed = damageAbsorbed;
    }

    public AttackResult(AttackResultType type, int damageDealt, bool isCritical) : this(type, damageDealt, isCritical, 0)
    {
    }

    public AttackResult(AttackResultType type, int damageDealt) : this(type, damageDealt, false)
    {

    }

    public AttackResult(int damageDealt) : this (AttackResultType.Hit, damageDealt)
    {
        
    }
    public static AttackResult Dodged => new AttackResult(AttackResultType.Dodged, 0);
    public static AttackResult Missed => new AttackResult(AttackResultType.Missed, 0);
    public static AttackResult Blocked => new AttackResult(AttackResultType.Blocked, 0);
    public static AttackResult Ignored => new AttackResult(AttackResultType.Ignored, 0);
}
