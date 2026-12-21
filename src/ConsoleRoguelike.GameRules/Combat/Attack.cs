using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.GameRules.Combat;

public class Attack
{
    public Character Attacker { get; }
    public AttackType AttackType { get; }
    public DamageType DamageType { get; }
    public float Damage { get; }
    public WeaponCombatProfile Profile { get; init; } = new();
    public int HitChance { get; internal set; }
    public int CritChance { get; internal set; }
    public float BackstabMultiplier { get; set; } = 1;
    public List<OnHitEffect> OnHitEffects { get; }
    public CharacterSkill? TrainingSkill { get; internal set; }
    public bool IsDualWielded { get; internal set; }

    public Attack(Character attacker, AttackType attackType, DamageType damageType, float damage, int hitChance, int critChance, List<OnHitEffect> onHitEffects)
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
