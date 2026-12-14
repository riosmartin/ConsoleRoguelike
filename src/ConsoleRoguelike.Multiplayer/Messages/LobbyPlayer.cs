namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// Someone in the lobby (or the game): its player id, name, whether it is ready and connected, and whether it is the host.
/// </summary>
public record LobbyPlayer(int PlayerId, string Name, bool Ready, bool Connected, bool IsHost)
{
    public Guid? CharacterId { get; init; }
    public string CharacterName { get; init; }
}
