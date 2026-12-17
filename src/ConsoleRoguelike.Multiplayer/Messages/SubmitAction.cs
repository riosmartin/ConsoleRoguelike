namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// A player sends the action it wants to perform, captured as a value, and the version of the world it chose it on. The request id
/// identifies a rejection and the <see cref="ActionResolved"/>.
/// </summary>
public record SubmitAction(int RequestId, int Version, object Action);
