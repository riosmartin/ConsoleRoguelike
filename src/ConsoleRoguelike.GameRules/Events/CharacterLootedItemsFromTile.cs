using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterLootedItemsFromTileEvent : Event
{
    public Character Character { get; }
    public List<Item> Items { get; }

    public CharacterLootedItemsFromTileEvent(Character character, List<Item> items)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Items = items ?? throw new ArgumentNullException(nameof(items));
    }
}