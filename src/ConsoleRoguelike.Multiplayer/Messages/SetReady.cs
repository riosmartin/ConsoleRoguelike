namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// A player in the lobby says whether it is ready to start.
/// </summary>
public record SetReady(bool Ready);
