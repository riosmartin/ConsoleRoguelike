namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// The whole game, for a player who starts, comes back or asks for a resync: the world captured as GZip-compressed JSON, every network id in order (also of entities no longer in the world, which past messages may refer to), and the players.
/// </summary>
public record FullSnapshot(int Version, byte[] World, List<Guid> NetworkIds, List<GamePlayer> Players);
