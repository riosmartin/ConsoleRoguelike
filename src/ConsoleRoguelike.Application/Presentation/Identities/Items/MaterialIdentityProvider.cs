using ConsoleRoguelike.Demo.Items.Materials;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class MaterialIdentityProvider
{
    private readonly Dictionary<Material, MaterialIdentity> _identities;

    public MaterialIdentityProvider(Dictionary<Material, MaterialIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public MaterialIdentity Get(Material material)
    {
        return _identities[material];
    }
}