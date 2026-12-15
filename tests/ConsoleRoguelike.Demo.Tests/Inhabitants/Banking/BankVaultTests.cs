namespace ConsoleRoguelike.Demo.Tests.Inhabitants.Banking;

public class BankVaultTests
{
    private readonly BankVault _vault = new BankVault(Guid.NewGuid());
    private readonly EventBag _eventBag = new EventBag();

    [Fact]
    public void State_KeepsItsItemsAndGold()
    {
        Item ring = DemoItems.Create(typeof(Ring));
        _vault.AddItem(ring);
        _vault.AlterGold(250, _eventBag);

        BankVault restored = CapturedStates.AssertRoundTrip(_vault);

        Assert.Equal(250, restored.Gold);
        Assert.Equal(ring.Id, Assert.Single(restored.GetItems()).Id);
    }

    [Fact]
    public void Vault_CantBeAttackedNorRobbed()
    {
        Hero hero = TestCharacters.CreateHero();
        World world = new TestWorldBuilder().WithInhabitant(hero, new Point(5, 5)).WithInhabitant(_vault, new Point(6, 5)).Build();

        Assert.False(_vault.CanBeAttacked());
        Assert.Equal(AttackResult.Ignored, _vault.ReceiveAttack(new Attack(hero, AttackType.Melee, DamageType.True, 50, 100, 0, null), world, _eventBag));
        Assert.False((object)_vault is Stealable);
        Assert.False(_vault.BlocksVision);
        Assert.False(_vault.AllowsItemBeneath);
        Assert.Equal(_vault, world.CurrentMap.GetInhabitantAt(new Point(6, 5)));
    }

    [Fact]
    public void KillingTheBanker_DropsNothingOfTheStash()
    {
        Banker banker = new Banker(Guid.NewGuid(), "Aldric");
        Hero hero = TestCharacters.CreateHero();
        World world = new TestWorldBuilder().WithInhabitant(hero, new Point(5, 5)).WithInhabitant(banker, new Point(6, 5)).WithInhabitant(_vault, new Point(7, 5)).Build();
        _vault.AddItem(DemoItems.Create(typeof(Ring)));
        _vault.AlterGold(100, _eventBag);

        banker.Die(world, _eventBag);

        Assert.Empty(world.CurrentMap.ItemContainers);
        Assert.Single(_vault.GetItems());
        Assert.Equal(100, _vault.Gold);
    }
}
