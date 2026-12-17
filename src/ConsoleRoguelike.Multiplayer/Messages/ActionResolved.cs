namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// A player's request left the queue: it was performed, it was invalid, or it was discarded by travelling, pausing or dying.
/// It comes after the update with what it did.
/// </summary>
public record ActionResolved(int RequestId);
