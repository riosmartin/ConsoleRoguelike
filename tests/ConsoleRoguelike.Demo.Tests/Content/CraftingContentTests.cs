using ConsoleRoguelike.Demo.Items.Recipes;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Tests.Content;

/// <summary>
/// Data-integrity checks over every recipe of the Demo module.
/// </summary>
public class CraftingContentTests
{
    public static TheoryData<Type> RecipeTypes()
    {
        TheoryData<Type> data = new TheoryData<Type>();
        foreach (Type type in GetRecipeTypes())
        {
            data.Add(type);
        }
        return data;
    }

    private static IEnumerable<Type> GetRecipeTypes()
    {
        return typeof(Hero).Assembly.GetTypes().Where(x => x.IsAssignableTo(typeof(Recipe)) && !x.IsAbstract && !x.IsInterface).OrderBy(x => x.Name);
    }

    private static List<BaseRecipeItem> CreateRecipeItems()
    {
        return DemoItems.ConcreteTypes().Where(x => x.IsAssignableTo(typeof(BaseRecipeItem))).Select(x => (BaseRecipeItem)DemoItems.Create(x)).ToList();
    }

    private static Recipe Create(Type recipeType)
    {
        return (Recipe)Activator.CreateInstance(recipeType);
    }

    [Fact]
    public void TheRegistry_HasEveryRecipe()
    {
        IEnumerable<Type> registered = new WorldGenerator().CreateWorldProperties().CraftingRecipes.GetAllRecipes().Select(x => x.GetType());

        Assert.Empty(GetRecipeTypes().Except(registered));
        Assert.Equal(27, GetRecipeTypes().Count());
    }

    [Theory]
    [MemberData(nameof(RecipeTypes))]
    public void EveryRecipe_HasAParameterlessConstructor(Type recipeType)
    {
        Assert.NotNull(recipeType.GetConstructor(Type.EmptyTypes));
    }

    [Theory]
    [MemberData(nameof(RecipeTypes))]
    public void EveryRecipe_NotKnownFromTheStart_HasAnItemToLearnIt(Type recipeType)
    {
        int items = CreateRecipeItems().Count(x => x.Recipe.GetType() == recipeType);

        Assert.Equal(Create(recipeType).IsKnownFromStart || !Create(recipeType).CanLearnFromItem ? 0 : 1, items);
    }

    [Theory]
    [MemberData(nameof(RecipeTypes))]
    public void EveryRecipe_HasRequirementsThatDontOverlap(Type recipeType)
    {
        List<IngredientRequirement> requirements = Create(recipeType).Requirements.OfType<IngredientRequirement>().ToList();

        foreach (Type itemType in DemoItems.ConcreteTypes())
        {
            Assert.True(requirements.Count(x => itemType.IsAssignableTo(x.ItemType)) <= 1, $"{itemType.Name} fits two requirements of {recipeType.Name}");
        }
    }

    [Theory]
    [MemberData(nameof(RecipeTypes))]
    public void EveryRecipe_CanBeUnlockedWithThePointsOfTheCreation(Type recipeType)
    {
        Assert.InRange(Create(recipeType).UnlockedBy.Sum(x => x.RequiredAmount), 0, 25);
    }

    [Theory]
    [MemberData(nameof(RecipeTypes))]
    public void EveryRecipe_MakesItsProductFromWhatItAsksFor(Type recipeType)
    {
        Recipe recipe = Create(recipeType);
        List<Item> ingredients = new List<Item>();
        foreach (IngredientRequirement requirement in recipe.Requirements.OfType<IngredientRequirement>())
        {
            Type itemType = DemoItems.ConcreteTypes().First(x => x.IsAssignableTo(requirement.ItemType));
            ingredients.AddRange(Enumerable.Range(0, requirement.Amount).Select(_ => DemoItems.Create(itemType)));
        }
        Assert.Contains(recipe.Requirements.OfType<IngredientRequirement>(), x => x.AffectsQuality);

        var products = recipe.CreateProducts(TestCharacters.CreateHero(), ingredients);
        Assert.NotEmpty(products);
        foreach (Item product in products)
        {

        Assert.IsType(recipe.ProductType, product);
        Assert.InRange(product.Quality.CurrentValue, 0, 100);
        Assert.InRange(product.Condition.CurrentValue, 0, 100);
        }
    }

    [Theory]
    [InlineData(CraftingSource.Fire)]
    [InlineData(CraftingSource.Water)]
    [InlineData(CraftingSource.Anvil)]
    public void EverySource_IsGivenByATile_AndAskedForByARecipe(CraftingSource source)
    {
        Assert.Contains(Enum.GetValues<Tile>(), x => x.Provides(source));
        Assert.Contains(GetRecipeTypes().Select(Create), x => x.Requirements.OfType<SourceRequirement>().Any(requirement => requirement.Source == source));
    }
}
