namespace ConsoleRoguelike.Demo.Tests.Items;

/// <summary>
/// Covers <see cref="BaseMagicWand"/> through the <see cref="SparkWand"/>.
/// </summary>
public class BaseMagicWandTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly Hero _user = TestCharacters.CreateHero();
    private readonly Citizen _target = TestCharacters.CreateCitizen();

    private static SparkWand CreateWand(int condition = 50, int quality = 30)
    {
        return new SparkWand(Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality));
    }

    private World CreateWorld()
    {
        return new TestWorldBuilder().WithInhabitant(_user, new Point(1, 1))
                                     .WithInhabitant(_target, new Point(3, 1))
                                     .Build();
    }

    [Fact]
    public void Constructor_TakesUseCostRangeAndCooldownFromTheAbility()
    {
        SparkWand wand = CreateWand();

        Assert.IsType<SparkAbility>(wand.Ability);
        Assert.Equal(ItemCategory.Wand, wand.Category);
        Assert.Equal(150, wand.BaseValue);
        Assert.Equal(0.2f, wand.Weight);
        Assert.Empty(wand.UseCost);
        Assert.True(wand.ConsumesTurn);
        Assert.Equal(3, wand.Range);
        Assert.Equal(0, wand.Cooldown);
    }

    [Fact]
    public void ValidateUse_DelegatesToTheAbility()
    {
        World world = CreateWorld();
        SparkWand wand = CreateWand();

        Assert.IsType<SuccessfulActionResult>(wand.ValidateUse(_user, new Point(3, 1), world));
        Assert.IsType<InvalidTargetResult>(wand.ValidateUse(_user, new Point(2, 2), world));
        Assert.IsType<OutOfRangeResult>(wand.ValidateUse(_user, new Point(9, 9), world));
    }

    [Fact]
    public void Use_CastsTheAbilityOnTheTargetTile()
    {
        World world = CreateWorld();

        CreateWand().Use(_user, new Point(3, 1), world, _eventBag);

        Assert.Equal(80, _target.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.IsType<SparkAbilityEvent>(_eventBag.Events.First());
    }

    [Fact]
    public void AfterUsed_LosesTenCondition()
    {
        SparkWand wand = CreateWand(condition: 50);
        _user.AddItem(wand);

        wand.AfterUsed(_user, new Point(3, 1), CreateWorld(), _eventBag);

        Assert.Equal(40, wand.Condition.CurrentValue);
        Assert.True(_user.HasItem(wand));
    }

    [Theory]
    [InlineData(10)]
    [InlineData(5)]
    public void AfterUsed_ConditionDepleted_BecomesAnInertWandWithTheSameQuality(int condition)
    {
        SparkWand wand = CreateWand(condition, quality: 30);
        _user.AddItem(wand);

        wand.AfterUsed(_user, new Point(3, 1), CreateWorld(), _eventBag);

        Assert.False(_user.HasItem(wand));
        InertWand inertWand = Assert.IsType<InertWand>(Assert.Single(_user.GetItems()));
        Assert.Equal(100, inertWand.Condition.CurrentValue);
        Assert.Equal(30, inertWand.Quality.CurrentValue);
        Assert.Equal(ItemCategory.Misc, inertWand.Category);
    }

    [Fact]
    public void ConditionCost_IsNotUsedByAfterUsed()
    {
        // Confirmed as intended (docs/Architecture.md §9.2 #18): wands lose 10 condition, not ConditionCost.
        Assert.Equal(25, BaseMagicWand.ConditionCost);
    }

    [Fact]
    public void UseItemOnTileAction_ZappingATarget_DamagesItAndWearsTheWand()
    {
        World world = CreateWorld();
        SparkWand wand = CreateWand(condition: 50);
        _user.AddItem(wand);
        UseItemOnTileAction action = new UseItemOnTileAction(wand, new Point(3, 1), _target);

        Assert.IsType<SuccessfulActionResult>(action.Validate(_user, world));
        _user.PerformAction(action, world, _eventBag);

        Assert.Equal(80, _target.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(40, wand.Condition.CurrentValue);
        Assert.Equal(16, SkillExperience.CurrentXp(_user.GetBaseSkill(CharacterSkill.RedMagic)));
    }

    [Fact]
    public void UseItemOnTileAction_TargetBehindAWall_IsOutOfLineOfSight()
    {
        World world = new TestWorldBuilder().WithInhabitant(_user, new Point(1, 1))
                                            .WithInhabitant(_target, new Point(3, 1))
                                            .WithTile(new Point(2, 1), Tile.StoneWall)
                                            .Build();
        SparkWand wand = CreateWand();
        _user.AddItem(wand);

        Assert.IsType<OutOfLineOfSightResult>(new UseItemOnTileAction(wand, new Point(3, 1)).Validate(_user, world));
    }
}
