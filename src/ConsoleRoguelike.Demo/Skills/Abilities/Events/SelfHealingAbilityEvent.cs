using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Demo.Skills.Abilities.Events;

public record SelfHealingAbilityEvent : Event
{
    public Character Caster { get; private set; }
    public HealingResult HealingResult { get; private set; }

    public SelfHealingAbilityEvent(Character caster, HealingResult healingResult)
    {
        Caster = caster ?? throw new ArgumentNullException(nameof(caster));
        HealingResult = healingResult ?? throw new ArgumentNullException(nameof(healingResult));
    }
}