namespace ConsoleRoguelike.Networking.Discovery;

/// <summary>
/// A host's answer to <see cref="DiscoverGames"/>: an id of the game (the same answer can arrive from several of the host's addresses),
/// its name, its version and build, whether it allows different versions, how many players it has out of how many,
/// the TCP port to join on, and whether it is still in the lobby.
/// </summary>
/// <param name="IsPlayerName">Whether <see cref="Name"/> is the name of the player hosting the game, instead of one given to the game. It is empty if the player has none yet.</param>
public record GameAnnouncement(Guid GameId, string Name, int ProtocolVersion, string BuildFingerprint, int Players, int MaxPlayers, int TcpPort, bool InLobby, bool IsPlayerName = false)
{
    public bool AllowDifferentVersions { get; init; }
}
