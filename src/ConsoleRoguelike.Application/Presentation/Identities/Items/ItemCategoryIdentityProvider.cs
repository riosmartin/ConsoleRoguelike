using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class ItemCategoryIdentityProvider
{
    private readonly Dictionary<ItemCategory, ItemCategoryIdentity> _identities;

    public ItemCategoryIdentityProvider(Dictionary<ItemCategory, ItemCategoryIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public ItemCategoryIdentity Get(ItemCategory category)
    {
        return _identities[category];
    }
}