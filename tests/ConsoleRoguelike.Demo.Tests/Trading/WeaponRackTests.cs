namespace ConsoleRoguelike.Demo.Tests.Trading;

/// <summary>
/// Covers the <see cref="TradeStand"/> behaviour through the Demo's <see cref="WeaponRack"/>.
/// </summary>
public class WeaponRackTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly Blacksmith _owner = new Blacksmith(Guid.NewGuid(), "Rickard");

    private WeaponRack CreateRack(int currentHp = 100, params Item[] wares)
    {
        ItemContainer container = new ItemContainer();
        foreach (Item item in wares)
        {
            container.AddItem(item);
        }
        return new WeaponRack(Guid.NewGuid(), container, currentHp, _owner);
    }

    private static LongSword CreateSword()
    {
        return new LongSword(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron);
    }

    [Fact]
    public void Constructor_AssignsIdAndProperties()
    {
        Guid id = Guid.NewGuid();

        WeaponRack rack = new WeaponRack(id, new ItemContainer(), 100, _owner);

        Assert.Equal(id, rack.Id);
        Assert.False(rack.BlocksVision);
        Assert.False(rack.AllowsItemBeneath);
        Assert.True(rack.CanBeAttacked());
    }

    [Fact]
    public void Constructor_HpAboveOneHundred_Throws()
    {
        Assert.Throws<ArgumentException>(() => CreateRack(101));
    }

    [Fact]
    public void TraderValues_AreTakenFromTheOwner()
    {
        _owner.AlterBonusSkill(CharacterSkill.Persuasion, 30, _eventBag);
        _owner.AlterStat(CharacterStat.StealthDetection, 12, _eventBag);
        _owner.AlterGold(250, _eventBag);

        WeaponRack rack = CreateRack();

        Assert.Equal(30, rack.Bartering);
        Assert.Equal(12, rack.StealthDetection);
        Assert.Equal(250, rack.Gold);
    }

    [Fact]
    public void AlterGold_ChangesTheOwnerGold()
    {
        WeaponRack rack = CreateRack();

        rack.AlterGold(40, _eventBag);

        Assert.Equal(40, _owner.Gold);
        Assert.Equal(new CharacterGoldChangedEvent(_owner, 40), _eventBag.Events.Last());
    }

    [Fact]
    public void Wares_CanBeAddedQueriedAndRemoved()
    {
        LongSword sword = CreateSword();
        WeaponRack rack = CreateRack();

        rack.AddItem(sword);
        Assert.True(rack.HasItem(sword));
        Assert.Equal(new Item[] { sword }, rack.GetItems());

        rack.RemoveItem(sword);
        Assert.False(rack.HasItem(sword));
        Assert.Empty(rack.GetItems());
    }

    [Fact]
    public void GetItems_ReturnsACopy()
    {
        WeaponRack rack = CreateRack(100, CreateSword());

        rack.GetItems().Clear();

        Assert.Single(rack.GetItems());
    }

    [Fact]
    public void ReceiveAttack_LosesHpWithoutResistances()
    {
        WeaponRack rack = CreateRack(100);
        World world = new TestWorldBuilder().WithInhabitant(rack, new Point(2, 2)).Build();

        AttackResult result = rack.ReceiveAttack(new Attack(TestCharacters.CreateHero(), AttackType.Melee, DamageType.Physical, 30, 100, 0, null), world, _eventBag);

        Assert.Equal(new AttackResult(30), result);
        Assert.True(rack.CanBeAttacked());
        Assert.True(world.CurrentMap.InhabitantExists(rack));
    }

    [Fact]
    public void ReceiveAttack_Destroyed_RemovesTheRackAndDropsItsWares()
    {
        LongSword sword = CreateSword();
        WeaponRack rack = CreateRack(20, sword);
        World world = new TestWorldBuilder().WithInhabitant(rack, new Point(2, 2)).Build();

        rack.ReceiveAttack(new Attack(TestCharacters.CreateHero(), AttackType.Melee, DamageType.Physical, 30, 100, 0, null), world, _eventBag);

        Assert.False(rack.CanBeAttacked());
        Assert.False(world.CurrentMap.InhabitantExists(rack));
        Assert.Equal(new Item[] { sword }, world.CurrentMap.GetItemContainerAt(new Point(2, 2)).Items);
        Assert.Empty(rack.GetItems());
        Assert.False(rack.HasItem(sword));
    }

    [Theory]
    [InlineData(Resistance.Physical, 0)]
    [InlineData(Resistance.Magical, 0)]
    [InlineData(Resistance.Phantasmal, int.MaxValue)]
    public void GetResistance_IsImmuneOnlyToPhantasmalDamage(Resistance resistance, int expected)
    {
        Assert.Equal(expected, CreateRack().GetResistance(resistance));
    }

    [Fact]
    public void BuyItemsAction_BuyingFromTheRack_PaysTheOwner()
    {
        LongSword sword = CreateSword();
        WeaponRack rack = CreateRack(100, sword);
        Hero buyer = TestCharacters.CreateHero();
        buyer.AlterGold(500, _eventBag);
        World world = new TestWorldBuilder().WithInhabitant(buyer, new Point(1, 2)).WithInhabitant(rack, new Point(2, 2)).Build();
        BuyItemsAction action = new BuyItemsAction(new List<Item> { sword }, rack);

        Assert.IsType<SuccessfulActionResult>(action.Validate(buyer, world));
        buyer.PerformAction(action, world, _eventBag);

        Assert.True(buyer.HasItem(sword));
        Assert.False(rack.HasItem(sword));
        Assert.Equal(188, _owner.Gold);
        Assert.Equal(500 - 188, buyer.Gold);
    }
}
