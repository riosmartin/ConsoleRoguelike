using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Skills.Abilities.Events;

public record MysticAugmentAbilityEvent : Event
{
    public Character Caster { get; }
    public Item TargetItem { get; }
    public int QualityDelta { get; }

    public MysticAugmentAbilityEvent(Character caster, Item targetItem, int qualityDelta)
    {
        Caster = caster ?? throw new ArgumentNullException(nameof(caster));
        TargetItem = targetItem ?? throw new ArgumentNullException(nameof(targetItem));
        QualityDelta = qualityDelta;
    }
}