using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class ItemIdentityProvider
{
    private readonly Dictionary<Type, ItemIdentity> _identities;

    public ItemIdentityProvider(Dictionary<Type, ItemIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public ItemIdentity Get(Item item)
    {
        return _identities[item.GetType()];
    }

    /// <summary>
    /// For when there is no item, only its type, as in what a recipe asks for.
    /// </summary>
    public ItemIdentity Get(Type itemType)
    {
        return _identities[itemType];
    }
}