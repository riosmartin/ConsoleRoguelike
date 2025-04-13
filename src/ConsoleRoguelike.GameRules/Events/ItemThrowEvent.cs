using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Events;

public record ItemThrowEvent : Event
{
    public Character Thrower { get; }
    public Item Item { get; }
    public Point TargetTile { get; }

    public ItemThrowEvent(Character thrower, Item item, Point targetTile)
    {
        Thrower = thrower ?? throw new ArgumentNullException(nameof(thrower));
        Item = item ?? throw new ArgumentNullException(nameof(item));
        TargetTile = targetTile;
    }
}