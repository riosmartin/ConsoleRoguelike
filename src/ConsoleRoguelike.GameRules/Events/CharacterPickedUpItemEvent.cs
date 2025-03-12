using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterPickedUpItemEvent : Event
{
    public Character Character { get; }
    public Item Item { get; }
    public Point Position { get; }

    public CharacterPickedUpItemEvent(Character character, Item item, Point position)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Item = item ?? throw new ArgumentNullException(nameof(item));
        Position = position;
    }
}