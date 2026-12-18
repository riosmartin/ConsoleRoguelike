using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.Events;

public record RangedAttackEvent : Event
{
    public Character Attacker { get; }
    public TileInhabitant Target { get; }
    public AttackResult AttackResult { get; }

    public RangedAttackEvent(Character attacker, TileInhabitant target, AttackResult attackResult)
    {
        Attacker = attacker ?? throw new ArgumentNullException(nameof(attacker));
        Target = target ?? throw new ArgumentNullException(nameof(target));
        AttackResult = attackResult ?? throw new ArgumentNullException(nameof(attackResult));
    }
}
