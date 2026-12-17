namespace ConsoleRoguelike.GameRules.Tests.Characters.Actions;

/// <summary>
/// <see cref="UseItemOnSelfAction"/>, <see cref="UseItemOnTileAction"/> and <see cref="UseItemOnItemAction"/>.
/// </summary>
public class UseItemActionsTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestHumanoid _user = new TestHumanoid();
    private readonly TestCreature _creature = new TestCreature();
    private readonly World _world;

    public UseItemActionsTests()
    {
        _world = new TestWorldBuilder().WithInhabitant(_user, new Point(1, 1)).WithInhabitant(_creature, new Point(3, 3)).Build();
    }

    private T Owned<T>(T item) where T : Item
    {
        _user.AddItem(item);
        return item;
    }

    [Fact]
    public void Constructors_NullItem_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new UseItemOnSelfAction(null));
        Assert.Throws<ArgumentNullException>(() => new UseItemOnTileAction(null, new Point(0, 0)));
        Assert.Throws<ArgumentNullException>(() => new UseItemOnItemAction(null, TestItems.Create()));
    }

    [Fact]
    public void GetActionCosts_ReturnsACopyOfTheItemUseCost()
    {
        TestUsableOnSelfItem item = new TestUsableOnSelfItem();

        Dictionary<CharacterResource, int> costs = new UseItemOnSelfAction(item).GetActionCosts(_user);
        costs[CharacterResource.Food] = 999;

        Assert.Equal(15, item.UseCost[CharacterResource.Food]);
        Assert.Equal(20, new UseItemOnTileAction(new TestUsableOnTileItem(), new Point(0, 0)).GetActionCosts(_user)[CharacterResource.Food]);
        Assert.Equal(25, new UseItemOnItemAction(new TestUsableOnItemItem(), TestItems.Create()).GetActionCosts(_user)[CharacterResource.Food]);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ConsumesTurn_FollowsTheItem(bool consumesTurn)
    {
        Assert.Equal(consumesTurn, new UseItemOnSelfAction(new TestUsableOnSelfItem { ConsumesTurn = consumesTurn }).ConsumesTurn);
        Assert.Equal(consumesTurn, new UseItemOnTileAction(new TestUsableOnTileItem { ConsumesTurn = consumesTurn }, new Point(0, 0)).ConsumesTurn);
        Assert.Equal(consumesTurn, new UseItemOnItemAction(new TestUsableOnItemItem { ConsumesTurn = consumesTurn }, TestItems.Create()).ConsumesTurn);
    }

    [Fact]
    public void Validate_NonHumanoidPerformer_ReturnsInvalidPerformer()
    {
        Assert.IsType<InvalidPerformerResult>(new UseItemOnSelfAction(new TestUsableOnSelfItem()).Validate(_creature, _world));
        Assert.IsType<InvalidPerformerResult>(new UseItemOnTileAction(new TestUsableOnTileItem(), new Point(0, 0)).Validate(_creature, _world));
        Assert.IsType<InvalidPerformerResult>(new UseItemOnItemAction(new TestUsableOnItemItem(), TestItems.Create()).Validate(_creature, _world));
    }

    [Fact]
    public void Validate_HumanoidPerformer_ReturnsTheItemValidation()
    {
        OutOfRangeResult result = new OutOfRangeResult();
        Item target = Owned(TestItems.Create());

        Assert.Same(result, new UseItemOnSelfAction(Owned(new TestUsableOnSelfItem { ValidationResult = result })).Validate(_user, _world));
        Assert.Same(result, new UseItemOnTileAction(Owned(new TestUsableOnTileItem { ValidationResult = result }), new Point(0, 0)).Validate(_user, _world));
        Assert.Same(result, new UseItemOnItemAction(Owned(new TestUsableOnItemItem { ValidationResult = result }), target).Validate(_user, _world));
    }

    [Fact]
    public void UseOnSelf_Perform_UsesThenFinishesTheItem()
    {
        TestUsableOnSelfItem item = new TestUsableOnSelfItem();

        new UseItemOnSelfAction(item).Perform(_user, _world, _eventBag);

        Assert.Equal(new[] { "Use", "AfterUsed" }, item.Calls);
    }

    [Fact]
    public void UseOnTile_Perform_UsesThenFinishesTheItemOnTheTargetTile()
    {
        TestUsableOnTileItem item = new TestUsableOnTileItem();

        new UseItemOnTileAction(item, new Point(4, 2)).Perform(_user, _world, _eventBag);

        Assert.Equal(new[] { ("Use", new Point(4, 2)), ("AfterUsed", new Point(4, 2)) }, item.Calls);
    }

    [Fact]
    public void UseOnItem_Perform_UsesThenFinishesTheItemOnTheTargetItem()
    {
        TestUsableOnItemItem item = new TestUsableOnItemItem();
        Item target = TestItems.Create();

        new UseItemOnItemAction(item, target).Perform(_user, _world, _eventBag);

        Assert.Equal(new[] { ("Use", target), ("AfterUsed", target) }, item.Calls);
    }

    [Fact]
    public void UseOnTile_Validate_TileOutOfSight_ReturnsOutOfLineOfSightWhateverTheItemSays()
    {
        World world = new TestWorldBuilder().WithInhabitant(_user, new Point(1, 1)).WithTile(new Point(2, 1), Tile.StoneWall).Build();

        Assert.IsType<OutOfLineOfSightResult>(new UseItemOnTileAction(Owned(new TestUsableOnTileItem()), new Point(3, 1)).Validate(_user, world));
        Assert.IsType<OutOfLineOfSightResult>(new UseItemOnTileAction(Owned(new TestUsableOnTileItem { ValidationResult = new InvalidTargetResult() }), new Point(3, 1)).Validate(_user, world));
        Assert.IsType<OutOfLineOfSightResult>(new UseItemOnTileAction(Owned(new TestUsableOnTileItem()), new Point(1, 8)).Validate(_user, world));
        Assert.IsType<SuccessfulActionResult>(new UseItemOnTileAction(Owned(new TestUsableOnTileItem()), new Point(1, 7)).Validate(_user, world));
    }
}
