using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Combat;

public static class AttackResolution
{
    private const float CriticalDamageMultiplier = 1.5f;

    private static bool RollsChances(Attack attack) => attack.AttackType is AttackType.Melee or AttackType.Ranged;

    private static int GetAccuracy(Attack attack) => RollsChances(attack) ? Math.Clamp(attack.HitChance, 0, 100) : 100;

    private static int GetDodge(Attack attack, Character defender) => RollsChances(attack) ? Math.Clamp((int)defender.GetStat(CharacterStat.Dodge), 0, 100) : 0;

    private static int GetCritChance(Attack attack) => RollsChances(attack) ? Math.Clamp(attack.CritChance, 0, 100) : 0;

    private static bool Roll(int chance) => chance >= 100 || (chance > 0 && Rng.Int(1, 100) <= chance);

    public static int GetDamageAfterResistance(Attackable defender, int damage, DamageType damageType)
    {
        return damageType switch
        {
            DamageType.True => damage,
            DamageType.Physical => (int)(damage / (1f + defender.GetResistance(Resistance.Physical) / 100f)),
            DamageType.Magical => (int)(damage / (1f + defender.GetResistance(Resistance.Magical) / 100f)),
            DamageType.Phantasmal => (int)(damage / (1f + defender.GetResistance(Resistance.Phantasmal) / 100f)),
            _ => throw new Exception("Invalid Damage type detected"),
        };
    }

    private static int GetDamage(Attack attack, Character defender, bool critical)
    {
        int damage = critical ? (int)(attack.Damage * CriticalDamageMultiplier) : attack.Damage;
        return GetDamageAfterResistance(defender, damage, attack.DamageType);
    }

    public static AttackResult Resolve(Attack attack, Character defender)
    {
        if (!Roll(GetAccuracy(attack)))
            return AttackResult.Missed;
        if (Roll(GetDodge(attack, defender)))
            return AttackResult.Dodged;

        bool critical = Roll(GetCritChance(attack));
        return new AttackResult(AttackResultType.Hit, GetDamage(attack, defender, critical), critical);
    }

    public static AttackPrediction Predict(Attack attack, Character defender)
    {
        if (!defender.CanBeAttacked())
            return new AttackPrediction(0, 0, 0);

        double hit = GetAccuracy(attack) / 100d * (1 - GetDodge(attack, defender) / 100d);
        double crit = GetCritChance(attack) / 100d;
        return new AttackPrediction(hit * 100, hit * crit * 100, PredictDamage(attack, defender));
    }

    private static int PredictDamage(Attack attack, Character defender)
    {
        int damage = GetDamage(attack, defender, false);
        int hp = defender.GetResourceCurrentValue(CharacterResource.Hp);
        foreach (OnHitEffect effect in attack.OnHitEffects)
        {
            if (damage >= hp)
                break;
            damage += effect.GetPredictedDamage(defender);
        }
        return damage;
    }
}
