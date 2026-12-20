using ConsoleRoguelike.Demo.Items.Instances.Ingots;
using ConsoleRoguelike.Demo.Items.Instances.Recipes;
using ConsoleRoguelike.Demo.Items.Instances.Ammunition;
using ConsoleRoguelike.Demo.Items.Recipes;

namespace ConsoleRoguelike.Demo.Tests.Characters.Blueprints;

/// <summary>
/// The stock and the gear of every trader. Both are random, so each check is repeated many times.
/// </summary>
public class TraderBlueprintsTests
{
    private const int Iterations = 300;

    private readonly World _world = new TestWorldBuilder().WithAllDemoItemTypes().WithAllDemoEnchantments().Build();

    public static TheoryData<BaseTraderBlueprint, int> BlueprintsAndGold => new TheoryData<BaseTraderBlueprint, int>
    {
        { new BlacksmithBlueprint(), 1500 },
        { new AlchemistBlueprint(), 600 },
        { new MagicMerchantBlueprint(), 1000 },
        { new FoodVendorBlueprint(), 300 },
        { new JewellerBlueprint(), 1500 },
        { new InnkeeperBlueprint(), 500 },
        { new GeneralTraderBlueprint(), 1000 },
    };

    private List<List<Item>> CreateStocks(BaseTraderBlueprint blueprint)
    {
        return Enumerable.Range(0, Iterations).Select(_ => blueprint.Create(Guid.NewGuid(), "Trader", _world).GetItemsForSale()).ToList();
    }

    private static bool IsWeapon(Item item)
    {
        return item is MeleeWeapon or RangedWeapon;
    }

    private static bool IsArmor(Item item)
    {
        return item is Armor and not BaseJewelry;
    }

    [Theory]
    [MemberData(nameof(BlueprintsAndGold))]
    public void Create_GivesItsGoldAndAPersonalSetThatIsNeverForSale(BaseTraderBlueprint blueprint, int gold)
    {
        for (int i = 0; i < Iterations; i++)
        {
            Humanoid trader = blueprint.Create(Guid.NewGuid(), "Trader", _world);

            Assert.Equal(gold, trader.Gold);
            List<Item> gear = Enum.GetValues<BodyPart>().Select(trader.GetEquipment).Where(x => x is not null).ToList();
            Assert.IsAssignableFrom<BaseMeleeWeapon>(trader.GetEquipment(BodyPart.MainHand));
            Assert.IsType<Platemail>(trader.GetEquipment(BodyPart.Chest));
            Assert.IsType<Ring>(trader.GetEquipment(BodyPart.LeftFinger));
            Assert.IsType<Necklace>(trader.GetEquipment(BodyPart.Neck));
            Assert.InRange(gear.Count, 4, 8);
            Assert.Null(trader.GetEquipment(BodyPart.RightFinger));
            Assert.Null(trader.GetEquipment(BodyPart.OffHand));
            Assert.Empty(gear.Intersect(trader.GetItemsForSale()));
            Assert.Equal(trader.GetItems().Count, gear.Count + trader.GetItemsForSale().Count);
        }
    }

    [Theory]
    [MemberData(nameof(BlueprintsAndGold))]
    public void Stock_HasConditionFrom60To100AndQualityFrom20To80(BaseTraderBlueprint blueprint, int gold)
    {
        Assert.True(gold > 0);
        List<Item> stock = CreateStocks(blueprint).SelectMany(x => x).ToList();

        Assert.Equal((60, 100), (stock.Min(x => x.Condition.CurrentValue), stock.Max(x => x.Condition.CurrentValue)));
        Assert.Equal((20, 80), (stock.Min(x => x.Quality.CurrentValue), stock.Max(x => x.Quality.CurrentValue)));
    }

    [Theory]
    [MemberData(nameof(BlueprintsAndGold))]
    public void Stock_OnlyHasWhatTheTraderBuys(BaseTraderBlueprint blueprint, int gold)
    {
        Trader trader = blueprint.Create(Guid.NewGuid(), "Trader", _world);
        Assert.Equal(gold, trader.Gold);

        Assert.All(CreateStocks(blueprint).SelectMany(x => x), x => Assert.True(trader.Buys(x), x.GetType().Name));
    }

