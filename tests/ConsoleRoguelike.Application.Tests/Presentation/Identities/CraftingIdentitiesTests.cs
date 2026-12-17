using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Crafting;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Application.Tests.Presentation.Identities;

/// <summary>
/// Everything that crafting shows has an identity.
/// </summary>
public class CraftingIdentitiesTests
{
    private const int FontGlyphCount = 16 * 19;

    private static readonly GameIdentities Identities = GameIdentities.Instance;

    public static TheoryData<Type> RecipeTypes => DemoTypes.ConcreteTypesOf<Recipe>();

    [Theory]
    [MemberData(nameof(RecipeTypes))]
    public void EveryRecipe_HasANamedAndDescribedIdentity(Type recipeType)
    {
        RecipeIdentity identity = Identities.RecipeIdentityProvider.Get((Recipe)Activator.CreateInstance(recipeType));

        Assert.False(string.IsNullOrWhiteSpace(identity.Name));
        Assert.False(string.IsNullOrWhiteSpace(identity.Description));
    }

    [Theory]
    [MemberData(nameof(RecipeTypes))]
    public void EveryIngredient_HasAName(Type recipeType)
    {
        foreach (IngredientRequirement requirement in ((Recipe)Activator.CreateInstance(recipeType)).Requirements.OfType<IngredientRequirement>())
        {
            string name = Identities.IngredientGroupIdentityProvider.IsGroup(requirement.ItemType)
                ? Identities.IngredientGroupIdentityProvider.Get(requirement.ItemType).Name
                : Identities.ItemIdentityProvider.Get(requirement.ItemType).Name;

            Assert.False(string.IsNullOrWhiteSpace(name));
        }
    }

    [Fact]
    public void EveryCategory_HasAnIdentityWithAValidGlyph()
    {
        Assert.All(Enum.GetValues<RecipeCategory>(), category =>
        {
            RecipeCategoryIdentity identity = Identities.RecipeCategoryIdentityProvider.Get(category);
            Assert.False(string.IsNullOrWhiteSpace(identity.Name));
            Assert.False(string.IsNullOrWhiteSpace(identity.Description));
            Assert.InRange((int)identity.Symbol, 0, FontGlyphCount - 1);
        });
    }

    [Fact]
    public void EverySource_HasAnIdentityWithAValidGlyph()
    {
        Assert.All(Enum.GetValues<CraftingSource>(), source =>
        {
            CraftingSourceIdentity identity = Identities.CraftingSourceIdentityProvider.Get(source);
            Assert.False(string.IsNullOrWhiteSpace(identity.Name));
            Assert.False(string.IsNullOrWhiteSpace(identity.Providers));
            Assert.InRange((int)identity.Symbol, 0, FontGlyphCount - 1);
        });
    }
}
