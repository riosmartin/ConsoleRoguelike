namespace ConsoleRoguelike.Networking.Connections;

/// <summary>
/// Why a connection closed, with a description for the logs and, when the other side sent one, its reason.
/// </summary>
public record ConnectionClosure(CloseReason Reason, string Detail);
