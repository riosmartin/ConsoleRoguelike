using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Events;

public record HeadstoneRaisedEvent : Event
{
    public Headstone Headstone { get; }
    public Point Position { get; }

    public HeadstoneRaisedEvent(Headstone headstone, Point position)
    {
        Headstone = headstone ?? throw new ArgumentNullException(nameof(headstone));
        Position = position;
    }
}
