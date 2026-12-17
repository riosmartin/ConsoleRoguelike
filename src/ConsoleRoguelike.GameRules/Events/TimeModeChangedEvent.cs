using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Engine.Time;

namespace ConsoleRoguelike.GameRules.Events;

public record TimeModeChangedEvent : Event
{
    public TimeMode TimeMode { get; }
    public PlayerCharacter ChangedBy { get; }

    public TimeModeChangedEvent(TimeMode timeMode, PlayerCharacter changedBy)
    {
        TimeMode = timeMode;
        ChangedBy = changedBy ?? throw new ArgumentNullException(nameof(changedBy));
    }
}
