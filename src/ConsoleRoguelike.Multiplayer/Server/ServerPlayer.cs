using ConsoleRoguelike.Networking.Server;

namespace ConsoleRoguelike.Multiplayer.Server;

/// <summary>
/// What the server knows of a player, in the lobby and in the game: its connection while it is connected (null while away),
/// the address it last came from, and its character once the game started.
/// </summary>
public class ServerPlayer
{
    public int PlayerId { get; }
    public string Name { get; }
    public bool IsHost { get; set; }
    public bool Ready { get; set; }
    public NetworkPeer Peer { get; set; }
    public string LastAddress { get; set; }
    public Guid CharacterId { get; set; }
    public GameRules.Characters.PlayerCharacter DraftCharacter { get; set; }
    public bool CanReconnect { get; set; } = true;

    public ServerPlayer(int playerId, string name, bool isHost)
    {
        PlayerId = playerId;
        Name = name;
        IsHost = isHost;
    }
}
