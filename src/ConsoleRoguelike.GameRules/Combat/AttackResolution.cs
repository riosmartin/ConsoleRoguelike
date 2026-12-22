using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Buffs;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Combat;

public static class AttackResolution
{
    private static bool RollsChances(Attack attack) => attack.AttackType is AttackType.Melee or AttackType.Ranged;

    private static float EffectiveDodge(Character defender) =>
        defender.GetStat(CharacterStat.Dodge) * (1 + defender.GetStat(CharacterStat.DodgeMultiplier) / 100);

    private static float GetAccuracy(Attack attack, Character defender)
    {
        if (!RollsChances(attack))
            return 100;
        float chance = attack.HitChance + Math.Max(0, -EffectiveDodge(defender));
        if (attack.Attacker.GetBuff<ParryBuff>() is { Deferred: false })
            chance += 15;
        chance = Math.Clamp(chance, 0, 100);
        if (attack.Attacker.GetBuff<StaggerBuff>() is { Deferred: false })
            chance *= 0.5f;
        return chance;
    }

    private static float GetDodge(Attack attack, Character defender) =>
        RollsChances(attack) ? Math.Clamp(EffectiveDodge(defender), 0, 100) : 0;

    private static float GetCritChance(Attack attack) => RollsChances(attack)
        ? Math.Clamp(attack.CritChance + (attack.Attacker.GetBuff<ParryBuff>() is { Deferred: false } ? 15 : 0), 0, 100) : 0;

    private static float GetParry(Attack attack, Character defender) => attack.AttackType == AttackType.Melee
        ? Math.Clamp(defender.GetStat(CharacterStat.Parry), 0, 100) : 0;

    private static Shield GetShield(Character defender) =>
        defender is Humanoid humanoid ? humanoid.GetEquipment(BodyPart.OffHand) as Shield : null;

    private static float GetBlock(Attack attack, Character defender, Shield shield) =>
        RollsChances(attack) && shield != null
            ? Math.Clamp(shield.BlockChance + defender.GetStat(CharacterStat.ShieldBlock)
                + (attack.AttackType == AttackType.Ranged ? shield.RangedBlockBonus : 0), 0, 60)
            : 0;

    private static bool Roll(float chance) => chance >= 100 || (chance > 0 && Rng.Float(0, 100) < chance);

    public static int GetDamageAfterResistance(Attackable defender, float damage, DamageType damageType, float penetration = 0)
    {
        if (damageType == DamageType.True) return (int)damage;
        float physical = defender.GetResistance(Resistance.Physical);
        if (physical > 0)
            physical *= 1 - Math.Clamp(penetration, 0, 100) / 100;
        float result = damageType switch
        {
            DamageType.Physical => damage / (1f + physical / 100f),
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
        float criticalBonus = Math.Max(0, 0.5f + attack.Profile.CriticalDamage / 100)
            * (1 - Math.Clamp(defender.GetStat(CharacterStat.CriticalProtection), 0, 60) / 100);
        float scale = attack.BackstabMultiplier * (critical ? 1 + criticalBonus : 1);
        return GetDamageAfterResistance(defender, attack.Damage * scale, attack.DamageType,
            attack.Profile.Penetration + attack.Attacker.GetStat(CharacterStat.ArmorPenetration));
    }

    private static int BlockedDamage(int damage, Shield shield) =>
        (int)(damage * (1 - Math.Clamp(shield.Absorption, 0, 100) / 100));

    public static AttackResult Resolve(Attack attack, Character defender)
    {
        if (!Roll(GetAccuracy(attack, defender)))
            return AttackResult.Missed;
        if (Roll(GetDodge(attack, defender)))
            return AttackResult.Dodged;
        if (Roll(GetParry(attack, defender)))
            return new AttackResult(AttackResultType.Parried, 0);
        Shield shield = GetShield(defender);
        if (Roll(GetBlock(attack, defender, shield)))
        {
            int damage = GetDamage(attack, defender, false);
            int remaining = BlockedDamage(damage, shield);
            return new AttackResult(AttackResultType.Blocked, remaining, false, damage - remaining);
        }

        bool critical = Roll(GetCritChance(attack));
        return new AttackResult(AttackResultType.Hit, GetDamage(attack, defender, critical), critical);
    }

    public static AttackPrediction Predict(Attack attack, Character defender)
    {
        if (!defender.CanBeAttacked())
            return new AttackPrediction(0, 0, 0);

        double hit = GetAccuracy(attack, defender) / 100d * (1 - GetDodge(attack, defender) / 100d);
        double parry = GetParry(attack, defender) / 100d;
        Shield shield = GetShield(defender);
        double block = GetBlock(attack, defender, shield) / 100d;
        double unblocked = hit * (1 - parry) * (1 - block);
        return new AttackPrediction(unblocked * 100, unblocked * GetCritChance(attack), PredictDamage(attack, defender))
        {
            ParryChance = hit * parry * 100,
            BlockChance = hit * (1 - parry) * block * 100,
            BlockedDamage = shield == null ? 0 : BlockedDamage(GetDamage(attack, defender, false), shield),
            CriticalDamage = GetDamage(attack, defender, true)
        };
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
