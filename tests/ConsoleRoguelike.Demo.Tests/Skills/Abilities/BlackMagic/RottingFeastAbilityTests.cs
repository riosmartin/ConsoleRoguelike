namespace ConsoleRoguelike.Demo.Tests.Skills.Abilities.BlackMagic;

public class RottingFeastAbilityTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly RottingFeastAbility _ability = new RottingFeastAbility();
    private readonly Hero _caster = TestCharacters.CreateHero();
    private readonly World _world;

    public RottingFeastAbilityTests()
    {
        _world = new TestWorldBuilder().WithInhabitant(_caster, new Point(1, 1)).Build();
    }

    private static Apple CreateApple(int condition = 0, int quality = 0)
    {
        return new Apple(Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality));
    }

    [Fact]
    public void Ability_IsABlackMagicItemAbility()
    {
        Assert.Equal(CharacterSkill.BlackMagic, _ability.ParentSkill);
        Assert.Equal(1, _ability.MinimumSkillRequired);
        Assert.Equal(5, _ability.Cooldown);
        Assert.Equal(new Dictionary<CharacterResource, int> { { CharacterResource.BlackMana, 1 } }, _ability.AbilityCosts);
        Assert.True(_ability.ConsumesTurn);
    }

    [Theory]
    [InlineData(0, 0, 4, 8)]
    [InlineData(20, 50, 12, 24)]
    public void Healing_ScalesWithIntelligenceAndBlackMagic(int intelligence, int blackMagic, int expectedMin, int expectedMax)
    {
        if (intelligence != 0)
            _caster.AlterAttribute(CharacterAttribute.Intelligence, intelligence, _eventBag);
        if (blackMagic != 0)
            _caster.AlterBonusSkill(CharacterSkill.BlackMagic, blackMagic, _eventBag);

        Assert.Equal(expectedMin, _ability.GetMinHealing(_caster));
        Assert.Equal(expectedMax, _ability.GetMaxHealing(_caster));
    }

    [Theory]
    [InlineData(0, 0, 4)]
    [InlineData(100, 0, 6)]
    [InlineData(100, 100, 8)]
    public void GetTotalHealing_ScalesWithTheFoodConditionAndQuality(int condition, int quality, int expected)
    {
        Assert.Equal(expected, _ability.GetTotalHealing(_caster, CreateApple(condition, quality)));
    }

    [Fact]
    public void ValidateTargetItem_OnlyAcceptsFood()
    {
        Assert.True(_ability.ValidateTargetItem(CreateApple()));
        Assert.True(_ability.ValidateTargetItem(new RedBerry(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0))));
        Assert.False(_ability.ValidateTargetItem(new RedPotion(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0))));
        Assert.False(_ability.ValidateTargetItem(new LongSword(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron)));
    }

    [Fact]
    public void ValidateCasting_Humanoid_Succeeds()
    {
        Assert.IsType<SuccessfulActionResult>(_ability.ValidateCasting(_caster, CreateApple(), _world));
    }

    [Fact]
    public void ValidateCasting_NonHumanoid_ReturnsInvalidPerformer()
    {
        TestCreature creature = new TestCreature();

        Assert.Equal(new InvalidPerformerResult(creature), _ability.ValidateCasting(creature, CreateApple(), _world));
    }

    [Fact]
    public void Cast_TurnsTheFoodIntoRottenMatterAndHeals()
    {
        Apple apple = CreateApple(100, 100);
        _caster.AddItem(apple);
        _caster.AlterResourceCurrentValue(CharacterResource.Hp, -10, _eventBag);

        _ability.Cast(_caster, apple, _world, _eventBag);

        Assert.False(_caster.HasItem(apple));
        RottenMatter rottenMatter = Assert.IsType<RottenMatter>(Assert.Single(_caster.GetItems()));
        Assert.Equal(100, rottenMatter.Condition.CurrentValue);
        Assert.Equal(98, _caster.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(new RottingFeastAbilityEvent(_caster, apple, 8), Assert.Single(_eventBag.Events.OfType<RottingFeastAbilityEvent>()));
        Assert.Equal(16, Assert.Single(_eventBag.Events.OfType<CharacterSkillXpChangedEvent>()).Delta);
    }

    [Fact]
    public void CastItemTargetAbilityAction_PaysTheCostsAndCastsTheAbility()
    {
        Apple apple = CreateApple();
        _caster.AddItem(apple);
        _caster.AlterResourceMaxValue(CharacterResource.BlackMana, 3, _eventBag);
        _caster.AlterResourceCurrentValue(CharacterResource.BlackMana, 3, _eventBag);
        CastItemTargetAbilityAction action = new CastItemTargetAbilityAction(_ability, apple);

        Assert.IsType<NotEnoughSkillResult>(action.Validate(_caster, _world));
        _caster.AlterBonusSkill(CharacterSkill.BlackMagic, 1, _eventBag);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_caster, _world));
        _caster.PerformAction(action, _world, _eventBag);

        Assert.False(_caster.HasItem(apple));
        Assert.Equal(2, _caster.GetResourceCurrentValue(CharacterResource.BlackMana));
    }

    [Fact]
    public void ValidateTargetItem_DoesNotAcceptItsOwnRottenMatter()
    {
        Assert.False(_ability.ValidateTargetItem(new RottenMatter(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(100))));
    }

    [Theory]
    [InlineData(typeof(Carrot), true)]
    [InlineData(typeof(PurpleBerry), true)]
    [InlineData(typeof(Bread), true)]
    [InlineData(typeof(MeatStew), true)]
    [InlineData(typeof(Beer), false)]
    [InlineData(typeof(BlankScroll), false)]
    public void ValidateTargetItem_AcceptsIngredientsBasicFoodAndDishes(Type type, bool expected)
    {
        Assert.Equal(expected, _ability.ValidateTargetItem(DemoItems.Create(type)));
    }
}
