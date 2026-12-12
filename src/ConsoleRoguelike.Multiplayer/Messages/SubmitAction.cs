namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// A player sends the action it wants to perform, captured as a value. The request id identifies a rejection.
/// </summary>
public record SubmitAction(int RequestId, object Action);
