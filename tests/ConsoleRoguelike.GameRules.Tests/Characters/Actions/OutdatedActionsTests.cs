namespace ConsoleRoguelike.GameRules.Tests.Characters.Actions;

/// <summary>
/// Actions chosen on a world that changed before they were performed: the counterpart left, the item is someone else's, the performer
/// moved or someone else is on the target's tile.
/// </summary>
public class OutdatedActionsTests
{
    public enum TargetedAction
    {
        Attack,
        Ability,
        Item
    }

    private static readonly Point TargetPosition = new Point(2, 1);

    private readonly EventBag _eventBag = new EventBag();
    private readonly TestPlayer _player = new TestPlayer();
    private readonly TestHumanoid _other = new TestHumanoid("Other");
    private readonly World _world;

    public OutdatedActionsTests()
    {
        _world = new TestWorldBuilder().WithHero(_player, new Point(1, 1)).WithInhabitant(_other, TargetPosition).Build();
        _player.AlterGold(1000, _eventBag);
        _other.AlterGold(1000, _eventBag);
    }

    private static T Give<T>(Humanoid owner, T item) where T : Item
    {
        owner.AddItem(item);
        return item;
    }

    private CharacterAction Aim(TargetedAction kind, TileInhabitant intendedTarget, Humanoid performer = null)
    {
        return kind switch
        {
            TargetedAction.Attack => new MeleeAttackAction(TargetPosition, intendedTarget),
            TargetedAction.Ability => new CastTileTargetAbilityAction(new TestTileTargetAbility(), TargetPosition, intendedTarget),
            TargetedAction.Item => new UseItemOnTileAction(Give(performer ?? _player, new TestUsableOnTileItem()), TargetPosition, intendedTarget),
            _ => throw new ArgumentException($"Unknown action {kind}"),
        };
    }

