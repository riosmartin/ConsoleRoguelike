using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Demo.Skills.Abilities.Events;

public record IceBoltAbilityEvent : Event
{
    public Character Caster { get; }
    public List<Point> Path { get; }
    public Character Target { get; }
    public AttackResult AttackResult { get; }

    public IceBoltAbilityEvent(Character caster, List<Point> path, Character target, AttackResult attackResult)
    {
        Caster = caster ?? throw new ArgumentNullException(nameof(caster));
        Path = path ?? throw new ArgumentNullException(nameof(path));
        Target = target;
        AttackResult = attackResult;
    }
}
