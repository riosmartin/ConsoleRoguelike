namespace ConsoleRoguelike.GameRules.Tests.Characters.Actions;

/// <summary>
/// <see cref="BuyItemsAction"/> and <see cref="SellItemsAction"/> (their price formulas are covered in <see cref="TradePriceTests"/>).
/// </summary>
public class TradeActionsTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestHumanoid _customer = new TestHumanoid("Customer");
    private readonly TestHumanoid _merchant = new TestHumanoid("Merchant");
    private readonly World _world;

    public TradeActionsTests()
    {
        _world = new TestWorldBuilder().WithInhabitant(_merchant, new Point(1, 1)).Build();
    }

    [Fact]
    public void BuyAndSell_HaveNoActionCosts()
    {
        Assert.Empty(new BuyItemsAction(new List<Item>(), _merchant).GetActionCosts(_customer));
        Assert.Empty(new SellItemsAction(new List<Item>(), _merchant).GetActionCosts(_customer));
    }

    [Fact]
    public void BuyAndSell_DoNotConsumeTheTurn()
    {
        Assert.False(new BuyItemsAction(new List<Item>(), _merchant).ConsumesTurn);
        Assert.False(new SellItemsAction(new List<Item>(), _merchant).ConsumesTurn);
    }

    [Fact]
    public void BuyAndSell_PlayerTrainsPersuasionByTheItemsValue()
    {
        TestPlayer player = new TestPlayer();
        Item item = TestItems.Create(baseValue: 50, condition: 100, quality: 100);
        _merchant.AddItem(item);
        player.AlterGold(1000, _eventBag);
        World world = new TestWorldBuilder().WithHero(player, new Point(1, 2)).WithInhabitant(_merchant, new Point(1, 1)).Build();
        List<Item> items = new List<Item> { item };

        new BuyItemsAction(items, _merchant).Perform(player, world, _eventBag);
        Assert.Equal(16, SkillExperience.CurrentXp(player.GetBaseSkill(CharacterSkill.Persuasion)));
        new SellItemsAction(items, _merchant).Perform(player, world, _eventBag);
        Assert.Equal(32, SkillExperience.CurrentXp(player.GetBaseSkill(CharacterSkill.Persuasion)));
        Assert.Equal(0, _merchant.GetBaseSkill(CharacterSkill.Persuasion));
    }

    [Fact]
    public void Buy_Validate_NonTraderPerformer_ReturnsInvalidPerformer()
    {
        Assert.IsType<InvalidPerformerResult>(new BuyItemsAction(new List<Item>(), _merchant).Validate(new TestCreature(), _world));
    }

    [Fact]
    public void Buy_Validate_SellerDoesNotHaveTheItem_ReturnsItemNotFound()
    {
        _customer.AlterGold(1000, _eventBag);

        Assert.IsType<ItemNotFoundResult>(new BuyItemsAction(new List<Item> { TestItems.Create() }, _merchant).Validate(_customer, _world));
    }

    [Fact]
    public void Buy_Validate_NotEnoughGold_ReturnsInsufficientGold()
    {
        Item item = TestItems.Create(baseValue: 100);
        _merchant.AddItem(item);
        _customer.AlterGold(199, _eventBag);

        Assert.IsType<InsufficientGoldResult>(new BuyItemsAction(new List<Item> { item }, _merchant).Validate(_customer, _world));
    }

    [Fact]
    public void Buy_ExactGold_TransfersItemsAndGold()
    {
        Item first = TestItems.Create(baseValue: 100);
        Item second = TestItems.Create(baseValue: 50);
        _merchant.AddItem(first);
        _merchant.AddItem(second);
        _customer.AlterGold(300, _eventBag);
        EventBag eventBag = new EventBag();
        BuyItemsAction action = new BuyItemsAction(new List<Item> { first, second }, _merchant);

        Assert.IsType<SuccessfulActionResult>(action.Validate(_customer, _world));
        action.Perform(_customer, _world, eventBag);

        Assert.Equal(new[] { first, second }, _customer.GetItems());
        Assert.Empty(_merchant.GetItems());
        Assert.Equal(0, _customer.Gold);
        Assert.Equal(300, _merchant.Gold);
        CharacterBoughtItemsEvent bought = Assert.IsType<CharacterBoughtItemsEvent>(eventBag.Events.Last());
        Assert.Equal(300, bought.TotalBuyPrice);
        Assert.Same(_customer, bought.Character);
    }

    [Fact]
    public void Sell_Constructor_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new SellItemsAction(null, _merchant));
        Assert.Throws<ArgumentNullException>(() => new SellItemsAction(new List<Item>(), null));
    }

    [Fact]
    public void Sell_Validate_FailureCases()
    {
        Item owned = TestItems.Create(baseValue: 100);
        _customer.AddItem(owned);

        Assert.IsType<InvalidPerformerResult>(new SellItemsAction(new List<Item> { owned }, _merchant).Validate(new TestCreature(), _world));
        Assert.IsType<ItemNotFoundResult>(new SellItemsAction(new List<Item> { TestItems.Create() }, _merchant).Validate(_customer, _world));
        Assert.IsType<InsufficientGoldResult>(new SellItemsAction(new List<Item> { owned }, _merchant).Validate(_customer, _world));
    }

    [Fact]
    public void Sell_BuyerWithEnoughGold_TransfersItemsAndGold()
    {
        Item item = TestItems.Create(baseValue: 100);
        _customer.AddItem(item);
        _merchant.AlterGold(50, _eventBag);
        EventBag eventBag = new EventBag();
        SellItemsAction action = new SellItemsAction(new List<Item> { item }, _merchant);

        Assert.IsType<SuccessfulActionResult>(action.Validate(_customer, _world));
        action.Perform(_customer, _world, eventBag);

        Assert.Empty(_customer.GetItems());
        Assert.Equal(new[] { item }, _merchant.GetItems());
        Assert.Equal(50, _customer.Gold);
        Assert.Equal(0, _merchant.Gold);
        Assert.Equal(50, Assert.IsType<CharacterSoldItemsEvent>(eventBag.Events.Last()).TotalSellPrice);
    }

    [Fact]
    public void Sell_UnequipsTheSoldItemAndLeavesTheOtherItemEquipped()
    {
        TestEquipment sold = new TestEquipment(BodyPart.MainHand, BodyPart.OffHand);
        TestEquipment kept = new TestEquipment(BodyPart.MainHand, BodyPart.OffHand);
        _customer.AddItem(sold);
        _customer.AddItem(kept);
        _customer.EquipItem(sold, BodyPart.MainHand, _eventBag);
        _customer.EquipItem(kept, BodyPart.OffHand, _eventBag);
        Item ordinaryItem = TestItems.Create(baseValue: 20);
        _customer.AddItem(ordinaryItem);
        SellItemsAction sale = new SellItemsAction(new List<Item> { sold, ordinaryItem }, _merchant);

        Assert.IsType<InsufficientGoldResult>(sale.Validate(_customer, _world));
        Assert.Same(sold, _customer.GetEquipment(BodyPart.MainHand));

        _merchant.AlterGold(100, _eventBag);
        Assert.IsType<SuccessfulActionResult>(sale.Validate(_customer, _world));
        sale.Perform(_customer, _world, _eventBag);

        Assert.Null(_customer.GetEquipment(BodyPart.MainHand));
        Assert.Same(kept, _customer.GetEquipment(BodyPart.OffHand));
        Assert.Equal(new Item[] { sold, ordinaryItem }, _merchant.GetItems());
        Assert.Same(sold, Assert.Single(_eventBag.Events.OfType<CharacterUnequippedItemEvent>()).Item);
    }

    [Fact]
    public void Buy_UnequipsTheBoughtItemFromTheSeller()
    {
        TestEquipment bought = new TestEquipment(BodyPart.LeftFinger, BodyPart.RightFinger);
        bought.AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 3));
        TestEquipment kept = new TestEquipment(BodyPart.LeftFinger, BodyPart.RightFinger);
        _merchant.AddItem(bought);
        _merchant.AddItem(kept);
        _merchant.EquipItem(bought, BodyPart.RightFinger, _eventBag);
        _merchant.EquipItem(kept, BodyPart.LeftFinger, _eventBag);

        new BuyItemsAction(new List<Item> { bought }, _merchant).Perform(_customer, _world, _eventBag);

        Assert.Null(_merchant.GetEquipment(BodyPart.RightFinger));
        Assert.Same(kept, _merchant.GetEquipment(BodyPart.LeftFinger));
        Assert.Equal(0, _merchant.GetStat(CharacterStat.Dodge));
        Assert.Null(_customer.LocateEquipment(bought));
    }
}
