using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Combat;

namespace ConsoleRoguelike.GameRules.Events;

public record MeleeAttackEvent : Event
{
    public Character Attacker { get; }
    public TileInhabitant Target { get; }
    public AttackResult AttackResult { get; }

    public MeleeAttackEvent(Character attacker, TileInhabitant target, AttackResult attackResult)
    {
        Attacker = attacker ?? throw new ArgumentNullException(nameof(attacker));
        Target = target ?? throw new ArgumentNullException(nameof(target));
        AttackResult = attackResult ?? throw new ArgumentNullException(nameof(attackResult));
    }
}