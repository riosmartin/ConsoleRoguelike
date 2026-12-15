namespace ConsoleRoguelike.Multiplayer.Saves;

/// <summary>
/// What a save file says about itself, read without its world: its name, when it was saved, whether it was a single-player game,
/// the host's name (who loads it plays that character), its players in the world's order, and the protocol and build it was saved with.
/// </summary>
public record SaveGameInfo(string Name, DateTime SavedAt, bool SinglePlayer, string HostName, List<string> Players, int ProtocolVersion, string BuildFingerprint)
{
    /// <summary>
    /// The file it was read from. Null for one not saved yet.
    /// </summary>
    public string FilePath { get; init; }
}
