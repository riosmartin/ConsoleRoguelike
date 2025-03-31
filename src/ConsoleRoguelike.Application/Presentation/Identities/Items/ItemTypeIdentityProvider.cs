using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class ItemTypeIdentityProvider
{
    private readonly Dictionary<ItemCategory, ItemTypeIdentity> _identities;

    public ItemTypeIdentityProvider(Dictionary<ItemCategory, ItemTypeIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public ItemTypeIdentity Get(ItemCategory resource)
    {
        return _identities[resource];
    }
}