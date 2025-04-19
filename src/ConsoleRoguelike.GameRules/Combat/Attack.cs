using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;

namespace ConsoleRoguelike.GameRules.Combat;

public class Attack
{
    public Character Attacker { get; }
    public AttackType AttackType { get; }
    public DamageType DamageType { get; }
    public int Damage { get; }
    public int HitChance { get; }
    public int CritChance { get; }
    public List<OnHitEffect> OnHitEffects { get; }

    public Attack(Character attacker, AttackType attackType, DamageType damageType, int damage, int hitChance, int critChance, List<OnHitEffect> onHitEffects)
    {
        Attacker = attacker ?? throw new ArgumentNullException(nameof(attacker));
        AttackType = attackType;
        DamageType = damageType;
        Damage = damage;
        HitChance = hitChance;
        CritChance = critChance;
        OnHitEffects = onHitEffects ?? new List<OnHitEffect>();
    }
}