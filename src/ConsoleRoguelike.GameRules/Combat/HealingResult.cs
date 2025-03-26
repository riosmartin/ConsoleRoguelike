namespace ConsoleRoguelike.GameRules.Combat;

public record HealingResult
{
    public int HealingApplied { get; private set; }

    public HealingResult(int healingApplied)
    {
        HealingApplied = healingApplied;
    }
}