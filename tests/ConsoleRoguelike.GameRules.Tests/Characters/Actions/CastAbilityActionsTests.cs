namespace ConsoleRoguelike.GameRules.Tests.Characters.Actions;

/// <summary>
/// <see cref="CastSelfTargetAbilityAction"/>, <see cref="CastTileTargetAbilityAction"/> and <see cref="CastItemTargetAbilityAction"/>.
/// </summary>
public class CastAbilityActionsTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestCreature _caster = new TestCreature();
    private readonly World _world;

    public CastAbilityActionsTests()
    {
        _world = new TestWorldBuilder().WithInhabitant(_caster, new Point(1, 1)).Build();
    }

    [Fact]
    public void Constructors_NullAbility_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new CastSelfTargetAbilityAction(null));
        Assert.Throws<ArgumentNullException>(() => new CastTileTargetAbilityAction(null, new Point(0, 0)));
        Assert.Throws<ArgumentNullException>(() => new CastItemTargetAbilityAction(null, TestItems.Create()));
    }

    [Fact]
    public void GetActionCosts_ReturnsACopyOfTheAbilityCosts()
    {
        TestSelfTargetAbility selfAbility = new TestSelfTargetAbility();
        TestTileTargetAbility tileAbility = new TestTileTargetAbility();
        TestItemTargetAbility itemAbility = new TestItemTargetAbility();

        Dictionary<CharacterResource, int> selfCosts = new CastSelfTargetAbilityAction(selfAbility).GetActionCosts(_caster);
        selfCosts.Clear();

        Assert.Single(selfAbility.AbilityCosts);
        Assert.Equal(tileAbility.AbilityCosts, new CastTileTargetAbilityAction(tileAbility, new Point(0, 0)).GetActionCosts(_caster));
        Assert.Equal(itemAbility.AbilityCosts, new CastItemTargetAbilityAction(itemAbility, TestItems.Create()).GetActionCosts(_caster));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ConsumesTurn_FollowsTheAbility(bool consumesTurn)
    {
        Assert.Equal(consumesTurn, new CastSelfTargetAbilityAction(new TestSelfTargetAbility { ConsumesTurn = consumesTurn }).ConsumesTurn);
        Assert.Equal(consumesTurn, new CastTileTargetAbilityAction(new TestTileTargetAbility { ConsumesTurn = consumesTurn }, new Point(0, 0)).ConsumesTurn);
        Assert.Equal(consumesTurn, new CastItemTargetAbilityAction(new TestItemTargetAbility { ConsumesTurn = consumesTurn }, TestItems.Create()).ConsumesTurn);
    }

    [Fact]
    public void Validate_ReturnsTheAbilityValidation()
    {
        InvalidTargetResult result = new InvalidTargetResult();

        Assert.Same(result, new CastSelfTargetAbilityAction(new TestSelfTargetAbility { ValidationResult = result }).Validate(_caster, _world));
        Assert.Same(result, new CastTileTargetAbilityAction(new TestTileTargetAbility { ValidationResult = result }, new Point(0, 0)).Validate(_caster, _world));
        Assert.Same(result, new CastItemTargetAbilityAction(new TestItemTargetAbility { ValidationResult = result }, TestItems.Create()).Validate(_caster, _world));
    }

    [Fact]
    public void Perform_CastsTheAbilityWithItsTarget()
    {
        TestSelfTargetAbility selfAbility = new TestSelfTargetAbility();
        TestTileTargetAbility tileAbility = new TestTileTargetAbility();
        TestItemTargetAbility itemAbility = new TestItemTargetAbility();
        Item target = TestItems.Create();

        new CastSelfTargetAbilityAction(selfAbility).Perform(_caster, _world, _eventBag);
        new CastTileTargetAbilityAction(tileAbility, new Point(5, 6)).Perform(_caster, _world, _eventBag);
        new CastItemTargetAbilityAction(itemAbility, target).Perform(_caster, _world, _eventBag);

        Assert.Equal(new Character[] { _caster }, selfAbility.Casters);
        Assert.Equal(new[] { ((Character)_caster, new Point(5, 6)) }, tileAbility.Casts);
        Assert.Equal(new[] { ((Character)_caster, target) }, itemAbility.Casts);
    }

    [Fact]
    public void Properties_ExposeTheAbilityAndTarget()
    {
        TestTileTargetAbility tileAbility = new TestTileTargetAbility();
        TestItemTargetAbility itemAbility = new TestItemTargetAbility();
        Item target = TestItems.Create();

        CastTileTargetAbilityAction tileAction = new CastTileTargetAbilityAction(tileAbility, new Point(5, 6));
        CastItemTargetAbilityAction itemAction = new CastItemTargetAbilityAction(itemAbility, target);

        Assert.Same(tileAbility, tileAction.Ability);
        Assert.Equal(new Point(5, 6), tileAction.TargetTile);
        Assert.Same(itemAbility, itemAction.Ability);
        Assert.Same(target, itemAction.TargetItem);
    }

    [Fact]
    public void TileTarget_Validate_TileOutOfSight_ReturnsOutOfLineOfSightWhateverTheAbilitySays()
    {
        World world = new TestWorldBuilder().WithInhabitant(_caster, new Point(1, 1)).WithTile(new Point(2, 1), Tile.StoneWall).Build();

        Assert.IsType<OutOfLineOfSightResult>(new CastTileTargetAbilityAction(new TestTileTargetAbility(), new Point(3, 1)).Validate(_caster, world));
        Assert.IsType<OutOfLineOfSightResult>(new CastTileTargetAbilityAction(new TestTileTargetAbility { ValidationResult = new InvalidTargetResult() }, new Point(3, 1)).Validate(_caster, world));
        Assert.IsType<OutOfLineOfSightResult>(new CastTileTargetAbilityAction(new TestTileTargetAbility(), new Point(1, 8)).Validate(_caster, world));
        Assert.IsType<SuccessfulActionResult>(new CastTileTargetAbilityAction(new TestTileTargetAbility(), new Point(1, 7)).Validate(_caster, world));
    }
}
