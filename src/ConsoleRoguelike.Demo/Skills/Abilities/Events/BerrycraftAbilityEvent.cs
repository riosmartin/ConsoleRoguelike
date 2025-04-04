using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Demo.Skills.Abilities.Events;

public record BerrycraftAbilityEvent : Event
{
    public Character Caster { get; private set; }
    public BaseBerry CreatedBerry { get; private set; }

    public BerrycraftAbilityEvent(Character caster, BaseBerry createdBerry)
    {
        Caster = caster ?? throw new ArgumentNullException(nameof(caster));
        CreatedBerry = createdBerry ?? throw new ArgumentNullException(nameof(createdBerry));
    }
}