using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Blueprints;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;
using ConsoleRoguelike.Demo.Items.Instances.Jewelries;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Blueprints;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Blueprints;

namespace ConsoleRoguelike.Demo.Characters.Blueprints;

/// <summary>
/// A trader wears a personal set, which makes it tough, and carries its stock. The stock is drawn from pools, so it has no
/// list of item types.
/// </summary>
public abstract class BaseTraderBlueprint : HumanoidBlueprint
{
    protected const int MinStockCondition = 60;
    protected const int MaxStockCondition = 100;
    protected const int MinStockQuality = 20;
    protected const int MaxStockQuality = 80;

    public static readonly Dictionary<Material, int> MaterialTable = new Dictionary<Material, int>()
    {
        {Material.Bronze, 600 },
        {Material.Iron, 375 },
        {Material.Steel, 25 },
        {Material.Hardsteel, 5 },
        {Material.Volcanite, 1 },
    };

    public static readonly Dictionary<Fabric, int> FabricTable = new Dictionary<Fabric, int>()
    {
        {Fabric.Cloth, 600 },
        {Fabric.Leather, 375 },
        {Fabric.Hardleather, 25 },
        {Fabric.ElegantLeather, 5 },
        {Fabric.MagicLeather, 1 },
    };

    private static readonly Dictionary<ItemRarity, int> _enchantmentTable = new Dictionary<ItemRarity, int>()
    {
        {ItemRarity.Common, 950 },
        {ItemRarity.Uncommon, 45 },
        {ItemRarity.Rare, 4 },
        {ItemRarity.Epic, 1 },
    };

    private static readonly ItemBlueprint _weaponBlueprint =
        new MaterialItemBlueprint(typeof(BaseMeleeWeapon), 25, 100, 20, 40, _enchantmentTable, MaterialTable);

    private static readonly ItemBlueprint _ringBlueprint =
        new MaterialItemBlueprint(typeof(Ring), 25, 75, 20, 40, _enchantmentTable, MaterialTable);

    private static readonly ItemBlueprint _necklaceBlueprint =
        new MaterialItemBlueprint(typeof(Necklace), 25, 75, 20, 40, _enchantmentTable, MaterialTable);

    private static readonly ItemBlueprint _armorBlueprint =
        new MaterialItemBlueprint(typeof(Platemail), 25, 75, 20, 40, _enchantmentTable, MaterialTable);

    private static readonly ItemBlueprint _gauntletsBlueprint =
        new MaterialItemBlueprint(typeof(Gauntlets), 25, 75, 20, 40, _enchantmentTable, MaterialTable);

    private static readonly ItemBlueprint _greavesBlueprint =
        new MaterialItemBlueprint(typeof(Greaves), 25, 75, 20, 40, _enchantmentTable, MaterialTable);

    private static readonly ItemBlueprint _helmetBlueprint =
        new MaterialItemBlueprint(typeof(Helmet), 25, 75, 20, 40, _enchantmentTable, MaterialTable);

    private static readonly ItemBlueprint _legguardsBlueprint =
        new MaterialItemBlueprint(typeof(Legguards), 25, 75, 20, 40, _enchantmentTable, MaterialTable);

    protected BaseTraderBlueprint(Type traderType, int gold, List<BlueprintExecutor> stock) : base(traderType, CreateStartingItems(gold), stock)
    {
        GoldReserve = gold;
    }

    public int GoldReserve { get; }

    //Only what it wears: whatever it carried without wearing would be for sale.
    private static List<BlueprintExecutor> CreateStartingItems(int gold)
    {
        return new List<BlueprintExecutor>
        {
            new BlueprintExecutor(_weaponBlueprint, 100),
            new BlueprintExecutor(_ringBlueprint, 100),
            new BlueprintExecutor(_necklaceBlueprint, 100),
            new BlueprintExecutor(_armorBlueprint, 100),
            new BlueprintExecutor(_gauntletsBlueprint, 25),
            new BlueprintExecutor(_greavesBlueprint, 25),
            new BlueprintExecutor(_helmetBlueprint, 25),
            new BlueprintExecutor(_legguardsBlueprint, 25),
            new BlueprintExecutor(new GoldPouchBlueprint(gold, gold), 100)
        };
    }

    protected static GenericItemBlueprint CreateStockBlueprint(Type itemType)
    {
        return new GenericItemBlueprint(itemType, MinStockCondition, MaxStockCondition, MinStockQuality, MaxStockQuality, null);
    }

    protected static PoolItemBlueprint CreateStockBlueprint(ItemPool pool, Dictionary<ItemRarity, int> enchantmentTable = null)
    {
        return new PoolItemBlueprint(pool, MinStockCondition, MaxStockCondition, MinStockQuality, MaxStockQuality, enchantmentTable, MaterialTable, FabricTable);
    }
}
