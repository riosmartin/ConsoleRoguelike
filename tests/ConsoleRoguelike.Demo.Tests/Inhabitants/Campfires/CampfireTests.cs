using ConsoleRoguelike.Demo.Crafting.Recipes;
using ConsoleRoguelike.Demo.Inhabitants.Campfires;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Tests.Inhabitants.Campfires;

/// <summary>
/// The campfire and the kit that lights it.
/// </summary>
public class CampfireTests
{
    private static readonly Point Position = new Point(5, 5);

    private readonly EventBag _eventBag = new EventBag();
    private readonly Hero _hero = new Hero(Guid.NewGuid(), "Ana", 100);
    private readonly TestWorldBuilder _builder = new TestWorldBuilder();
    private readonly CampfireKit _kit = new CampfireKit(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50));

    private World BuildWorld()
    {
        World world = _builder.WithInhabitant(_hero, Position).Build();
        _hero.AddItem(_kit);
        return world;
    }

    [Theory]
    [InlineData(0, -1)]
    [InlineData(1, 1)]
    [InlineData(-1, 0)]
    [InlineData(-1, -1)]
    public void Kit_LightsACampfireAroundTheUser(int x, int y)
    {
        World world = BuildWorld();
        Point target = Position + new Point(x, y);
        UseItemOnTileAction action = new UseItemOnTileAction(_kit, target);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_hero, world));

        action.Perform(_hero, world, _eventBag);

        Campfire campfire = Assert.IsType<Campfire>(world.CurrentMap.GetInhabitantAt(target));
        Assert.Equal(world.CurrentRound + 300, campfire.ExpiresAtRound);
        Assert.Empty(_hero.GetItems());
        Assert.Equal(target, Assert.Single(_eventBag.Events.OfType<CampfirePlacedEvent>()).Position);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(2, 0)]
    public void Kit_FurtherOrUnderTheUser_IsOutOfRange(int x, int y)
    {
        World world = BuildWorld();

        Assert.IsType<OutOfRangeResult>(_kit.ValidateUse(_hero, Position + new Point(x, y), world));
    }

    [Theory]
    [InlineData(Tile.Water)]
    [InlineData(Tile.StoneWall)]
    [InlineData(Tile.Door)]
    [InlineData(Tile.WoodenDoor)]
    public void Kit_OnWhatCantHaveIt_IsInvalid(Tile tile)
    {
        Point target = Position + new Point(1, 0);
        World world = _builder.WithTile(target, tile).WithInhabitant(_hero, Position).Build();

        Assert.IsType<InvalidTargetResult>(_kit.ValidateUse(_hero, target, world));
    }

    [Fact]
    public void Kit_OnSomeone_IsInvalid()
    {
        _builder.WithInhabitant(new Wolf(Guid.NewGuid()), Position + new Point(1, 0));
        World world = BuildWorld();

        Assert.IsType<InvalidTargetResult>(_kit.ValidateUse(_hero, Position + new Point(1, 0), world));
    }

    [Fact]
    public void Kit_OnATransitionOrNextToAWayOut_IsInvalid()
    {
        World world = BuildWorld();
        Point exit = Position + new Point(1, 0);
        world.CurrentMap.AddTransition(exit, new MapTransition(new TileMap(new Tile[4, 4]), new Point(1, 1)));

        Assert.IsType<InvalidTargetResult>(_kit.ValidateUse(_hero, exit, world));
        Assert.IsType<InvalidTargetResult>(_kit.ValidateUse(_hero, Position + new Point(1, 1), world));
    }

    [Fact]
    public void Campfire_GivesFireDiagonallyAndIsNotSpent()
    {
        Campfire campfire = new Campfire(Guid.NewGuid(), 300);
        _builder.WithInhabitant(campfire, Position + new Point(1, 1));
        World world = BuildWorld();
        RawMeat meat = new RawMeat(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50));
        _hero.AddItem(meat);
        CraftAction action = new CraftAction(new CookedMeatRecipe(), new List<Item> { meat });
        Assert.IsType<SuccessfulActionResult>(action.Validate(_hero, world));

        action.Perform(_hero, world, _eventBag);

        Assert.Contains(_hero.GetItems(), x => x is CookedMeat);
        Assert.True(world.CurrentMap.InhabitantExists(campfire));
        Assert.True(campfire.Provides(CraftingSource.Fire));
        Assert.False(campfire.IsSpentByUse);
    }

    [Fact]
    public void Attack_PutsItOut_WithoutDamageNorOnHitEffects()
    {
        Campfire campfire = new Campfire(Guid.NewGuid(), 300);
        Point target = Position + new Point(1, 0);
        _builder.WithInhabitant(campfire, target);
        World world = BuildWorld();
        foreach (BodyPart hand in new[] { BodyPart.MainHand, BodyPart.OffHand })
        {
            ShortSword sword = new ShortSword(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50), Material.Iron);
            sword.AddOnHitEffect(new DealDamageOnHitEffect(DamageType.Magical, 5));
            _hero.AddItem(sword);
            _hero.EquipItem(sword, hand, new EventBag());
        }
        MeleeAttackAction action = new MeleeAttackAction(target, campfire);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_hero, world));

        action.Perform(_hero, world, _eventBag);

        Assert.False(world.CurrentMap.InhabitantExists(campfire));
        Assert.Single(_eventBag.Events.OfType<CampfirePutOutEvent>());
        Assert.Equal(new[] { AttackResultType.Negated, AttackResultType.Ignored }, _eventBag.Events.OfType<MeleeAttackEvent>().Select(x => x.AttackResult.Type));
        Assert.Empty(_eventBag.Events.OfType<DealDamageOnHitEffectEvent>());
    }

    [Fact]
    public void RangedAttack_PutsTheFireOutAndSpendsOneArrow()
    {
        Campfire campfire = new Campfire(Guid.NewGuid(), 300);
        Point target = Position + new Point(2, 0);
        _builder.WithInhabitant(campfire, target);
        World world = BuildWorld();
        LongBow bow = new LongBow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron);
        _hero.EquipItem(bow, BodyPart.MainHand, _eventBag);
        _hero.AddItem(new ConsoleRoguelike.Demo.Items.Instances.Ammunition.Arrow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)));
        RangedAttackAction action = new RangedAttackAction(target, campfire);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_hero, world));
        action.Perform(_hero, world, _eventBag);
        Assert.False(world.CurrentMap.InhabitantExists(campfire));
        Assert.Equal(AttackResultType.Negated, Assert.Single(_eventBag.Events.OfType<RangedAttackEvent>()).AttackResult.Type);
        Assert.DoesNotContain(_hero.GetItems(), x => x.Category == ItemCategory.Ammunition);
    }

    [Fact]
    public void Campfire_RestoredFromItsState_KeepsItsRound()
    {
        Campfire restored = (Campfire)CapturedStates.AssertRoundTrip((Entity)new Campfire(Guid.NewGuid(), 420));

        Assert.Equal(420, restored.ExpiresAtRound);
    }
}
