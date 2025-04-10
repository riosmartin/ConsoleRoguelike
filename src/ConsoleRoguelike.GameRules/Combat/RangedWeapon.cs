using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;

namespace ConsoleRoguelike.GameRules.Combat;

public interface RangedWeapon
{
    public List<OnHitEffect> OnHitEffects { get; }
    public int RangedDamage { get; }
    public int GetRangedSpCost(Humanoid attacker);
    public Attack GetRangedAttack(Humanoid attacker, Attackable defender);
}