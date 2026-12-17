using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Application.Presentation.Identities.Crafting;

public class RecipeIdentityProvider
{
    private readonly Dictionary<Type, RecipeIdentity> _identities;

    public RecipeIdentityProvider(Dictionary<Type, RecipeIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public RecipeIdentity Get(Recipe recipe)
    {
        return _identities[recipe.GetType()];
    }
}
