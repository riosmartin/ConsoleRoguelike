namespace ConsoleRoguelike.GameRules.Combat;

public record WeaponCombatProfile(float Accuracy = 0, float CriticalChance = 0, float CriticalDamage = 0,
    float Penetration = 0, float Bleed = 0, float Stun = 0, float Stagger = 0, float Hamstring = 0)
{
    public WeaponCombatProfile Scale(float multiplier) => new(Accuracy * multiplier, CriticalChance * multiplier,
        CriticalDamage * multiplier, Penetration * multiplier, Bleed * multiplier, Stun * multiplier,
        Stagger * multiplier, Hamstring * multiplier);
}
