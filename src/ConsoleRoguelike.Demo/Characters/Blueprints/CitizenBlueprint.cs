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

public class CitizenBlueprint : HumanoidBlueprint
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
        {Fabric.Hardleather, 5 },
    };

    private static readonly Dictionary<Material, int> _materialTable = new Dictionary<Material, int>()
    {
        {Material.Wood, 680 },
        {Material.Bronze, 70 },
        {Material.Iron, 240 },
        {Material.Steel, 10 },
    };

    private static readonly ItemBlueprint _weaponBlueprint =
        new MaterialItemBlueprint(typeof(BaseMeleeWeapon), 25, 100, 20, 40, _enchantmentTable, _materialTable);

    private static readonly ItemBlueprint _armorBlueprint =
        new FabricItemBlueprint(typeof(Vest), 25, 75, 20, 40, _enchantmentTable, _fabricTable);

    private static readonly ItemBlueprint _foodBlueprint =
        new GenericItemBlueprint(typeof(Apple), 60, 100, 40, 80, null);

    private static readonly List<BlueprintExecutor> _startingItems = new List<BlueprintExecutor>
    {
        new BlueprintExecutor(_weaponBlueprint, 100),
        new BlueprintExecutor(_armorBlueprint, 60),
        new BlueprintExecutor(_foodBlueprint, 100, 2, 6),
        new BlueprintExecutor(new GoldPouchBlueprint(25, 100), 100)
    };

    public CitizenBlueprint() : this(typeof(Citizen))
    {

    }

    protected CitizenBlueprint(Type citizenType) : base(citizenType, _startingItems)
    {

    }
}

