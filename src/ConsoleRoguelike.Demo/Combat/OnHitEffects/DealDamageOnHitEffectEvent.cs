using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.Demo.Combat.OnHitEffects;

public record DealDamageOnHitEffectEvent : Event
{
    public Character Attacker { get; }
    public TileInhabitant Defender { get; }
    public AttackResult AttackResult { get; }
    public DealDamageOnHitEffect OnHitEffect { get; }

    public DealDamageOnHitEffectEvent(Character attacker, TileInhabitant defender, AttackResult attackResult, DealDamageOnHitEffect onHitEffect)
    {
        Attacker = attacker ?? throw new ArgumentNullException(nameof(attacker));
        Defender = defender ?? throw new ArgumentNullException(nameof(defender));
        AttackResult = attackResult ?? throw new ArgumentNullException(nameof(attackResult));
        OnHitEffect = onHitEffect ?? throw new ArgumentNullException(nameof(onHitEffect));
    }
}