    [Fact]
    public void Blacksmith_StocksPlainUncommonAndUpToOneRareWeaponsAndArmors()
    {
        List<List<Item>> stocks = CreateStocks(new BlacksmithBlueprint());
        List<int> Counts(Func<Item, bool> predicate) => stocks.Select(x => x.Count(predicate)).Distinct().OrderBy(x => x).ToList();

        Assert.All(stocks, stock => Assert.All(stock, x => Assert.True(IsWeapon(x) || IsArmor(x) || x is WoodLog or Torch or BaseMetalIngot or BaseSmithingRecipeItem or Arrow or Bolt)));
        Assert.Equal(new[] { 40 }, Counts(x => x is Arrow));
        Assert.Equal(new[] { 40 }, Counts(x => x is Bolt));
        Assert.Equal(new[] { 10 }, Counts(x => x is WoodLog));
        Assert.Equal(new[] { 3 }, Counts(x => x is Torch));
        Assert.Equal(new[] { 10 }, Counts(x => x is IronIngot));
        Assert.Equal(new[] { 3 }, Counts(x => x is SteelIngot));
        Assert.Equal(new[] { 3 }, Counts(x => x is BaseSmithingRecipeItem));
        Assert.Equal(Enumerable.Range(8, 5), Counts(x => IsWeapon(x) && x.Enchantment is null));
        Assert.Equal(Enumerable.Range(8, 5), Counts(x => IsArmor(x) && x.Enchantment is null));
        Assert.Equal(new[] { 2, 3, 4 }, Counts(x => x.Enchantment?.Rarity == ItemRarity.Uncommon));
        Assert.Equal(new[] { 0, 1 }, Counts(x => x.Enchantment?.Rarity == ItemRarity.Rare));
        Assert.DoesNotContain(stocks.SelectMany(x => x), x => x.Rarity > ItemRarity.Rare);
        //Half of them have the Rare one.
        Assert.InRange(stocks.Count(stock => stock.Any(x => x.Rarity == ItemRarity.Rare)), Iterations * 3 / 10, Iterations * 7 / 10);
    }

    [Fact]
    public void Alchemist_Stocks15Potions10BerriesWhatTheBluePotionNeedsAndItsRecipe()
    {
        Assert.All(CreateStocks(new AlchemistBlueprint()), stock =>
        {
            Assert.Equal(65, stock.Count);
            Assert.Equal(15, stock.Count(x => x is BasePotion));
            Assert.Equal(29, stock.Count(x => x is Berry));
            Assert.InRange(stock.Count(x => x is BlueBerry), 10, 20);
            Assert.Equal(10, stock.Count(x => x is EmptyFlask));
            Assert.Single(stock.OfType<BluePotionRecipeItem>());
        });
    }

    [Fact]
    public void MagicMerchant_Stocks5Wands1Or2InertWands5ScrollsAndItsRecipe()
    {
        List<List<Item>> stocks = CreateStocks(new MagicMerchantBlueprint());

        Assert.All(stocks, stock =>
        {
            Assert.Equal(5, stock.Count(x => x is BaseMagicWand));
            Assert.Equal(5, stock.Count(x => x is BaseScroll));
            Assert.InRange(stock.Count(x => x is InertWand), 1, 2);
            Assert.Single(stock.OfType<SparkWandRecipeItem>());
            Assert.Equal(11 + stock.Count(x => x is InertWand), stock.Count);
        });
        Assert.Equal(2, stocks.Select(x => x.Count).Distinct().Count());
    }

    [Fact]
    public void FoodVendor_Stocks90To135IngredientsWithBerriesAmongThem()
    {
        List<List<Item>> stocks = CreateStocks(new FoodVendorBlueprint());
        List<Item> all = stocks.SelectMany(x => x).ToList();

        Assert.All(all, x => Assert.IsAssignableFrom<FoodIngredient>(x));
        //Of 46 amounts, some may not come out in the iterations, so the ends have a margin.
        Assert.InRange(stocks.Min(x => x.Count), 90, 95);
        Assert.InRange(stocks.Max(x => x.Count), 130, 135);
        //Every one of the types is as likely, and 5 of the 17 are berries.
        Assert.InRange(all.Count(x => x is Berry) / (float)all.Count, 0.26f, 0.33f);
        Assert.Contains(all, x => x is SmallFish);
        Assert.Contains(all, x => x is BigFish);
    }

    [Fact]
    public void GeneralTrader_AlwaysStocksGatheringToolsMineralsIngotsLogsAndTorches()
    {
        foreach (List<Item> stock in CreateStocks(new GeneralTraderBlueprint()))
        {
            Assert.InRange(stock.Count(x => x is Pickaxe), 4, 6);
            Assert.InRange(stock.Count(x => x is FishingRod), 4, 6);
            Assert.InRange(stock.Count(x => x is BaseAxe), 4, 6);
            Assert.Contains(stock, x => x is Pickaxe { Material: Material.Iron });
            Assert.Contains(stock, x => x is FishingRod { Material: Material.Bronze });
            Assert.Contains(stock, x => x is HandAxe);
            foreach (Type type in new[] { typeof(CopperOre), typeof(TinOre), typeof(Coal), typeof(IronOre), typeof(BronzeIngot), typeof(IronIngot), typeof(SteelIngot), typeof(WoodLog), typeof(Torch) })
                Assert.Contains(stock, x => x.GetType() == type);
        }
    }

    [Fact]
    public void Jeweller_Stocks10PlainPiecesOfJewelry()
    {
        Assert.All(CreateStocks(new JewellerBlueprint()), stock =>
        {
            Assert.Equal(10, stock.Count);
            Assert.All(stock, x => Assert.True(x is BaseJewelry && x.Enchantment is null));
        });
    }

