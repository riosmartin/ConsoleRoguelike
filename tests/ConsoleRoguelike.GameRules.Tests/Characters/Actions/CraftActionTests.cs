using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.GameRules.Tests.Characters.Actions;

public class CraftActionTests
{
    private static readonly Point Position = new Point(5, 5);

    private readonly TestPlayer _player = new TestPlayer("Ana");
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestWorldBuilder _builder = new TestWorldBuilder();
    private readonly TestIngredient _ingredient = new TestIngredient(condition: 80, quality: 60);

    private static TestRecipe CreateRecipe(int redManaCost = 0)
    {
        return new TestRecipe
        {
            IsKnownFromStart = true,
            Requirements = new CraftingRequirement[] { new IngredientRequirement(typeof(TestIngredient), 1), new SourceRequirement(CraftingSource.Fire) },
            Costs = redManaCost == 0 ? new Dictionary<CharacterResource, int>() : new Dictionary<CharacterResource, int> { { CharacterResource.RedMana, redManaCost } },
        };
    }

    private CraftAction CreateAction(int redManaCost = 0)
    {
        _player.AddItem(_ingredient);
        return new CraftAction(CreateRecipe(redManaCost), new List<Item> { _ingredient });
    }

    private World BuildWorld()
    {
        return _builder.WithHero(_player, Position).Build();
    }

    [Fact]
    public void Constructor_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>("recipe", () => new CraftAction(null, new List<Item>()));
        Assert.Throws<ArgumentNullException>("ingredients", () => new CraftAction(new TestRecipe(), null));
    }

    [Fact]
    public void ConsumesTurn_AndCostsWhatTheRecipeDoes()
    {
        CraftAction action = CreateAction(redManaCost: 3);

        Assert.True(action.ConsumesTurn);
        Assert.Equal(3, action.GetActionCosts(_player)[CharacterResource.RedMana]);
    }

    [Fact]
    public void Validate_WithEverything_Succeeds()
    {
        _builder.WithTile(Position + new Point(1, 1), Tile.Hearth);
        CraftAction action = CreateAction();

        Assert.IsType<SuccessfulActionResult>(action.Validate(_player, BuildWorld()));
    }

    [Fact]
    public void Validate_NotAPlayer_IsAnInvalidPerformer()
    {
        Assert.IsType<InvalidPerformerResult>(CreateAction().Validate(new TestHumanoid(), BuildWorld()));
    }

    [Fact]
    public void Validate_AnIngredientThatIsGone_IsntFound()
    {
        CraftAction action = CreateAction();
        _player.RemoveItem(_ingredient);

        Assert.Same(_ingredient, Assert.IsType<ItemNotFoundResult>(action.Validate(_player, BuildWorld())).Item);
    }

    [Fact]
    public void Validate_WithoutTheSource_SaysWhichOne()
    {
        Assert.Equal(CraftingSource.Fire, Assert.IsType<CraftingSourceNotFoundResult>(CreateAction().Validate(_player, BuildWorld())).Source);
    }

    [Fact]
    public void Validate_AProviderWhoseManaTheRecipeNeeds_DoesntCount()
    {
        _player.AlterBonusSkill(CharacterSkill.RedMagic, 10, _eventBag);
        _player.AlterResourceCurrentValue(CharacterResource.RedMana, 3, _eventBag);
        _builder.WithAbilities(new TestProviderAbility());
        CraftAction action = CreateAction(redManaCost: 2);

        Assert.IsType<CraftingSourceNotFoundResult>(action.Validate(_player, BuildWorld()));
    }

    [Fact]
    public void Perform_UsesUpTheIngredientsAndMakesTheSignedProduct()
    {
        _builder.WithTile(Position + new Point(0, 1), Tile.Hearth);
        CraftAction action = CreateAction();

        action.Perform(_player, BuildWorld(), _eventBag);

        Item product = Assert.Single(_player.GetItems());
        Assert.IsType<TestProduct>(product);
        Assert.Equal("Ana", product.CrafterName);
        Assert.Equal((80, 60), (product.Condition.CurrentValue, product.Quality.CurrentValue));
        CharacterCraftedItemsEvent crafted = Assert.Single(_eventBag.Events.OfType<CharacterCraftedItemsEvent>());
        Assert.Equal(new[] { _ingredient }, crafted.Ingredients);
        Assert.Equal(new[] { product }, crafted.Products);
        Assert.Same(_player, crafted.Character);
    }

    [Fact]
    public void Perform_UsesTheProviderOnce()
    {
        TestProviderItem provider = new TestProviderItem(CraftingSource.Fire, isSpentByUse: true);
        _player.AddItem(provider);
        CraftAction action = CreateAction();

        action.Perform(_player, BuildWorld(), _eventBag);

        Assert.Equal(1, provider.Uses);
    }

    [Fact]
    public void Perform_ThroughTheEngine_PaysTheRecipeAndTheProviderAndEndsTheTurn()
    {
        _player.AlterBonusSkill(CharacterSkill.RedMagic, 10, _eventBag);
        _player.AlterResourceCurrentValue(CharacterResource.RedMana, 4, _eventBag);
        _builder.WithAbilities(new TestProviderAbility());
        CraftAction action = CreateAction(redManaCost: 2);
        World world = BuildWorld();
        _player.StartTurn(world, _eventBag);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_player, world));

        _player.PerformAction(action, world, _eventBag);

        //With exactly the mana of both: what the recipe cost isn't counted twice.
        Assert.Equal(0, _player.GetResourceCurrentValue(CharacterResource.RedMana));
        Assert.IsType<TestProduct>(Assert.Single(_player.GetItems()));
        Assert.Equal(TurnState.EndingTurn, _player.TurnState);
    }

    [Fact]
    public void Perform_AnIngredientEquippedAfterChoosing_IsUnequipped()
    {
        TestEquippableIngredient equippable = new TestEquippableIngredient();
        _player.AddItem(equippable);
        TestRecipe recipe = new TestRecipe { Requirements = new CraftingRequirement[] { new IngredientRequirement(typeof(TestGroup), 1) } };
        CraftAction action = new CraftAction(recipe, new List<Item> { equippable });
        _player.EquipItem(equippable, BodyPart.OffHand, _eventBag);

        action.Perform(_player, BuildWorld(), _eventBag);

        Assert.Null(_player.GetEquipment(BodyPart.OffHand));
    }

    [Fact]
    public void Validate_RecipeRequiresBaseSkillOrLearning()
    {
        _builder.WithTile(Position + new Point(1, 1), Tile.Hearth);
        _player.AddItem(_ingredient);
        var recipe = new TestRecipe
        {
            UnlockedBy = new[] { new SkillRequirement(CharacterSkill.Swords, 5) },
        };
        CraftAction action = new(recipe, new List<Item> { _ingredient });
        World world = BuildWorld();
        _player.AlterBonusSkill(CharacterSkill.Swords, 5, _eventBag);
        Assert.IsType<NotEnoughSkillResult>(action.Validate(_player, world));
        _player.LearnRecipe(recipe, _eventBag);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_player, world));
    }
}