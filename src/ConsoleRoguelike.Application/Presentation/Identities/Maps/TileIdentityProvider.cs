using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.Application.Presentation.Identities.Maps;

public class TileIdentityProvider
{
    private readonly Dictionary<Tile, TileIdentity> _identities;

    public TileIdentityProvider(Dictionary<Tile, TileIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public TileIdentity Get(Tile tile)
    {
        return _identities[tile];
    }
}