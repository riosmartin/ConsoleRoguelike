using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.Application.Presentation.Identities.Maps;

public class TileInhabitantIdentityProvider
{
    private readonly Dictionary<Type, TileInhabitantIdentity> _identities;

    public TileInhabitantIdentityProvider(Dictionary<Type, TileInhabitantIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public TileInhabitantIdentity Get(TileInhabitant inhabitant)
    {
        return _identities[inhabitant.GetType()];
    }

    public string GetFullName(TileInhabitant inhabitant)
    {
        return Get(inhabitant).GetFullName(inhabitant);
    }

    public LocalizedName GetLocalizedFullName(TileInhabitant inhabitant)
    {
        return Get(inhabitant).GetLocalizedFullName(inhabitant);
    }
}