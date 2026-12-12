using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Events;

public record PlayerCharacterResurrectedEvent : Event
{
    public Character Performer { get; }
    public PlayerCharacter Resurrected { get; }
    public Headstone Headstone { get; }
    public Point Position { get; }

    public PlayerCharacterResurrectedEvent(Character performer, PlayerCharacter resurrected, Headstone headstone, Point position)
    {
        Performer = performer ?? throw new ArgumentNullException(nameof(performer));
        Resurrected = resurrected ?? throw new ArgumentNullException(nameof(resurrected));
        Headstone = headstone ?? throw new ArgumentNullException(nameof(headstone));
        Position = position;
    }
}
