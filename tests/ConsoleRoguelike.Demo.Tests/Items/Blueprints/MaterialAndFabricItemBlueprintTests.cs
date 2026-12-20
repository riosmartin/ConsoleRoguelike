namespace ConsoleRoguelike.Demo.Tests.Items.Blueprints;

public class MaterialAndFabricItemBlueprintTests
{
    private const int Iterations = 200;

    private static readonly Dictionary<Material, int> SteelOnly = new Dictionary<Material, int> { { Material.Steel, 1 } };
    private static readonly Dictionary<Fabric, int> HardleatherOnly = new Dictionary<Fabric, int> { { Fabric.Hardleather, 1 } };

    [Fact]
    public void MaterialItemBlueprint_Constructor_AssignsValues()
    {
        Dictionary<ItemRarity, int> enchantmentTable = new Dictionary<ItemRarity, int> { { ItemRarity.Common, 1 } };

        MaterialItemBlueprint blueprint = new MaterialItemBlueprint(typeof(LongSword), 1, 2, 3, 4, enchantmentTable, SteelOnly);

        Assert.Equal(typeof(LongSword), blueprint.ItemType);
        Assert.Equal((1, 2, 3, 4), (blueprint.MinCondition, blueprint.MaxCondition, blueprint.MinQuality, blueprint.MaxQuality));
        Assert.Same(enchantmentTable, blueprint.EnchantmentTable);
        Assert.Same(SteelOnly, blueprint.MaterialTable);
    }

