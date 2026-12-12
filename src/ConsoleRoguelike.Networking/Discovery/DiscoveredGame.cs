using System.Net;

namespace ConsoleRoguelike.Networking.Discovery;

/// <summary>
/// A game found on the local network: the host's address (where its answer came from), what it announced, and when it last answered.
/// </summary>
public record DiscoveredGame(IPAddress Address, GameAnnouncement Announcement, DateTime SeenAt);
