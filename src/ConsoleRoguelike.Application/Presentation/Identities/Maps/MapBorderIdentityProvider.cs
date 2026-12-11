using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.Application.Presentation.Identities.Maps;

/// <summary>
/// The arrows shown outside the map, next to the tiles from which the player can walk to the bordering map.
/// </summary>
public class MapBorderIdentityProvider
{
    private readonly Dictionary<MapBorder, TileIdentity> _identities;

    public MapBorderIdentityProvider(Dictionary<MapBorder, TileIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));

        if (identities.Count < Enum.GetValues(typeof(MapBorder)).Length)
            throw new ArgumentException($"Tried initializing {_identities.Count} MapBorder identities when there should be {Enum.GetValues(typeof(MapBorder)).Length}");
    }

    public TileIdentity Get(MapBorder border)
    {
        return _identities[border];
    }
}
