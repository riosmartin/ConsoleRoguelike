namespace ConsoleRoguelike.GameRules.Characters.Buffs;

public class StealthBuff : Buff
{
    public Dictionary<Guid, int> LastRolls { get; }
    public List<Guid> DetectedBy { get; }

    public StealthBuff(Dictionary<Guid, int> lastRolls, List<Guid> detectedBy)
    {
        LastRolls = lastRolls;
        DetectedBy = detectedBy;
    }

    public StealthBuff() : this(new(), new()) { }
}