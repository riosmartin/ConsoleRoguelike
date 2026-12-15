namespace ConsoleRoguelike.Demo.Tests.Items;

public class BaseBerryTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly Hero _user = TestCharacters.CreateHero();
    private readonly World _world = new TestWorldBuilder().Build();

    public static TheoryData<BaseBerry, CharacterResource> BerriesAndManaTypes => new TheoryData<BaseBerry, CharacterResource>
    {
        { new BlackBerry(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)), CharacterResource.BlackMana },
        { new BlueBerry(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)), CharacterResource.BlueMana },
        { new GreenBerry(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)), CharacterResource.GreenMana },
        { new RedBerry(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)), CharacterResource.RedMana },
    };

    [Theory]
    [MemberData(nameof(BerriesAndManaTypes))]
    public void Berry_RestoresItsManaType(BaseBerry berry, CharacterResource expectedManaType)
    {
        Assert.Equal(expectedManaType, berry.ManaType);
        Assert.Equal(ItemCategory.ConsumableFoodIngredient, berry.Category);
        Assert.Equal(0.05f, berry.Weight);
        Assert.Equal(5, berry.BaseValue);
        Assert.Equal(new Dictionary<CharacterResource, int> { { CharacterResource.Sp, 25 } }, berry.UseCost);
    }

    [Theory]
    [InlineData(0, 0, 3, 1)]
    [InlineData(100, 100, 6, 2)]
    public void Restorations_ScaleWithConditionAndQuality(int condition, int quality, int expectedMana, int expectedFood)
    {
        RedBerry berry = new RedBerry(Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality));

        Assert.Equal(expectedMana, berry.GetManaRestoration());
        Assert.Equal(expectedFood, berry.GetFoodRestoration());
    }

    [Fact]
    public void Use_RestoresManaAndFoodAndEmitsAnEvent()
    {
        RedBerry berry = new RedBerry(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(100));
        _user.AlterResourceMaxValue(CharacterResource.RedMana, 50, _eventBag);
        _user.AlterResourceCurrentValue(CharacterResource.Food, -10, _eventBag);

        berry.Use(_user, _world, _eventBag);

        Assert.Equal(6, _user.GetResourceCurrentValue(CharacterResource.RedMana));
        Assert.Equal(92, _user.GetResourceCurrentValue(CharacterResource.Food));
        BerryConsumedEvent consumedEvent = Assert.IsType<BerryConsumedEvent>(_eventBag.Events.Last());
        Assert.Equal(new BerryConsumedEvent(_user, berry, 6, 2, CharacterResource.RedMana), consumedEvent);
    }

    [Fact]
    public void ValidateUse_AlwaysSucceeds()
    {
        RedBerry berry = new RedBerry(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0));

        Assert.IsType<SuccessfulActionResult>(berry.ValidateUse(_user, _world));
    }

    [Fact]
    public void AfterUsed_RemovesTheBerryFromTheInventory()
    {
        RedBerry berry = new RedBerry(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0));
        _user.AddItem(berry);

        berry.AfterUsed(_user, _world, _eventBag);

        Assert.False(_user.HasItem(berry));
    }

    [Fact]
    public void PurpleBerry_IsConsumedWithoutRestoringAnything()
    {
        PurpleBerry berry = new PurpleBerry(Guid.NewGuid(), new ItemCondition(50), new ItemQuality(50));
        _user.AddItem(berry);
        _user.AlterResourceCurrentValue(CharacterResource.Food, -10, _eventBag);

        Assert.IsType<SuccessfulActionResult>(berry.ValidateUse(_user, _world));
        berry.Use(_user, _world, _eventBag);
        berry.AfterUsed(_user, _world, _eventBag);

        Assert.Equal(ItemCategory.ConsumableFoodIngredient, berry.Category);
        Assert.Equal(90, _user.GetResourceCurrentValue(CharacterResource.Food));
        Assert.Equal(new FoodConsumedEvent(_user, berry, 0), Assert.Single(_eventBag.Events.OfType<FoodConsumedEvent>()));
        Assert.False(_user.HasItem(berry));
    }
}
