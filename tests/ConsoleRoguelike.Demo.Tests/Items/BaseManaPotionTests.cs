namespace ConsoleRoguelike.Demo.Tests.Items;

/// <summary>
/// Covers <see cref="BasePotion"/> and <see cref="BaseManaPotion"/> through the concrete potions.
/// </summary>
public class BaseManaPotionTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly Hero _user = TestCharacters.CreateHero();
    private readonly World _world = new TestWorldBuilder().Build();

    public BaseManaPotionTests()
    {
        foreach (CharacterResource mana in new[] { CharacterResource.RedMana, CharacterResource.BlueMana, CharacterResource.GreenMana, CharacterResource.BlackMana })
        {
            _user.AlterResourceMaxValue(mana, 50, _eventBag);
        }
    }

    [Fact]
    public void Constructor_UsesTheGivenId()
    {
        Guid id = Guid.NewGuid();

        RedPotion potion = new RedPotion(id, new ItemCondition(0), new ItemQuality(0));

        Assert.Equal(id, potion.Id);
    }

    [Fact]
    public void Potion_IsAConsumablePotionUsedOnSelf()
    {
        RedPotion potion = new RedPotion(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0));

        Assert.Equal(ItemCategory.ConsumablePotion, potion.Category);
        Assert.Equal(0.2f, potion.Weight);
        Assert.Equal(35, potion.BaseValue);
        Assert.Equal(new Dictionary<CharacterResource, int> { { CharacterResource.Sp, 25 } }, potion.UseCost);
    }

    public static TheoryData<BaseManaPotion, CharacterResource[]> PotionsAndManaTypes => new TheoryData<BaseManaPotion, CharacterResource[]>
    {
        { new RedPotion(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)), new[] { CharacterResource.RedMana } },
        { new BluePotion(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)), new[] { CharacterResource.BlueMana } },
        { new GreenPotion(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)), new[] { CharacterResource.GreenMana } },
        { new BlackPotion(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)), new[] { CharacterResource.BlackMana } },
        { new MulticolorPotion(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)), new[] { CharacterResource.BlackMana, CharacterResource.BlueMana, CharacterResource.RedMana, CharacterResource.GreenMana } },
    };

    [Theory]
    [MemberData(nameof(PotionsAndManaTypes))]
    public void Potion_RestoresItsManaTypes(BaseManaPotion potion, CharacterResource[] expectedManaTypes)
    {
        Assert.Equal(expectedManaTypes, potion.ManaTypes);
    }

    [Theory]
    [InlineData(CharacterResource.Hp)]
    [InlineData(CharacterResource.Sp)]
    [InlineData(CharacterResource.Food)]
    public void Constructor_NonManaResource_Throws(CharacterResource resource)
    {
        Assert.Throws<Exception>(() => new TestManaPotion(resource));
        Assert.Throws<Exception>(() => new TestManaPotion(new List<CharacterResource> { CharacterResource.RedMana, resource }));
    }

    [Theory]
    [InlineData(0, 0, 15)]
    [InlineData(100, 100, 30)]
    public void Use_RestoresEveryManaTypeByTheAdjustedRestoration(int condition, int quality, int expected)
    {
        MulticolorPotion potion = new MulticolorPotion(Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality));

        potion.Use(_user, _world, _eventBag);

        Assert.All(potion.ManaTypes, x => Assert.Equal(expected, _user.GetResourceCurrentValue(x)));
    }

    [Fact]
    public void Use_OnlyRestoresItsOwnManaType()
    {
        RedPotion potion = new RedPotion(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0));

        potion.Use(_user, _world, _eventBag);

        Assert.Equal(15, _user.GetResourceCurrentValue(CharacterResource.RedMana));
        Assert.Equal(0, _user.GetResourceCurrentValue(CharacterResource.BlueMana));
    }

    [Fact]
    public void Use_EmitsTheActualRestorationForEachManaType()
    {
        MulticolorPotion potion = new MulticolorPotion(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0));
        _user.AlterResourceCurrentValue(CharacterResource.RedMana, 48, _eventBag);
        _user.AlterResourceCurrentValue(CharacterResource.GreenMana, 50, _eventBag);

        potion.Use(_user, _world, _eventBag);

        PotionConsumedEvent consumedEvent = Assert.IsType<PotionConsumedEvent>(_eventBag.Events.Last());
        Assert.Same(_user, consumedEvent.Consumer);
        Assert.Same(potion, consumedEvent.Potion);
        Assert.Equal(15, consumedEvent.ManaRestored[CharacterResource.BlackMana]);
        Assert.Equal(15, consumedEvent.ManaRestored[CharacterResource.BlueMana]);
        Assert.Equal(2, consumedEvent.ManaRestored[CharacterResource.RedMana]);
        Assert.Equal(0, consumedEvent.ManaRestored[CharacterResource.GreenMana]);
    }

    [Fact]
    public void ValidateUse_SucceedsEvenWithFullMana()
    {
        RedPotion potion = new RedPotion(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0));
        _user.AlterResourceCurrentValue(CharacterResource.RedMana, 50, _eventBag);

        Assert.IsType<SuccessfulActionResult>(potion.ValidateUse(_user, _world));
    }

    [Fact]
    public void AfterUsed_ReplacesThePotionWithAnEmptyFlask()
    {
        RedPotion potion = new RedPotion(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0));
        _user.AddItem(potion);

        potion.AfterUsed(_user, _world, _eventBag);

        Assert.False(_user.HasItem(potion));
        EmptyFlask flask = Assert.IsType<EmptyFlask>(Assert.Single(_user.GetItems()));
        Assert.Equal(100, flask.Condition.CurrentValue);
        Assert.Equal(100, flask.Quality.CurrentValue);
        Assert.Equal(ItemCategory.Misc, flask.Category);
    }
}
