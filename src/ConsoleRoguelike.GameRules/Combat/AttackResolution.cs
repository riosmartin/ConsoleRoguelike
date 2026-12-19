using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Combat;

public static class AttackResolution
{
    private const float CriticalDamageMultiplier = 1.5f;

    private static bool RollsChances(Attack attack) => attack.AttackType is AttackType.Melee or AttackType.Ranged;

    private static int GetAccuracy(Attack attack) => RollsChances(attack) ? Math.Clamp(attack.HitChance, 0, 100) : 100;

    private static float GetDodge(Attack attack, Character defender) => RollsChances(attack) ? Math.Clamp(defender.GetStat(CharacterStat.Dodge) * (1 + defender.GetStat(CharacterStat.DodgeMultiplier) / 100), 0, 100) : 0;

    private static int GetCritChance(Attack attack) => RollsChances(attack) ? Math.Clamp(attack.CritChance, 0, 100) : 0;

    private static bool Roll(float chance) => chance >= 100 || (chance > 0 && Rng.Float(0, 100) < chance);

    public static int GetDamageAfterResistance(Attackable defender, float damage, DamageType damageType)
    {
        if (damageType == DamageType.True) return (int)damage;
        float result = damageType switch
        {
            DamageType.True => damage,
            DamageType.Physical => damage / (1f + defender.GetResistance(Resistance.Physical) / 100f),
            DamageType.Magical => damage / (1f + defender.GetResistance(Resistance.Magical) / 100f),
            DamageType.Phantasmal => damage / (1f + defender.GetResistance(Resistance.Phantasmal) / 100f),
            _ => throw new Exception("Invalid Damage type detected"),
        };
        if (defender is Character character)
            result *= 1 - Math.Clamp(character.GetStat(CharacterStat.Resilience), 0, 100) / 100;
        return (int)result;
    }

    private static int GetDamage(Attack attack, Character defender, bool critical)
    {
        float scale = attack.BackstabMultiplier * (critical ? CriticalDamageMultiplier : 1);
        float damage = attack.Damage * scale;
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
