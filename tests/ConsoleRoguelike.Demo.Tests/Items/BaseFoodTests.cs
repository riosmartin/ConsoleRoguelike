namespace ConsoleRoguelike.Demo.Tests.Items;

public class BaseFoodTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly Hero _user = TestCharacters.CreateHero();
    private readonly World _world = new TestWorldBuilder().Build();

    private static Apple CreateApple(int condition = 0, int quality = 0)
    {
        return new Apple(Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality));
    }

    [Fact]
    public void Apple_IsAFoodIngredientUsedOnSelf()
    {
        Apple apple = CreateApple();

        Assert.Equal(ItemCategory.ConsumableFoodIngredient, apple.Category);
        Assert.Equal(0.15f, apple.Weight);
        Assert.Equal(15, apple.BaseValue);
        Assert.Equal(5, apple.BaseFoodValue);
        Assert.Equal(new Dictionary<CharacterResource, int> { { CharacterResource.Sp, 25 } }, apple.UseCost);
        Assert.Equal(0, apple.Cooldown);
        Assert.Equal(0, apple.RemainingCooldown);
    }

    [Theory]
    [InlineData(0, 0, 5)]
    [InlineData(100, 0, 7)]
    [InlineData(100, 100, 10)]
    public void GetAdjustedFoodValue_ScalesWithConditionAndQuality(int condition, int quality, int expected)
    {
        Assert.Equal(expected, CreateApple(condition, quality).GetAdjustedFoodValue(_user));
    }

    [Fact]
    public void ValidateUse_FoodAlreadyFull_ReturnsResourceAlreadyFull()
    {
        ActionResult result = CreateApple().ValidateUse(_user, _world);

        Assert.Equal(new ResourceAlreadyFullResult(_user, CharacterResource.Food), result);
    }

    [Fact]
    public void ValidateUse_FoodNotFull_Succeeds()
    {
        _user.AlterResourceCurrentValue(CharacterResource.Food, -1, _eventBag);

        Assert.IsType<SuccessfulActionResult>(CreateApple().ValidateUse(_user, _world));
    }

    [Fact]
    public void Use_RestoresFood()
    {
        _user.AlterResourceCurrentValue(CharacterResource.Food, -20, _eventBag);

        CreateApple(100, 100).Use(_user, _world, _eventBag);

        Assert.Equal(90, _user.GetResourceCurrentValue(CharacterResource.Food));
        Assert.Contains(_eventBag.Events, x => x is CharacterResourceCurrentValueChangedEvent changed && changed.Attribute == CharacterResource.Food && changed.Delta == 10);
    }

    [Fact]
    public void Use_DoesNotExceedMaxFood()
    {
        _user.AlterResourceCurrentValue(CharacterResource.Food, -2, _eventBag);

        CreateApple().Use(_user, _world, _eventBag);

        Assert.Equal(100, _user.GetResourceCurrentValue(CharacterResource.Food));
        Assert.Equal(2, Assert.Single(_eventBag.Events.OfType<FoodConsumedEvent>()).FoodRestored);
    }

    public static TheoryData<BaseFood> Foods => new TheoryData<BaseFood>
    {
        CreateApple(),
        new RawMeat(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)),
        new RottenMatter(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)),
    };

    [Theory]
    [MemberData(nameof(Foods))]
    public void AfterUsed_RemovesTheFoodFromTheInventory(BaseFood food)
    {
        _user.AddItem(food);

        food.AfterUsed(_user, _world, _eventBag);

        Assert.False(_user.HasItem(food));
    }

    [Fact]
    public void RawMeatAndRottenMatter_RestoreTheirOwnFoodValues()
    {
        RawMeat rawMeat = new RawMeat(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0));
        RottenMatter rottenMatter = new RottenMatter(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0));

        Assert.Equal(5, rawMeat.GetAdjustedFoodValue(_user));
        Assert.Equal(3, rottenMatter.GetAdjustedFoodValue(_user));
    }

    [Fact]
    public void UseItemOnSelfAction_EatingAnApple_RestoresFoodAndConsumesIt()
    {
        Apple apple = CreateApple(100, 100);
        _user.AddItem(apple);
        _user.AlterResourceCurrentValue(CharacterResource.Food, -50, _eventBag);
        UseItemOnSelfAction action = new UseItemOnSelfAction(apple);

        Assert.IsType<SuccessfulActionResult>(action.Validate(_user, _world));
        _user.PerformAction(action, _world, _eventBag);

        Assert.Equal(60, _user.GetResourceCurrentValue(CharacterResource.Food));
        Assert.False(_user.HasItem(apple));
        Assert.Equal(75, _user.GetResourceCurrentValue(CharacterResource.Sp));
    }
}
