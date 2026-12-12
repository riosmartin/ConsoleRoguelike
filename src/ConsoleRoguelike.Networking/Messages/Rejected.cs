namespace ConsoleRoguelike.Networking.Messages;

/// <summary>
/// The client can't join. The server closes the connection after it.
/// </summary>
public record Rejected(RejectionReason Reason);
