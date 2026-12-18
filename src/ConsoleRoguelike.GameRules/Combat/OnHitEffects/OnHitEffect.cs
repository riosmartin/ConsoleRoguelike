using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Combat.OnHitEffects;

public interface OnHitEffect
{
    public void Apply(Character owner, TileInhabitant target, World world, EventBag eventBag);
    public int GetPredictedDamage(Attackable target) => 0;
}