    [Fact]
    public void Innkeeper_StocksDrinksDishesBasicFoodAndItsRecipes()
    {
        List<List<Item>> stocks = CreateStocks(new InnkeeperBlueprint());
        (int, int) Range(Func<Item, bool> predicate) => (stocks.Min(x => x.Count(predicate)), stocks.Max(x => x.Count(predicate)));

        Assert.Equal((10, 15), Range(x => x is BaseDrink));
        Assert.Equal((5, 10), Range(x => x is BaseDish));
        Assert.Equal((10, 15), Range(x => x is BaseFoodBasic));
        Assert.Equal((2, 2), Range(x => x is BaseCookingRecipeItem));
        Assert.All(stocks.SelectMany(x => x), x => Assert.True(x is BaseDrink or BaseDish or BaseFoodBasic or BaseCookingRecipeItem, x.GetType().Name));
    }

    [Fact]
    public void Banker_WearsItsSetAndHasNothingForSaleNorToBeStolen()
    {
        Humanoid banker = new BankerBlueprint().Create(Guid.NewGuid(), "Aldric", _world);

        Assert.Equal(0, banker.Gold);
        Assert.IsType<Platemail>(banker.GetEquipment(BodyPart.Chest));
        Assert.Empty(banker.GetItemsForSale());
        Assert.Empty(banker.GetStealableItems());
    }

    [Fact]
    public void EveryMaterialAndFabric_HasOdds()
    {
        Assert.All(Enum.GetValues<Material>(), x => Assert.True(BaseTraderBlueprint.MaterialTable.GetValueOrDefault(x) > 0, $"{x} has no odds"));
        Assert.All(Enum.GetValues<Fabric>(), x => Assert.True(BaseTraderBlueprint.FabricTable.GetValueOrDefault(x) > 0, $"{x} has no odds"));
    }

    [Fact]
    public void Stock_UsesTheOddsOfMaterialsAndFabrics()
    {
        List<Item> stock = CreateStocks(new BlacksmithBlueprint()).SelectMany(x => x).ToList();
        List<Material> materials = stock.OfType<MadeOfMaterial>().Select(x => x.Material).ToList();
        List<Fabric> fabrics = stock.OfType<MadeOfFabric>().Select(x => x.Fabric).ToList();

        Assert.InRange(materials.Count(x => x == Material.Bronze) / (float)materials.Count, 0.54f, 0.66f);
        Assert.InRange(materials.Count(x => x == Material.Steel) / (float)materials.Count, 0.005f, 0.06f);
        Assert.InRange(fabrics.Count(x => x == Fabric.Cloth) / (float)fabrics.Count, 0.52f, 0.68f);
        Assert.InRange(fabrics.Count(x => x == Fabric.Hardleather) / (float)fabrics.Count, 0.002f, 0.07f);
    }

    [Fact]
    public void Recipes_ThereIsACopyOfEachForEveryPlayer()
    {
        List<PlayerCharacter> players = Enumerable.Range(0, 3).Select(x => (PlayerCharacter)new Hero(Guid.NewGuid(), $"Player{x}", 100)).ToList();
        World world = new World(players, _world.Properties);

        List<Item> stock = new BlacksmithBlueprint().Create(Guid.NewGuid(), "Trader", world).GetItemsForSale();

        Assert.Equal(new[] { 3, 3, 3 }, stock.OfType<BaseSmithingRecipeItem>().GroupBy(x => x.GetType()).Select(x => x.Count()));
    }

    public static TheoryData<BaseTraderBlueprint, Type> NewItems => new TheoryData<BaseTraderBlueprint, Type>
    {
        { new BlacksmithBlueprint(), typeof(TestPoolWeapon) },
        { new BlacksmithBlueprint(), typeof(TestPoolArmor) },
        { new AlchemistBlueprint(), typeof(TestPoolPotion) },
        { new AlchemistBlueprint(), typeof(TestPoolBerry) },
        { new MagicMerchantBlueprint(), typeof(TestPoolWand) },
        { new MagicMerchantBlueprint(), typeof(TestPoolScroll) },
        { new FoodVendorBlueprint(), typeof(TestPoolIngredient) },
        { new FoodVendorBlueprint(), typeof(TestPoolBerry) },
        { new JewellerBlueprint(), typeof(TestPoolJewel) },
    };

    [Theory]
    [MemberData(nameof(NewItems))]
    public void Stock_TakesANewItemWithoutChangingTheTrader(BaseTraderBlueprint blueprint, Type newItem)
    {
        World world = new TestWorldBuilder().WithItemTypes(DemoItems.ConcreteTypes().Append(newItem).ToArray()).WithAllDemoEnchantments().Build();

        Assert.Contains(Enumerable.Range(0, Iterations).SelectMany(_ => blueprint.Create(Guid.NewGuid(), "Trader", world).GetItemsForSale()), x => x.GetType() == newItem);
    }
}