    [Fact]
    public void MaterialItemBlueprint_InvalidType_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new MaterialItemBlueprint(null, 0, 0, 0, 0, null, SteelOnly));
        Assert.Throws<ArgumentException>(() => new MaterialItemBlueprint(typeof(string), 0, 0, 0, 0, null, SteelOnly));
        Assert.Throws<ArgumentException>(() => new MaterialItemBlueprint(typeof(Vest), 0, 0, 0, 0, null, SteelOnly));
    }

    [Fact]
    public void FabricItemBlueprint_Constructor_AssignsValues()
    {
        FabricItemBlueprint blueprint = new FabricItemBlueprint(typeof(Vest), 1, 2, 3, 4, null, HardleatherOnly);

        Assert.Equal(typeof(Vest), blueprint.ItemType);
        Assert.Equal((1, 2, 3, 4), (blueprint.MinCondition, blueprint.MaxCondition, blueprint.MinQuality, blueprint.MaxQuality));
        Assert.Null(blueprint.EnchantmentTable);
        Assert.Same(HardleatherOnly, blueprint.FabricTable);
    }

    [Fact]
    public void FabricItemBlueprint_InvalidType_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new FabricItemBlueprint(null, 0, 0, 0, 0, null, HardleatherOnly));
        Assert.Throws<ArgumentException>(() => new FabricItemBlueprint(typeof(string), 0, 0, 0, 0, null, HardleatherOnly));
        Assert.Throws<ArgumentException>(() => new FabricItemBlueprint(typeof(LongSword), 0, 0, 0, 0, null, HardleatherOnly));
    }

    [Fact]
    public void MaterialItemBlueprint_Build_CreatesTheTypeWithARolledMaterialConditionAndQuality()
    {
        MaterialItemBlueprint blueprint = new MaterialItemBlueprint(typeof(LongSword), 25, 30, 40, 45, null, SteelOnly);
        World world = new TestWorldBuilder().Build();

        for (int i = 0; i < Iterations; i++)
        {
            LongSword sword = Assert.IsType<LongSword>(blueprint.Build(world));

            Assert.Equal(Material.Steel, sword.Material);
            Assert.InRange(sword.Condition.CurrentValue, 25, 30);
            Assert.InRange(sword.Quality.CurrentValue, 40, 45);
            Assert.Null(sword.Enchantment);
        }
    }

    [Fact]
    public void MaterialItemBlueprint_Build_RollsEveryMaterialOfTheTable()
    {
        Dictionary<Material, int> materialTable = new Dictionary<Material, int> { { Material.Bronze, 1 }, { Material.Iron, 1 }, { Material.Steel, 1 } };
        MaterialItemBlueprint blueprint = new MaterialItemBlueprint(typeof(LongSword), 50, 50, 50, 50, null, materialTable);
        World world = new TestWorldBuilder().Build();
        HashSet<Material> materials = new HashSet<Material>();

        for (int i = 0; i < Iterations && materials.Count < 3; i++)
        {
            materials.Add(((LongSword)blueprint.Build(world)).Material);
        }

        Assert.Equal(3, materials.Count);
    }

    [Fact]
    public void MaterialItemBlueprint_Build_AbstractType_PicksAConcreteSubtypeFromTheWorldItemTypes()
    {
        MaterialItemBlueprint blueprint = new MaterialItemBlueprint(typeof(BaseSword), 50, 50, 50, 50, null, SteelOnly);
        World world = new TestWorldBuilder().WithItemTypes(typeof(LongSword), typeof(ShortSword), typeof(BattleAxe), typeof(Vest)).Build();
        HashSet<Type> builtTypes = new HashSet<Type>();

        for (int i = 0; i < Iterations && builtTypes.Count < 2; i++)
        {
            builtTypes.Add(blueprint.Build(world).GetType());
        }

        Assert.Equal(new[] { typeof(LongSword), typeof(ShortSword) }.OrderBy(x => x.Name), builtTypes.OrderBy(x => x.Name));
    }

    [Fact]
    public void FabricItemBlueprint_Build_CreatesTheTypeWithARolledFabricConditionAndQuality()
    {
        FabricItemBlueprint blueprint = new FabricItemBlueprint(typeof(Vest), 25, 30, 40, 45, null, HardleatherOnly);
        World world = new TestWorldBuilder().Build();

        for (int i = 0; i < Iterations; i++)
        {
            Vest vest = Assert.IsType<Vest>(blueprint.Build(world));

            Assert.Equal(Fabric.Hardleather, vest.Fabric);
            Assert.InRange(vest.Condition.CurrentValue, 25, 30);
            Assert.InRange(vest.Quality.CurrentValue, 40, 45);
        }
    }

    [Fact]
    public void FabricItemBlueprint_Build_AbstractType_PicksAConcreteSubtypeFromTheWorldItemTypes()
    {
        FabricItemBlueprint blueprint = new FabricItemBlueprint(typeof(BaseLightArmor), 50, 50, 50, 50, null, HardleatherOnly);
        World world = new TestWorldBuilder().WithItemTypes(typeof(Vest), typeof(Gloves), typeof(LongSword)).Build();

        for (int i = 0; i < Iterations; i++)
        {
            Assert.Contains(blueprint.Build(world).GetType(), new[] { typeof(Vest), typeof(Gloves) });
        }
    }

    [Fact]
    public void Build_CommonRarityRolled_DoesNotEnchant()
    {
        Dictionary<ItemRarity, int> enchantmentTable = new Dictionary<ItemRarity, int> { { ItemRarity.Common, 1 } };
        MaterialItemBlueprint blueprint = new MaterialItemBlueprint(typeof(LongSword), 50, 50, 50, 50, enchantmentTable, SteelOnly);
        World world = new TestWorldBuilder().WithAllDemoEnchantments().Build();

        Item item = blueprint.Build(world);

        Assert.Null(item.Enchantment);
        Assert.Equal(ItemRarity.Common, item.Rarity);
    }

    [Fact]
    public void Build_EmptyEnchantmentTable_DoesNotEnchant()
    {
        FabricItemBlueprint blueprint = new FabricItemBlueprint(typeof(Vest), 50, 50, 50, 50, new Dictionary<ItemRarity, int>(), HardleatherOnly);
        World world = new TestWorldBuilder().WithAllDemoEnchantments().Build();

        Assert.Null(blueprint.Build(world).Enchantment);
    }

    [Fact]
    public void Build_RolledRarityApplicable_EnchantsWithThatRarity()
    {
        Dictionary<ItemRarity, int> enchantmentTable = new Dictionary<ItemRarity, int> { { ItemRarity.Epic, 1 } };
        FabricItemBlueprint blueprint = new FabricItemBlueprint(typeof(Vest), 50, 50, 50, 50, enchantmentTable, HardleatherOnly);
        World world = new TestWorldBuilder().WithAllDemoEnchantments().Build();

        Item item = blueprint.Build(world);

        Assert.IsType<ArchmageEnchantment>(item.Enchantment);
        Assert.Equal(ItemRarity.Epic, item.Rarity);
    }

    [Fact]
    public void Build_RolledRarityNotApplicable_FallsBackToALowerRarity()
    {
        Dictionary<ItemRarity, int> enchantmentTable = new Dictionary<ItemRarity, int> { { ItemRarity.Epic, 1 } };
        MaterialItemBlueprint blueprint = new MaterialItemBlueprint(typeof(LongSword), 50, 50, 50, 50, enchantmentTable, SteelOnly);
        World world = new TestWorldBuilder().WithAllDemoEnchantments().Build();

        for (int i = 0; i < Iterations; i++)
        {
            Item item = blueprint.Build(world);

            Assert.Equal(ItemRarity.Uncommon, item.Rarity);
            Assert.True(item.Enchantment is ArcanistEnchantment || item.Enchantment is GildedEnchantment || item.Enchantment is ScoutingEnchantment);
        }
    }

    [Fact]
    public void Build_NoApplicableEnchantment_ThrowsNoApplicableEnchantmentException()
    {
        Dictionary<ItemRarity, int> enchantmentTable = new Dictionary<ItemRarity, int> { { ItemRarity.Rare, 1 } };
        MaterialItemBlueprint blueprint = new MaterialItemBlueprint(typeof(LongSword), 50, 50, 50, 50, enchantmentTable, SteelOnly);
        World world = new TestWorldBuilder().WithEnchantments(new WardingEnchantment(), new ArchmageEnchantment()).Build();

        Assert.Throws<NoApplicableEnchantmentException>(() => blueprint.Build(world));
    }
}
