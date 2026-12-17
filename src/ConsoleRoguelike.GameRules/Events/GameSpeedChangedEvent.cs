using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Events;

public record GameSpeedChangedEvent : Event
{
    public int Speed { get; }
    public PlayerCharacter ChangedBy { get; }

    public GameSpeedChangedEvent(int speed, PlayerCharacter changedBy)
    {
        Speed = speed;
        ChangedBy = changedBy ?? throw new ArgumentNullException(nameof(changedBy));
    }
}
