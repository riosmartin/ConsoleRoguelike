using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// The current map, the round and the turn. The turn queue and faction hostility are only sent when they change (null otherwise).
/// </summary>
public record ProgressChange(int CurrentMap, int Round, int TurnIndex, bool CurrentRemoved, List<int> TurnQueue, List<FactionHostilityState> HostileFactions);
