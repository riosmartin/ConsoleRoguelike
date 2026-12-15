namespace ConsoleRoguelike.Demo.Tests.Items.Blueprints;

public class PoolItemBlueprintTests
{
    private const int Iterations = 1000;

    private static readonly Dictionary<Material, int> SteelOnly = new Dictionary<Material, int> { { Material.Steel, 1 } };
    private static readonly Dictionary<Fabric, int> HardleatherOnly = new Dictionary<Fabric, int> { { Fabric.Hardleather, 1 } };

    private readonly World _world = new TestWorldBuilder().WithAllDemoItemTypes().WithAllDemoEnchantments().Build();

    [Fact]
    public void Constructor_NullPool_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new PoolItemBlueprint(null, 0, 0, 0, 0, null));
    }

    [Fact]
    public void Build_RollsConditionAndQualityAndTakesTheMaterialOrFabricOfItsTable()
    {
        PoolItemBlueprint blueprint = new PoolItemBlueprint(ItemPool.Armors, 60, 70, 20, 30, null, SteelOnly, HardleatherOnly);

        for (int i = 0; i < Iterations; i++)
        {
            Item item = blueprint.Build(_world);

            Assert.InRange(item.Condition.CurrentValue, 60, 70);
            Assert.InRange(item.Quality.CurrentValue, 20, 30);
            Assert.Null(item.Enchantment);
            if (item is MadeOfMaterial material)
                Assert.Equal(Material.Steel, material.Material);
            else
                Assert.Equal(Fabric.Hardleather, ((MadeOfFabric)item).Fabric);
        }
    }

    [Fact]
    public void Build_WithoutTables_BuildsWhatIsMadeOfNothing()
    {
        PoolItemBlueprint blueprint = new PoolItemBlueprint(ItemPool.FoodIngredients, 50, 50, 50, 50, null);

        for (int i = 0; i < Iterations; i++)
        {
            Assert.IsAssignableFrom<FoodIngredient>(blueprint.Build(_world));
        }
    }

    [Fact]
    public void Build_RolledRarity_OnlyDrawsTheTypesThatAcceptIt()
    {
        //Warding is Rare and weapons don't accept it, so a type of weapon is never drawn for it.
        World world = new TestWorldBuilder().WithItemTypes(typeof(LongSword), typeof(BattleAxe), typeof(Mace), typeof(TestPoolWeaponArmor)).WithAllDemoEnchantments().Build();
        PoolItemBlueprint blueprint = new PoolItemBlueprint(ItemPool.Weapons, 50, 50, 50, 50, new Dictionary<ItemRarity, int> { { ItemRarity.Rare, 1 } }, SteelOnly);

        for (int i = 0; i < 100; i++)
        {
            Item item = blueprint.Build(world);

            Assert.IsType<TestPoolWeaponArmor>(item);
            Assert.Equal(ItemRarity.Rare, item.Rarity);
        }
    }

    [Fact]
    public void Build_NoTypeAcceptsTheRarity_FallsBackToALowerOne()
    {
        PoolItemBlueprint blueprint = new PoolItemBlueprint(ItemPool.Weapons, 50, 50, 50, 50, new Dictionary<ItemRarity, int> { { ItemRarity.Rare, 1 } }, SteelOnly);

        Assert.Equal(ItemRarity.Uncommon, blueprint.Build(_world).Rarity);
    }
}
