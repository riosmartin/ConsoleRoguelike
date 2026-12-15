using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Events;

public record CharacterDepositedItemsEvent : Event
{
    public Character Character { get; }
    public List<Item> Items { get; }

    public CharacterDepositedItemsEvent(Character character, List<Item> items)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Items = items ?? throw new ArgumentNullException(nameof(items));
    }
}
