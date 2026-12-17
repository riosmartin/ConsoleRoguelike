using ConsoleRoguelike.Networking.Server;

namespace ConsoleRoguelike.Multiplayer.Server;

/// <summary>
/// What the server knows of a player, in the lobby and in the game: its connection while it is connected (null while away),
/// the address it last came from, and its character and queued request once the game started.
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

    /// <summary>
    /// The player's request that is in the queue, until it is resolved.
    /// </summary>
    public int? QueuedRequestId { get; set; }

    /// <summary>
    /// Its game is presenting something that takes time, which the clock waits for.
    /// </summary>
    public bool IsPresenting { get; set; }

    public ServerPlayer(int playerId, string name, bool isHost)
    {
        PlayerId = playerId;
        Name = name;
        IsHost = isHost;
    }
}
