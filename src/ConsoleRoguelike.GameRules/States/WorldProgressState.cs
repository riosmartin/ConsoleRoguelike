using ConsoleRoguelike.GameRules.Engine.Time;

namespace ConsoleRoguelike.GameRules.States;

/// <summary>
/// What changes in a world besides its maps and entities: the current map, the round, the time mode, the turn queue and faction hostility.
/// </summary>
public record WorldProgressState(Guid CurrentMapId, int CurrentRound, TimeMode TimeMode, TurnQueueState TurnQueue, List<FactionHostilityState> HostileFactions);
