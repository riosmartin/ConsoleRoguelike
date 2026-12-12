namespace ConsoleRoguelike.Multiplayer.Sync;

/// <summary>
/// What changed in an entity since it was last sent, by Guid, as <see cref="CapturedValues.Diff"/> gives it.
/// </summary>
public record TrackedEntityChange(Guid Id, Dictionary<string, object> Values);
