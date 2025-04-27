using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterFailedToStealItemsEvent : Event
{
    public Character Character { get; }
    public Stealable Target { get; }
    public List<Item> Items { get; }

    public CharacterFailedToStealItemsEvent(Character character, Stealable target, List<Item> items)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Target = target ?? throw new ArgumentNullException(nameof(target));
        Items = items ?? throw new ArgumentNullException(nameof(items));
    }
}