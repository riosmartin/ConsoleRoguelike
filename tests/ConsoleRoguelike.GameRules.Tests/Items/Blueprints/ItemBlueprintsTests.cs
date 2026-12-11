namespace ConsoleRoguelike.GameRules.Tests.Items.Blueprints;

/// <summary>
/// <see cref="BlueprintExecutor"/>, <see cref="GenericItemBlueprint"/> and <see cref="GoldPouchBlueprint"/>.
/// </summary>
public class ItemBlueprintsTests
{
    private const int Iterations = 300;

    [Fact]
    public void BlueprintExecutor_NullBlueprint_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new BlueprintExecutor(null, 100));
    }

    [Fact]
    public void BlueprintExecutor_DefaultAmount_IsOne()
    {
        BlueprintExecutor executor = new BlueprintExecutor(new GoldPouchBlueprint(1, 1), 50);

        Assert.Equal(50, executor.Chance);
        Assert.Equal(1, executor.MinAmount);
        Assert.Equal(1, executor.MaxAmount);
    }

    [Fact]
    public void BlueprintExecutor_FullChance_AlwaysBuildsBetweenMinAndMaxItems()
    {
        World world = new TestWorldBuilder().Build();
        BlueprintExecutor executor = new BlueprintExecutor(new FixedItemBlueprint(() => TestItems.Create()), 100, 2, 4);
        HashSet<int> counts = new HashSet<int>();

        for (int i = 0; i < Iterations; i++)
        {
            int count = executor.Execute(world).Count;
            Assert.InRange(count, 2, 4);
            counts.Add(count);
        }

        Assert.Equal(new[] { 2, 3, 4 }, counts.OrderBy(x => x));
    }

    [Fact]
    public void BlueprintExecutor_ZeroChance_NeverBuildsItems()
    {
        World world = new TestWorldBuilder().Build();
        BlueprintExecutor executor = new BlueprintExecutor(new FixedItemBlueprint(() => TestItems.Create()), 0, 1, 5);

        for (int i = 0; i < Iterations; i++)
        {
            Assert.Empty(executor.Execute(world));
        }
    }

    [Fact]
    public void BlueprintExecutor_PartialChance_SometimesBuildsItems()
    {
        World world = new TestWorldBuilder().Build();
        BlueprintExecutor executor = new BlueprintExecutor(new FixedItemBlueprint(() => TestItems.Create()), 50);
        int builds = 0;

        for (int i = 0; i < 1000; i++)
        {
            builds += executor.Execute(world).Count;
        }

        Assert.InRange(builds, 350, 650);
    }

    [Fact]
    public void GenericItemBlueprint_InvalidType_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new GenericItemBlueprint(null, 0, 0, 0, 0, null));
        Assert.Throws<ArgumentException>(() => new GenericItemBlueprint(typeof(string), 0, 0, 0, 0, null));
    }

    [Fact]
    public void GenericItemBlueprint_Constructor_AssignsValues()
    {
        Dictionary<ItemRarity, int> table = new Dictionary<ItemRarity, int> { { ItemRarity.Common, 1 } };

        GenericItemBlueprint blueprint = new GenericItemBlueprint(typeof(ConcreteBlueprintItem), 10, 20, 30, 40, table);

        Assert.Equal(typeof(ConcreteBlueprintItem), blueprint.ItemType);
        Assert.Equal((10, 20, 30, 40), (blueprint.MinCondition, blueprint.MaxCondition, blueprint.MinQuality, blueprint.MaxQuality));
        Assert.Same(table, blueprint.EnchantmentTable);
    }

    [Fact]
    public void GenericItemBlueprint_Build_CreatesTheTypeWithConditionAndQualityInRange()
    {
        World world = new TestWorldBuilder().Build();
        GenericItemBlueprint blueprint = new GenericItemBlueprint(typeof(ConcreteBlueprintItem), 10, 20, 30, 40, null);

        for (int i = 0; i < Iterations; i++)
        {
            Item item = blueprint.Build(world);

            Assert.IsType<ConcreteBlueprintItem>(item);
            Assert.InRange(item.Condition.CurrentValue, 10, 20);
            Assert.InRange(item.Quality.CurrentValue, 30, 40);
            Assert.Null(item.Enchantment);
        }
    }

    [Fact]
    public void GenericItemBlueprint_Build_EveryItemHasANewId()
    {
        World world = new TestWorldBuilder().Build();
        GenericItemBlueprint blueprint = new GenericItemBlueprint(typeof(ConcreteBlueprintItem), 0, 0, 0, 0, null);

        Assert.NotEqual(blueprint.Build(world).Id, blueprint.Build(world).Id);
    }

    [Fact]
    public void GenericItemBlueprint_Build_AbstractType_PicksAConcreteSubtypeFromTheWorld()
    {
        World world = new TestWorldBuilder().WithItemTypes(typeof(ConcreteBlueprintItem), typeof(OtherConcreteBlueprintItem), typeof(BaseItem)).Build();
        GenericItemBlueprint blueprint = new GenericItemBlueprint(typeof(AbstractBlueprintItem), 0, 0, 0, 0, null);
        HashSet<Type> types = new HashSet<Type>();

        for (int i = 0; i < Iterations; i++)
        {
            types.Add(blueprint.Build(world).GetType());
        }

        Assert.Equal(new HashSet<Type> { typeof(ConcreteBlueprintItem), typeof(OtherConcreteBlueprintItem) }, types);
    }

    [Fact]
    public void GenericItemBlueprint_Build_CommonOnlyTable_DoesNotEnchant()
    {
        TestItemEnchantment enchantment = new TestItemEnchantment(ItemRarity.Uncommon);
        World world = new TestWorldBuilder().WithEnchantments(enchantment).Build();
        GenericItemBlueprint blueprint = new GenericItemBlueprint(typeof(ConcreteBlueprintItem), 0, 0, 0, 0, new Dictionary<ItemRarity, int> { { ItemRarity.Common, 1 } });

        Item item = blueprint.Build(world);

        Assert.Null(item.Enchantment);
        Assert.Equal(ItemRarity.Common, item.Rarity);
    }

    [Fact]
    public void GenericItemBlueprint_Build_RolledRarity_AppliesAnApplicableEnchantment()
    {
        TestItemEnchantment rare = new TestItemEnchantment(ItemRarity.Rare);
        World world = new TestWorldBuilder().WithEnchantments(new TestItemEnchantment(ItemRarity.Uncommon), rare).Build();
        GenericItemBlueprint blueprint = new GenericItemBlueprint(typeof(ConcreteBlueprintItem), 0, 0, 0, 0, new Dictionary<ItemRarity, int> { { ItemRarity.Rare, 1 } });

        Item item = blueprint.Build(world);

        Assert.Same(rare, item.Enchantment);
        Assert.Equal(ItemRarity.Rare, item.Rarity);
    }

    [Fact]
    public void GenericItemBlueprint_Build_NoEnchantmentOfTheRolledRarity_FallsBackToALowerOne()
    {
        TestItemEnchantment uncommon = new TestItemEnchantment(ItemRarity.Uncommon);
        World world = new TestWorldBuilder().WithEnchantments(uncommon).Build();
        GenericItemBlueprint blueprint = new GenericItemBlueprint(typeof(ConcreteBlueprintItem), 0, 0, 0, 0, new Dictionary<ItemRarity, int> { { ItemRarity.Epic, 1 } });

        Item item = blueprint.Build(world);

        Assert.Same(uncommon, item.Enchantment);
        Assert.Equal(ItemRarity.Uncommon, item.Rarity);
    }

    [Fact]
    public void GenericItemBlueprint_Build_NoApplicableEnchantment_Throws()
    {
        World world = new TestWorldBuilder().WithEnchantments(new TestItemEnchantment(ItemRarity.Uncommon, _ => false)).Build();
        GenericItemBlueprint blueprint = new GenericItemBlueprint(typeof(ConcreteBlueprintItem), 0, 0, 0, 0, new Dictionary<ItemRarity, int> { { ItemRarity.Rare, 1 } });

        Assert.Throws<NoApplicableEnchantmentException>(() => blueprint.Build(world));
    }

    [Fact]
    public void GoldPouchBlueprint_Build_CreatesAPouchWithinTheRange()
    {
        World world = new TestWorldBuilder().Build();
        GoldPouchBlueprint blueprint = new GoldPouchBlueprint(5, 9);

        Assert.Equal((5, 9), (blueprint.MinGold, blueprint.MaxGold));
        for (int i = 0; i < Iterations; i++)
        {
            Assert.InRange(Assert.IsType<GoldPouch>(blueprint.Build(world)).Value, 5, 9);
        }
    }
}
