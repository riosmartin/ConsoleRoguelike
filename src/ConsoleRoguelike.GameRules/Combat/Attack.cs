using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;

namespace ConsoleRoguelike.GameRules.Combat;

public class Attack
{
    public Character Attacker { get; }
    public AttackType AttackType { get; }
    public DamageType DamageType { get; }
    public int Damage { get; }
    public List<OnHitEffect> OnHitEffects { get; }

    public Attack(Character attacker, AttackType attackType, DamageType damageType, int damage, List<OnHitEffect> onHitEffects)
    {
        Attacker = attacker ?? throw new ArgumentNullException(nameof(attacker));
        AttackType = attackType;
        DamageType = damageType;
        Damage = damage;
        OnHitEffects = onHitEffects ?? throw new ArgumentNullException(nameof(onHitEffects));
    }

    public Attack(Character attacker, AttackType attackType, DamageType damageType, int damage) : this(attacker, attackType, damageType, damage, new List<OnHitEffect>())
    {

    }
}