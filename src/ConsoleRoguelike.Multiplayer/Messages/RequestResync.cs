namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// A client's copy of the world doesn't match the server's (or it missed an update): it asks for a full snapshot.
/// </summary>
public record RequestResync(int LastVersion);
