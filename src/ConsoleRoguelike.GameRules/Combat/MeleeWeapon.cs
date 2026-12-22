using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Combat;

public interface MeleeWeapon
{
    public WeaponCombatProfile ScaledProfile => new();
    public CharacterSkill CombatSkill { get; }
    public List<OnHitEffect> OnHitEffects { get; }
    public int GetHitChance(Humanoid attacker);
    public int GetCritChance(Humanoid attacker);
    public int GetMeleeDamage(Humanoid attacker);
    public Attack GetMeleeAttack(Humanoid attacker, Attackable defender);
    public void AlterMeleeDamage(int delta, EventBag eventBag);
    public void AddOnHitEffect(OnHitEffect onHitEffect);
    public void RemoveOnHitEffect(OnHitEffect onHitEffect);

}