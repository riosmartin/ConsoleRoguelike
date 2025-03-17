using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterDroppedItemsEvent : Event
{
    public Character Character { get; }
    public List<Item> Items { get; }
    public Point Position { get; }

    public CharacterDroppedItemsEvent(Character character, List<Item> items, Point position)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Items = items ?? throw new ArgumentNullException(nameof(items));
        Position = position;
    }
}