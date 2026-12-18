using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// Everything that changed since the previous update: the entities created and changed, the maps, the progress, and the events to present (captured as values). <see cref="Hash"/> is the hash of the part of the world it may change, after the change, or null in the updates the clients don't verify (<see cref="Server.GameServerSettings.VerificationInterval"/>).
/// </summary>
public record StateUpdate(int Version, List<EntityState> Created, List<EntityChange> Changed, List<MapChange> Maps, ProgressChange Progress, List<object> Events, string Hash)
{
    public List<int> AffectedMaps { get; init; } = new();
}
