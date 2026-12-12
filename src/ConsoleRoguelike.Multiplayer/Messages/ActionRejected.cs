namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// An action wasn't performed: why, and for <see cref="ActionRejectionReason.Invalid"/> the validation result, captured as a value.
/// </summary>
public record ActionRejected(int RequestId, ActionRejectionReason Reason, object Result);
