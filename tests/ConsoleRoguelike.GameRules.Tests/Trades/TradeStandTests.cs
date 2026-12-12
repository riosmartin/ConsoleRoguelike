namespace ConsoleRoguelike.GameRules.Tests.Trades;

public class TradeStandTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestHumanoid _owner = new TestHumanoid("Owner");

    [Fact]
    public void Properties_DelegateTraderValuesToTheOwner()
    {
        _owner.AlterGold(40, _eventBag);
        _owner.AlterBonusSkill(CharacterSkill.Persuasion, 6, _eventBag);
        _owner.AlterStat(CharacterStat.StealthDetection, 3, _eventBag);

        TestTradeStand stand = new TestTradeStand(_owner);

        Assert.NotEqual(Guid.Empty, stand.Id);
        Assert.Same(_owner, stand.Owner);
        Assert.Equal(40, stand.Gold);
        Assert.Equal(6f, stand.Bartering);
        Assert.Equal(3, stand.StealthDetection);
        Assert.False(stand.BlocksVision);
        Assert.False(stand.AllowsItemBeneath);
    }

    [Fact]
    public void AlterGold_ChangesTheOwnerGold()
    {
        TestTradeStand stand = new TestTradeStand(_owner);

        stand.AlterGold(15, _eventBag);

        Assert.Equal(15, _owner.Gold);
        Assert.Same(_owner, Assert.IsType<CharacterGoldChangedEvent>(Assert.Single(_eventBag.Events)).Character);
    }

    [Fact]
    public void Wares_AddHasRemoveAndGetItems()
    {
        TestTradeStand stand = new TestTradeStand(_owner);
        Item item = TestItems.Create();

        stand.AddItem(item);
        Assert.True(stand.HasItem(item));
        Assert.Equal(new[] { item }, stand.GetItems());
        Assert.False(_owner.HasItem(item));

        stand.RemoveItem(item);
        Assert.False(stand.HasItem(item));
        Assert.Empty(stand.GetItems());
    }

    [Fact]
    public void GetResistance_IsImmuneToPhantasmalOnly()
    {
        TestTradeStand stand = new TestTradeStand(_owner);

        Assert.Equal(0, stand.GetResistance(Resistance.Physical));
        Assert.Equal(0, stand.GetResistance(Resistance.Magical));
        Assert.Equal(int.MaxValue, stand.GetResistance(Resistance.Phantasmal));
    }

    [Fact]
    public void ReceiveAttack_NonLethal_DamagesTheStand()
    {
        TestTradeStand stand = new TestTradeStand(_owner, hp: 50);
        World world = new TestWorldBuilder().WithInhabitant(stand, new Point(2, 2)).Build();

        AttackResult result = stand.ReceiveAttack(new Attack(new TestCreature(), AttackType.Melee, DamageType.Physical, 20, 100, 0, null), world, _eventBag);

        Assert.Equal(20, result.DamageDealt);
        Assert.True(stand.CanBeAttacked());
        Assert.True(world.CurrentMap.InhabitantExists(stand));
    }

    [Fact]
    public void ReceiveAttack_Lethal_RemovesTheStandAndDropsItsWares()
    {
        TestTradeStand stand = new TestTradeStand(_owner, hp: 10);
        Item first = TestItems.Create();
        Item second = TestItems.Create();
        stand.AddItem(first);
        stand.AddItem(second);
        World world = new TestWorldBuilder().WithInhabitant(stand, new Point(2, 2)).Build();

        stand.ReceiveAttack(new Attack(new TestCreature(), AttackType.Melee, DamageType.Physical, 30, 100, 0, null), world, _eventBag);

        Assert.False(stand.CanBeAttacked());
        Assert.False(world.CurrentMap.InhabitantExists(stand));
        Assert.Equal(new[] { first, second }, world.CurrentMap.GetItemContainerAt(new Point(2, 2)).Items);
    }

    [Fact]
    public void ReceiveAttack_Lethal_EmptiesTheStandStock()
    {
        TestTradeStand stand = new TestTradeStand(_owner, hp: 10);
        stand.AddItem(TestItems.Create());
        World world = new TestWorldBuilder().WithInhabitant(stand, new Point(2, 2)).Build();

        stand.ReceiveAttack(new Attack(new TestCreature(), AttackType.Melee, DamageType.Physical, 30, 100, 0, null), world, _eventBag);

        Assert.Empty(stand.GetItems());
    }
}
