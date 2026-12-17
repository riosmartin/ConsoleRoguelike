using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Application.Presentation.Identities.Crafting;

public class CraftingSourceIdentityProvider
{
    private readonly Dictionary<CraftingSource, CraftingSourceIdentity> _identities;

    public CraftingSourceIdentityProvider(Dictionary<CraftingSource, CraftingSourceIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public CraftingSourceIdentity Get(CraftingSource source)
    {
        return _identities[source];
    }
}
