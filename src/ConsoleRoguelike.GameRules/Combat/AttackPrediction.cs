namespace ConsoleRoguelike.GameRules.Combat;

/// <summary>
/// Probabilities in percentage points, and damage on a successful non-critical hit.
/// </summary>
public record AttackPrediction(double HitChance, double CritChance, int ExpectedDamage)
{
    public double ParryChance { get; init; }
    public double BlockChance { get; init; }
    public int BlockedDamage { get; init; }
    public int CriticalDamage { get; init; }
}
