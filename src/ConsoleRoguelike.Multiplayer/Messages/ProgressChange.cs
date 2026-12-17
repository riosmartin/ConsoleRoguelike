using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// The current map, the round, the time mode, the turn and the speed. The turn queue and faction hostility are only sent when they change (null otherwise).
/// </summary>
public record ProgressChange(int CurrentMap, int Round, TimeMode TimeMode, int TurnIndex, bool CurrentRemoved, List<int> TurnQueue, List<FactionHostilityState> HostileFactions)
{
    public int Speed { get; init; } = GameSpeed.Fastest;
}
