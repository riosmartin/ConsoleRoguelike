using ConsoleRoguelike.Networking.Connections;
using ConsoleRoguelike.Networking.Messages;

namespace ConsoleRoguelike.Networking.Client;

/// <summary>
/// How joining went: joined as a player, rejected and why, or the connection failed or closed first.
/// </summary>
public record JoinResult(bool Joined, int PlayerId, RejectionReason? RejectionReason, ConnectionClosure Closure);
