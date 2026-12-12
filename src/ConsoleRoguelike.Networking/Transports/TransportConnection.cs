namespace ConsoleRoguelike.Networking.Transports;

/// <summary>
/// A connection accepted by a <see cref="TransportListener"/>: its stream, and where it comes from (an IP address for TCP),
/// so the host can see who is asking to join.
/// </summary>
public record TransportConnection(Stream Stream, string RemoteAddress);
