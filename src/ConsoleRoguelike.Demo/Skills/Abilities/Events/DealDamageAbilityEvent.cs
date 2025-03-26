using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.Demo.Skills.Abilities.Events;

public record DealDamageAbilityEvent : Event
{
    public Character Caster { get; private set; }
    public TileInhabitant Target { get; private set; }
    public AttackResult AttackResult { get; private set; }

    public DealDamageAbilityEvent(Character caster, TileInhabitant target, AttackResult attackResult)
    {
        Caster = caster ?? throw new ArgumentNullException(nameof(caster));
        Target = target ?? throw new ArgumentNullException(nameof(target));
        AttackResult = attackResult ?? throw new ArgumentNullException(nameof(attackResult));
    }
}