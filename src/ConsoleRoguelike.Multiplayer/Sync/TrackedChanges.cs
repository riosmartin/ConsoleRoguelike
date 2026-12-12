using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Multiplayer.Sync;

/// <summary>
/// Everything that changed since the last update, as the server's <see cref="StateChangeTracker"/> found it, and the hash
/// of the scope after the change.
/// </summary>
public record TrackedChanges(List<EntityState> Created,
                             List<TrackedEntityChange> Changed,
                             List<TrackedMapChange> Maps,
                             WorldProgressState Progress,
                             bool TurnQueueChanged,
                             bool HostileFactionsChanged,
                             bool ProgressChanged,
                             StateCapture Scope,
                             string Hash)
{
    public bool IsEmpty => !Created.Any() && !Changed.Any() && !Maps.Any() && !ProgressChanged;
}
