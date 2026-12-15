using ConsoleRoguelike.Demo.Worlds;

namespace ConsoleRoguelike.Application.Presentation.Identities.Cities;

public class CityPlaceIdentityProvider
{
    private readonly Dictionary<CityPlace, CityPlaceIdentity> _identities;

    public CityPlaceIdentityProvider(Dictionary<CityPlace, CityPlaceIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public CityPlaceIdentity Get(CityPlace value)
    {
        return _identities[value];
    }
}
