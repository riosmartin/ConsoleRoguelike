namespace ConsoleRoguelike.Networking.Discovery;

/// <summary>
/// Broadcast on the local network by whoever looks for games. Every host listening answers with a <see cref="GameAnnouncement"/>.
/// </summary>
public record DiscoverGames;
