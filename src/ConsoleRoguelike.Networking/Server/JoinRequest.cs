namespace ConsoleRoguelike.Networking.Server;

/// <summary>
/// A client asking to join, already checked for protocol, build and a valid name: who it says it is and where it comes from.
/// </summary>
public record JoinRequest(string PlayerName, string RemoteAddress);
