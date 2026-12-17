namespace ConsoleRoguelike.GameRules.Maps;

/// <summary>
/// An inhabitant that is removed when its round comes: at the end of a round in the current map, or when the party arrives to its
/// map (<see cref="Worlds.World.RemoveExpiredInhabitants"/>).
/// </summary>
public interface ExpiringInhabitant : TileInhabitant
{
    public int ExpiresAtRound { get; }
}
