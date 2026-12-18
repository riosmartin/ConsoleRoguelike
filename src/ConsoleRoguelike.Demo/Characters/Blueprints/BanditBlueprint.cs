using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Blueprints;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Blueprints;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Blueprints;

namespace ConsoleRoguelike.Demo.Characters.Blueprints;

public class BanditBlueprint : HumanoidBlueprint
{
    private static readonly Dictionary<ItemRarity, int> _enchantmentTable = new Dictionary<ItemRarity, int>() 
    {
        {ItemRarity.Common, 950 },
        {ItemRarity.Uncommon, 45 },
        {ItemRarity.Rare, 4 },
        {ItemRarity.Epic, 1 },
    };

    private static readonly Dictionary<Fabric, int> _fabricTable = new Dictionary<Fabric, int>()
    {
        {Fabric.Cloth, 950 },
        {Fabric.Leather, 45 },
        {Fabric.Hardleather, 4 },
    };

    private static readonly Dictionary<Material, int> _materialTable = new Dictionary<Material, int>()
    {
        {Material.Wood, 560 },
        {Material.Bronze, 40 },
        {Material.Iron, 375 },
        {Material.Steel, 25 },
    };

    private static readonly ItemBlueprint _weaponBlueprint = 
        new MaterialItemBlueprint(typeof(BaseMeleeWeapon), 25, 100, 20, 40, _enchantmentTable, _materialTable);

    private static readonly ItemBlueprint _vestBlueprint =
        new FabricItemBlueprint(typeof(Vest), 25, 75, 20, 40, _enchantmentTable, _fabricTable);

    private static readonly ItemBlueprint _glovesBlueprint =
        new FabricItemBlueprint(typeof(Gloves), 25, 75, 20, 40, _enchantmentTable, _fabricTable);

    private static readonly ItemBlueprint _bootsBlueprint =
        new FabricItemBlueprint(typeof(Boots), 25, 75, 20, 40, _enchantmentTable, _fabricTable);

    private static readonly ItemBlueprint _foodBlueprint =
        new GenericItemBlueprint(typeof(Apple), 60, 100, 40, 80, null);

    private static readonly ItemBlueprint _recipeBlueprint =
        new PoolItemBlueprint(ItemPool.Recipes, 25, 100, 20, 80, null);

    private static readonly List<BlueprintExecutor> _startingItems = new List<BlueprintExecutor>
    {
        new BlueprintExecutor(_weaponBlueprint, 100),
        new BlueprintExecutor(_vestBlueprint, 60),
        new BlueprintExecutor(_glovesBlueprint, 10),
        new BlueprintExecutor(_bootsBlueprint, 10),
        new BlueprintExecutor(_foodBlueprint, 100, 2, 6),
        new BlueprintExecutor(_recipeBlueprint, 5),
        new BlueprintExecutor(new GoldPouchBlueprint(1, 50), 100)
    };

    public BanditBlueprint() : base(typeof(Bandit), _startingItems)
    {

    }
}

