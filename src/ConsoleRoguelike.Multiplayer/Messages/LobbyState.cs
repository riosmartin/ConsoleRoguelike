namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// Everyone in the lobby, in order (their slot, and so their colour), and whether a game is being played.
/// </summary>
public record LobbyState(List<LobbyPlayer> Players, bool InGame)
{
    public int? CatalogSeed { get; init; }
    public List<SavedCharacter> SavedParty { get; init; }
    public bool RequiresCharacter => CatalogSeed.HasValue || SavedParty is not null;
}
