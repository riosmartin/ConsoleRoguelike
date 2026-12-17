using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.GameRules.Tests.Crafting;

/// <summary>
/// What the planner chooses to craft with: ingredients, and how it tells what is missing.
/// </summary>
public class CraftingPlannerTests
{
    private readonly TestPlayer _player = new TestPlayer();
    private readonly EventBag _eventBag = new EventBag();

    private CraftingPlan CreatePlan(CraftingPreference preference, params CraftingRequirement[] requirements)
    {
        World world = new TestWorldBuilder().WithHero(_player, new Point(5, 5)).Build();
        return CraftingPlanner.CreatePlan(_player, new TestRecipe { Requirements = requirements }, world, preference);
    }

    [Fact]
    public void CreatePlan_WithoutTheIngredient_HasNoneAndCantCraft()
    {
        CraftingPlan plan = CreatePlan(CraftingPreference.Cheapest, new IngredientRequirement(typeof(TestIngredient), 1));

        Assert.Equal(0, Assert.Single(plan.Ingredients).Available);
        Assert.False(plan.HasIngredients);
        Assert.False(plan.CanCraft);
    }

    [Fact]
    public void CreatePlan_WithFewerThanNeeded_SaysHowManyThereAre()
    {
        _player.AddItem(new TestIngredient());
        _player.AddItem(new TestIngredient());

        IngredientPlan ingredient = Assert.Single(CreatePlan(CraftingPreference.Cheapest, new IngredientRequirement(typeof(TestIngredient), 3)).Ingredients);

        Assert.Equal(2, ingredient.Available);
        Assert.False(ingredient.IsMet);
    }

    [Theory]
    [InlineData(CraftingPreference.Cheapest, 1, 2)]
    [InlineData(CraftingPreference.MostValuable, 9, 5)]
    public void CreatePlan_WithMoreThanNeeded_ChoosesByTheirValue(CraftingPreference preference, int first, int second)
    {
        foreach (int value in new[] { 5, 1, 9, 2 })
        {
            _player.AddItem(new TestIngredient(value));
        }

        CraftingPlan plan = CreatePlan(preference, new IngredientRequirement(typeof(TestIngredient), 2));

        Assert.Equal(new[] { first, second }, plan.Items.Select(x => x.Value));
        Assert.Equal(4, plan.Ingredients[0].Available);
        Assert.True(plan.CanCraft);
    }

    [Fact]
    public void CreatePlan_WithEqualValues_AlwaysChoosesTheSame()
    {
        List<Item> items = Enumerable.Range(0, 5).Select(_ => (Item)new TestIngredient()).ToList();
        items.ForEach(_player.AddItem);

        CraftingPlan plan = CreatePlan(CraftingPreference.Cheapest, new IngredientRequirement(typeof(TestIngredient), 1));

        Assert.Equal(items.Min(x => x.Id), plan.Items.Single().Id);
    }

    [Fact]
    public void CreatePlan_OfAGroup_MixesItsTypes()
    {
        _player.AddItem(new TestIngredient());
        _player.AddItem(new OtherTestIngredient());

        Assert.True(CreatePlan(CraftingPreference.Cheapest, new IngredientRequirement(typeof(TestGroup), 2)).CanCraft);
    }

    [Fact]
    public void CreatePlan_OfTheSameType_DoesntMixThem()
    {
        _player.AddItem(new TestIngredient());
        _player.AddItem(new OtherTestIngredient());

        IngredientPlan ingredient = Assert.Single(CreatePlan(CraftingPreference.Cheapest, new IngredientRequirement(typeof(TestGroup), 2, isSameType: true)).Ingredients);

        Assert.False(ingredient.IsMet);
        Assert.Equal(1, ingredient.Available);
    }

    [Theory]
    [InlineData(CraftingPreference.Cheapest, typeof(OtherTestIngredient))]
    [InlineData(CraftingPreference.MostValuable, typeof(TestIngredient))]
    public void CreatePlan_OfTheSameType_ChoosesTheTypeAmongTheOnesWithEnough(CraftingPreference preference, Type expectedType)
    {
        _player.AddItem(new TestIngredient(20));
        _player.AddItem(new TestIngredient(20));
        _player.AddItem(new OtherTestIngredient(5));
        _player.AddItem(new OtherTestIngredient(5));

        CraftingPlan plan = CreatePlan(preference, new IngredientRequirement(typeof(TestGroup), 2, isSameType: true));

        Assert.All(plan.Items, x => Assert.IsType(expectedType, x));
    }

    [Fact]
    public void CreatePlan_NeverUsesUpWhatIsEquipped()
    {
        TestEquippableIngredient equipped = new TestEquippableIngredient();
        _player.AddItem(equipped);
        _player.EquipItem(equipped, BodyPart.OffHand, _eventBag);

        Assert.False(CreatePlan(CraftingPreference.Cheapest, new IngredientRequirement(typeof(TestEquippableIngredient), 1)).HasIngredients);
    }

    [Fact]
    public void CreatePlan_AnItemUsedUp_IsntAlsoASource()
    {
        _player.AddItem(new TestProviderIngredient());

        CraftingPlan plan = CreatePlan(CraftingPreference.Cheapest, new IngredientRequirement(typeof(TestGroup), 1), new SourceRequirement(CraftingSource.Fire));

        Assert.True(plan.HasIngredients);
        Assert.False(plan.Sources.Single().IsMet);
    }

    [Fact]
    public void CreatePlan_AnItemThatIsntEnoughYet_StillShowsAsASource()
    {
        _player.AddItem(new TestProviderIngredient());

        CraftingPlan plan = CreatePlan(CraftingPreference.Cheapest, new IngredientRequirement(typeof(TestGroup), 2), new SourceRequirement(CraftingSource.Fire));

        Assert.True(plan.Sources.Single().IsMet);
    }

    [Fact]
    public void CreatePlan_WithoutTheResources_CantCraft()
    {
        World world = new TestWorldBuilder().WithHero(_player, new Point(5, 5)).Build();
        TestRecipe recipe = new TestRecipe { Costs = new Dictionary<CharacterResource, int> { { CharacterResource.RedMana, 1 } } };

        CraftingPlan plan = CraftingPlanner.CreatePlan(_player, recipe, world, CraftingPreference.Cheapest);

        Assert.False(plan.HasEnoughResources);
        Assert.False(plan.CanCraft);
    }

    [Fact]
    public void IngredientRequirement_OfNone_Throws()
    {
        Assert.Throws<ArgumentException>("amount", () => new IngredientRequirement(typeof(TestIngredient), 0));
    }
}
