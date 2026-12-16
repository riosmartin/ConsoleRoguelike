namespace ConsoleRoguelike.GameRules.Tests.Characters.Actions;

/// <summary>
/// Actions that move items between a humanoid, its equipment and the map: drop, loot, equip and unequip.
/// </summary>
public class ItemHandlingActionsTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestHumanoid _humanoid = new TestHumanoid();
    private readonly TestCreature _creature = new TestCreature();
    private readonly Point _position = new Point(2, 2);

    private World CreateWorld()
    {
        return new TestWorldBuilder().WithInhabitant(_humanoid, _position).WithInhabitant(_creature, new Point(5, 5)).Build();
    }

    [Fact]
    public void Costs_EachActionConsumesTheTurnWithoutOtherCosts()
    {
        Item item = TestItems.Create();
        List<CharacterAction> actions = new List<CharacterAction>
        {
            new DropItemsAction(new List<Item> { item }),
            new LootItemsFromTileAction(new List<Item> { item }, _position),
            new EquipItemAction(item, BodyPart.Head),
            new UnequipItemAction(BodyPart.Head),
        };

        Assert.All(actions, x => Assert.True(x.ConsumesTurn));
        Assert.All(actions, x => Assert.Empty(x.GetActionCosts(_humanoid)));
    }

    [Fact]
    public void DropItems_Validate_NonHumanoid_ReturnsInvalidPerformer()
    {
        Assert.IsType<InvalidPerformerResult>(new DropItemsAction(new List<Item>()).Validate(_creature, CreateWorld()));
    }

    [Fact]
    public void DropItems_Validate_ItemNotOwned_ReturnsItemNotFound()
    {
        Item missing = TestItems.Create();
        _humanoid.AddItem(TestItems.Create());

        ItemNotFoundResult result = Assert.IsType<ItemNotFoundResult>(new DropItemsAction(new List<Item> { missing }).Validate(_humanoid, CreateWorld()));
        Assert.Same(missing, result.Item);
    }

    [Fact]
    public void DropItems_Perform_MovesTheItemsToThePerformerTile()
    {
        Item first = TestItems.Create();
        Item second = TestItems.Create();
        _humanoid.AddItem(first);
        _humanoid.AddItem(second);
        World world = CreateWorld();
        DropItemsAction action = new DropItemsAction(new List<Item> { first, second });

        Assert.IsType<SuccessfulActionResult>(action.Validate(_humanoid, world));
        action.Perform(_humanoid, world, _eventBag);

        Assert.Empty(_humanoid.GetItems());
        Assert.Equal(new[] { first, second }, world.CurrentMap.GetItemContainerAt(_position).Items);
        Assert.Collection(_eventBag.Events,
                          x => Assert.IsType<ItemContainerAddedToMapEvent>(x),
                          x => Assert.Equal(_position, Assert.IsType<CharacterDroppedItemsEvent>(x).Position));
    }

    [Fact]
    public void LootItems_Constructor_NullItems_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new LootItemsFromTileAction(null, _position));
    }

    [Fact]
    public void LootItems_Validate_FailureCases()
    {
        World world = CreateWorld();
        Item onTheFloor = TestItems.Create();
        world.CurrentMap.AddItem(onTheFloor, _position, _eventBag);

        Assert.IsType<InvalidPerformerResult>(new LootItemsFromTileAction(new List<Item> { onTheFloor }, _position).Validate(_creature, world));
        Assert.IsType<InvalidActionResult>(new LootItemsFromTileAction(new List<Item>(), _position).Validate(_humanoid, world));
        Assert.Equal(new Point(4, 4), Assert.IsType<ItemContainerNotFoundResult>(new LootItemsFromTileAction(new List<Item> { onTheFloor }, new Point(4, 4)).Validate(_humanoid, world)).Position);
        Assert.IsType<ItemNotFoundResult>(new LootItemsFromTileAction(new List<Item> { TestItems.Create() }, _position).Validate(_humanoid, world));
    }

    [Fact]
    public void LootItems_SomeItems_LeavesTheRestOnTheFloor()
    {
        World world = CreateWorld();
        Item looted = TestItems.Create();
        Item left = TestItems.Create();
        world.CurrentMap.AddItem(looted, _position, _eventBag);
        world.CurrentMap.AddItem(left, _position, _eventBag);
        EventBag eventBag = new EventBag();
        LootItemsFromTileAction action = new LootItemsFromTileAction(new List<Item> { looted }, _position);

        Assert.IsType<SuccessfulActionResult>(action.Validate(_humanoid, world));
        action.Perform(_humanoid, world, eventBag);

        Assert.True(_humanoid.HasItem(looted));
        Assert.Equal(new[] { left }, world.CurrentMap.GetItemContainerAt(_position).Items);
        Assert.IsType<CharacterLootedItemsFromTileEvent>(Assert.Single(eventBag.Events));
    }

    [Fact]
    public void LootItems_AllItems_RemovesTheContainer()
    {
        World world = CreateWorld();
        Item item = TestItems.Create();
        world.CurrentMap.AddItem(item, _position, _eventBag);
        EventBag eventBag = new EventBag();

        new LootItemsFromTileAction(new List<Item> { item }, _position).Perform(_humanoid, world, eventBag);

        Assert.Null(world.CurrentMap.GetItemContainerAt(_position));
        Assert.Collection(eventBag.Events,
                          x => Assert.IsType<ItemContainerRemovedFromMapEvent>(x),
                          x => Assert.IsType<CharacterLootedItemsFromTileEvent>(x));
    }

    [Fact]
    public void LootItems_GoldPouch_BecomesGold()
    {
        World world = CreateWorld();
        GoldPouch pouch = new GoldPouch(Guid.NewGuid(), 12);
        world.CurrentMap.AddItem(pouch, _position, _eventBag);

        new LootItemsFromTileAction(new List<Item> { pouch }, _position).Perform(_humanoid, world, _eventBag);

        Assert.Equal(12, _humanoid.Gold);
    }

    [Fact]
    public void EquipItem_Constructor_NullItem_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new EquipItemAction(null, BodyPart.Head));
    }

    [Fact]
    public void EquipItem_Validate_NonHumanoid_ReturnsInvalidPerformer()
    {
        Assert.IsType<InvalidPerformerResult>(new EquipItemAction(new TestEquipment(BodyPart.Head), BodyPart.Head).Validate(_creature, CreateWorld()));
    }

    [Fact]
    public void EquipItem_Validate_ItemNotOwned_Succeeds()
    {
        // Behaviour confirmed as intended (docs/Architecture.md §9.2, #10).
        Assert.IsType<SuccessfulActionResult>(new EquipItemAction(new TestEquipment(BodyPart.Head), BodyPart.Head).Validate(_humanoid, CreateWorld()));
    }

    [Fact]
    public void EquipItem_Perform_EquipsTheItem()
    {
        TestEquipment helmet = new TestEquipment(BodyPart.Head);

        new EquipItemAction(helmet, BodyPart.Head).Perform(_humanoid, CreateWorld(), _eventBag);

        Assert.Same(helmet, _humanoid.GetEquipment(BodyPart.Head));
        Assert.IsType<CharacterEquippedItemEvent>(_eventBag.Events.Last());
    }

    [Fact]
    public void UnequipItem_Validate_FailureCases()
    {
        World world = CreateWorld();

        Assert.IsType<InvalidPerformerResult>(new UnequipItemAction(BodyPart.Head).Validate(_creature, world));
        NoItemEquippedResult result = Assert.IsType<NoItemEquippedResult>(new UnequipItemAction(BodyPart.Head).Validate(_humanoid, world));
        Assert.Equal(BodyPart.Head, result.BodyPart);
    }

    [Fact]
    public void UnequipItem_ValidateAndPerform_UnequipsTheItem()
    {
        World world = CreateWorld();
        _humanoid.EquipItem(new TestEquipment(BodyPart.Head), BodyPart.Head, _eventBag);
        UnequipItemAction action = new UnequipItemAction(BodyPart.Head);

        Assert.IsType<SuccessfulActionResult>(action.Validate(_humanoid, world));
        action.Perform(_humanoid, world, _eventBag);

        Assert.Null(_humanoid.GetEquipment(BodyPart.Head));
        Assert.IsType<CharacterUnequippedItemEvent>(_eventBag.Events.Last());
    }

    [Fact]
    public void DropItems_Perform_UnequipsTheDroppedItem()
    {
        TestEquipment dropped = new TestEquipment(BodyPart.Head);
        dropped.AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 3));
        _humanoid.AddItem(dropped);
        _humanoid.EquipItem(dropped, BodyPart.Head, _eventBag);

        new DropItemsAction(new List<Item> { dropped }).Perform(_humanoid, CreateWorld(), _eventBag);

        Assert.Null(_humanoid.GetEquipment(BodyPart.Head));
        Assert.Equal(0, _humanoid.GetStat(CharacterStat.Dodge));
        Assert.Same(dropped, Assert.Single(_eventBag.Events.OfType<CharacterUnequippedItemEvent>()).Item);
    }
}
