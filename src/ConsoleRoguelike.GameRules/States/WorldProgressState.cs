namespace ConsoleRoguelike.GameRules.States;

/// <summary>
/// What changes in a world besides its maps and entities: the current map, the round, the turn queue and faction hostility.
/// </summary>
public record WorldProgressState(Guid CurrentMapId, int CurrentRound, TurnQueueState TurnQueue, List<FactionHostilityState> HostileFactions);
