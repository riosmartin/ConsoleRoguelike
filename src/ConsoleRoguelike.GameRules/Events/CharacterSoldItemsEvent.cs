using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterSoldItemsEvent : Event
{
    public Character Character { get; }
    public List<Item> Items { get; }
    public int TotalSellPrice { get; }

    public CharacterSoldItemsEvent(Character character, List<Item> items, int totalSellPrice)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Items = items ?? throw new ArgumentNullException(nameof(items));
        TotalSellPrice = totalSellPrice;
    }
}