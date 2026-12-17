namespace ConsoleRoguelike.Application.Presentation.Identities.Crafting;

public class IngredientGroupIdentityProvider
{
    private readonly Dictionary<Type, IngredientGroupIdentity> _identities;

    public IngredientGroupIdentityProvider(Dictionary<Type, IngredientGroupIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public bool IsGroup(Type itemType)
    {
        return _identities.ContainsKey(itemType);
    }

    public IngredientGroupIdentity Get(Type groupType)
    {
        return _identities[groupType];
    }
}
