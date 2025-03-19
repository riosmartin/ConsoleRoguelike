using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterBoughtItemsEvent : Event
{
    public Character Character { get; }
    public List<Item> Items { get; }
    public int TotalBuyPrice { get; }

    public CharacterBoughtItemsEvent(Character character, List<Item> items, int totalBuyPrice)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Items = items ?? throw new ArgumentNullException(nameof(items));
        TotalBuyPrice = totalBuyPrice;
    }
}