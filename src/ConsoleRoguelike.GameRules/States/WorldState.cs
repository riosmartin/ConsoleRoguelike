using ConsoleRoguelike.GameRules.Engine.Time;

namespace ConsoleRoguelike.GameRules.States;

/// <summary>
/// The whole captured game: every map reachable from the current one, and every entity on them or referenced by another one
/// (dead players, trade stand owners...). Entities refer to each other by id.
/// </summary>
public record WorldState(Guid CurrentMapId,
                         int CurrentRound,
                         TimeMode TimeMode,
                         List<Guid> Players,
                         TurnQueueState TurnQueue,
                         List<FactionHostilityState> HostileFactions,
                         List<MapState> Maps,
                         List<EntityState> Entities)
{
    public Dictionary<string, Guid> PlayerCharacters { get; init; }

    /// <summary>
    /// Saves from before there were speeds play at the fastest one.
    /// </summary>
    public int Speed { get; init; } = GameSpeed.Fastest;
}
