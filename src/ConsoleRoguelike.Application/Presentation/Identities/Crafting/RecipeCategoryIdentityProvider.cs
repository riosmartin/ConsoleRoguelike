using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Application.Presentation.Identities.Crafting;

public class RecipeCategoryIdentityProvider
{
    private readonly Dictionary<RecipeCategory, RecipeCategoryIdentity> _identities;

    public RecipeCategoryIdentityProvider(Dictionary<RecipeCategory, RecipeCategoryIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public RecipeCategoryIdentity Get(RecipeCategory category)
    {
        return _identities[category];
    }
}
