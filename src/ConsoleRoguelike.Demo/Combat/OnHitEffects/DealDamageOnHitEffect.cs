using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Combat.OnHitEffects;

public class DealDamageOnHitEffect : OnHitEffect
{
    public DamageType DamageType { get; }
    public float Damage { get; }

    public DealDamageOnHitEffect(DamageType damageType, float damage)
    {
        DamageType = damageType;
        Damage = damage;
    }

    public void Apply(Character owner, TileInhabitant target, World world, EventBag eventBag)
    {
        if (!target.CanBeAttacked())
            return;

        Attack attack = new Attack(owner, AttackType.OnHit, DamageType, Damage, int.MaxValue, 0, null);
        int eventIndex = eventBag.Events.Count;
        AttackResult attackResult = target.ReceiveAttack(attack, world, eventBag);
        eventBag.InsertEvent(new DealDamageOnHitEffectEvent(owner, target, attackResult, this), eventIndex);
    }

    public int GetPredictedDamage(Attackable target)
    {
        return AttackResolution.GetDamageAfterResistance(target, Damage, DamageType);
    }
}
