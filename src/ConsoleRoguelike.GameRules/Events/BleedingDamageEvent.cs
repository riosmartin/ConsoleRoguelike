using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Events;

public record BleedingDamageEvent : Event
{
    public Character Character { get; }
    public Guid SourceId { get; }
    public int Damage { get; }
    public int Stacks { get; }

    public BleedingDamageEvent(Character character, Guid sourceId, int damage, int stacks)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        SourceId = sourceId;
        Damage = damage;
        Stacks = stacks;
    }
}
