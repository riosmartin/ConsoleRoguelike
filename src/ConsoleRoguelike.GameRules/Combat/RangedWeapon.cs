using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Combat;

public interface RangedWeapon
{
    public WeaponCombatProfile ScaledProfile => new();
    public CharacterSkill CombatSkill { get; }
    public Type AmmoType { get; }
    public List<OnHitEffect> OnHitEffects { get; }
    public int GetHitChance(Humanoid attacker, int distance);
    public int GetCritChance(Humanoid attacker);
    public int GetRangedDamage(Humanoid attacker);
    public int GetRange(Humanoid attacker);
    public Attack GetRangedAttack(Humanoid attacker, Attackable defender, int distance);
    public void AlterRangedDamage(int delta, EventBag eventBag);
    public void AlterRange(int delta, EventBag eventBag);
    public void AddOnHitEffect(OnHitEffect onHitEffect, EventBag eventBag);
    public void RemoveOnHitEffect(OnHitEffect onHitEffect, EventBag eventBag);
}
