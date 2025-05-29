using ConsoleRoguelike.Demo.Items.Fabrics;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class FabricIdentityProvider
{
    private readonly Dictionary<Fabric, FabricIdentity> _identities;

    public FabricIdentityProvider(Dictionary<Fabric, FabricIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public FabricIdentity Get(Fabric material)
    {
        return _identities[material];
    }
}