using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Combat.OnHitEffects;

public interface OnHitEffect
{
    public void Apply(Character owner, Character target);
}