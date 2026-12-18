namespace ConsoleRoguelike.GameRules.Combat;

/// <summary>
/// Probabilities in percentage points, and damage on a successful non-critical hit.
/// </summary>
public record AttackPrediction(double HitChance, double CritChance, int ExpectedDamage);