    [Fact]
    public void Buy_FromWhoLeftTheMap_IsInvalid()
    {
        BuyItemsAction action = new BuyItemsAction(new List<Item> { Give(_other, TestItems.Create()) }, _other);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_player, _world));

        _world.RemoveCharacter(_other);

        Assert.IsType<InvalidTargetResult>(action.Validate(_player, _world));
    }

    [Fact]
    public void Sell_ToWhoLeftTheMap_IsInvalid()
    {
        SellItemsAction action = new SellItemsAction(new List<Item> { Give(_player, TestItems.Create()) }, _other);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_player, _world));

        _world.RemoveCharacter(_other);

        Assert.IsType<InvalidTargetResult>(action.Validate(_player, _world));
    }

    [Fact]
    public void Buy_FromWhoRefusesTheCustomer_IsInvalid()
    {
        RefusingTrader trader = new RefusingTrader();
        _world.CurrentMap.AddInhabitant(trader, new Point(1, 2));

        Assert.IsType<InvalidTargetResult>(new BuyItemsAction(new List<Item> { Give(trader, TestItems.Create()) }, trader).Validate(_player, _world));
    }

    [Fact]
    public void Sell_ToWhoRefusesTheCustomer_IsInvalid()
    {
        RefusingTrader trader = new RefusingTrader();
        _world.CurrentMap.AddInhabitant(trader, new Point(1, 2));
        trader.AlterGold(1000, _eventBag);

        Assert.IsType<InvalidTargetResult>(new SellItemsAction(new List<Item> { Give(_player, TestItems.Create()) }, trader).Validate(_player, _world));
    }

    [Fact]
    public void Steal_FromWhoLeftTheMap_IsInvalidInsteadOfThrowing()
    {
        StealItemsAction action = new StealItemsAction(new List<Item> { Give(_other, TestItems.Create()) }, _other);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_player, _world));

        _world.RemoveCharacter(_other);

        Assert.IsType<InvalidTargetResult>(action.Validate(_player, _world));
    }

    [Fact]
    public void Loot_AfterWalkingAwayFromThePile_IsOutOfRange()
    {
        Item item = TestItems.Create();
        _world.CurrentMap.AddItem(item, new Point(1, 1), _eventBag);
        LootItemsFromTileAction action = new LootItemsFromTileAction(new List<Item> { item }, new Point(1, 1));
        Assert.IsType<SuccessfulActionResult>(action.Validate(_player, _world));

        _world.CurrentMap.MoveInhabitant(_player, new Point(1, 2));

        Assert.IsType<OutOfRangeResult>(action.Validate(_player, _world));
    }

    [Fact]
    public void UseOnSelf_AnItemThatWasStolen_IsNotFound()
    {
        TestUsableOnSelfItem item = Give(_player, new TestUsableOnSelfItem());
        UseItemOnSelfAction action = new UseItemOnSelfAction(item);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_player, _world));

        _player.RemoveItem(item);

        Assert.Equal(new ItemNotFoundResult(item), action.Validate(_player, _world));
    }

    [Fact]
    public void UseOnTile_AnItemThatWasStolen_IsNotFound()
    {
        TestUsableOnTileItem item = Give(_player, new TestUsableOnTileItem());
        UseItemOnTileAction action = new UseItemOnTileAction(item, TargetPosition, _other);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_player, _world));

        _player.RemoveItem(item);

        Assert.Equal(new ItemNotFoundResult(item), action.Validate(_player, _world));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UseOnItem_WhenTheItemOrItsTargetWasStolen_IsNotFound(bool itemIsStolen)
    {
        TestUsableOnItemItem item = Give(_player, new TestUsableOnItemItem());
        Item target = Give(_player, TestItems.Create());
        UseItemOnItemAction action = new UseItemOnItemAction(item, target);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_player, _world));

        Item stolen = itemIsStolen ? item : target;
        _player.RemoveItem(stolen);

        Assert.Equal(new ItemNotFoundResult(stolen), action.Validate(_player, _world));
    }

    [Fact]
    public void CastOnItem_AnItemThatWasStolen_IsNotFound()
    {
        Item item = Give(_player, TestItems.Create());
        CastItemTargetAbilityAction action = new CastItemTargetAbilityAction(new TestItemTargetAbility(), item);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_player, _world));

        _player.RemoveItem(item);

        Assert.Equal(new ItemNotFoundResult(item), action.Validate(_player, _world));
    }

    [Fact]
    public void Equip_WhatAPlayerDoesNotHave_IsNotFound_AndNpcsStillCan()
    {
        TestEquipment sword = new TestEquipment(BodyPart.MainHand);
        EquipItemAction action = new EquipItemAction(sword, BodyPart.MainHand);

        Assert.Equal(new ItemNotFoundResult(sword), action.Validate(_player, _world));
        Assert.IsType<SuccessfulActionResult>(action.Validate(_other, _world));

        _player.AddItem(sword);

        Assert.IsType<SuccessfulActionResult>(action.Validate(_player, _world));
    }

    [Theory]
    [InlineData(TargetedAction.Attack)]
    [InlineData(TargetedAction.Ability)]
    [InlineData(TargetedAction.Item)]
    public void Targeting_TheTargetIsStillThere_IsValid(TargetedAction kind)
    {
        Assert.IsType<SuccessfulActionResult>(Aim(kind, _other).Validate(_player, _world));
    }

    [Theory]
    [InlineData(TargetedAction.Attack)]
    [InlineData(TargetedAction.Ability)]
    [InlineData(TargetedAction.Item)]
    public void Targeting_SomeoneTookTheTargetsPlace_IsInvalid(TargetedAction kind)
    {
        CharacterAction action = Aim(kind, _other);

        _world.RemoveCharacter(_other);
        _world.CurrentMap.AddInhabitant(new TestHumanoid("Citizen"), TargetPosition);

        Assert.IsType<InvalidTargetResult>(action.Validate(_player, _world));
    }

    [Theory]
    [InlineData(TargetedAction.Attack)]
    [InlineData(TargetedAction.Ability)]
    [InlineData(TargetedAction.Item)]
    public void Targeting_AHeadstoneTookTheTargetsPlace_IsInvalid(TargetedAction kind)
    {
        CharacterAction action = Aim(kind, _other);

        _world.RemoveCharacter(_other);
        _world.CurrentMap.AddInhabitant(new Headstone(Guid.NewGuid(), new TestPlayer("Dead")), TargetPosition);

        Assert.IsType<InvalidTargetResult>(action.Validate(_player, _world));
    }

    [Theory]
    [InlineData(TargetedAction.Attack)]
    [InlineData(TargetedAction.Ability)]
    [InlineData(TargetedAction.Item)]
    public void Targeting_TheTargetLeftAndNobodyIsThere_IsInvalid(TargetedAction kind)
    {
        CharacterAction action = Aim(kind, _other);

        _world.RemoveCharacter(_other);

        Assert.IsType<InvalidTargetResult>(action.Validate(_player, _world));
    }

    [Theory]
    [InlineData(TargetedAction.Attack)]
    [InlineData(TargetedAction.Ability)]
    [InlineData(TargetedAction.Item)]
    public void Targeting_SomeoneSteppedWhereAPlayerAimedAtNobody_IsInvalid(TargetedAction kind)
    {
        Assert.IsType<InvalidTargetResult>(Aim(kind, null).Validate(_player, _world));
    }

    [Theory]
    [InlineData(TargetedAction.Ability)]
    [InlineData(TargetedAction.Item)]
    public void Targeting_AnEmptyTileThatIsStillEmpty_IsUpToTheAbilityOrItem(TargetedAction kind)
    {
        _world.RemoveCharacter(_other);

        Assert.IsType<SuccessfulActionResult>(Aim(kind, null).Validate(_player, _world));
    }

    [Theory]
    [InlineData(TargetedAction.Attack)]
    [InlineData(TargetedAction.Ability)]
    [InlineData(TargetedAction.Item)]
    public void Targeting_NpcsDoNotNeedToSayWhom(TargetedAction kind)
    {
        TestHumanoid npc = new TestHumanoid("Npc");
        _world.CurrentMap.AddInhabitant(npc, new Point(2, 2));

        Assert.IsType<SuccessfulActionResult>(Aim(kind, null, npc).Validate(npc, _world));
    }

    private class RefusingTrader : TestHumanoid
    {
        public override bool RefusesService(Character customer, World world)
        {
            return true;
        }
    }
}
