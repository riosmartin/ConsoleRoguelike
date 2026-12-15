using ConsoleRoguelike.Demo.Items.Blueprints;
using ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Blueprints;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Blueprints;

namespace ConsoleRoguelike.Demo.Characters.Blueprints;

public class GuardBlueprint : HumanoidBlueprint
{
    private static readonly Dictionary<ItemRarity, int> _enchantmentTable = new Dictionary<ItemRarity, int>()
    {
        {ItemRarity.Common, 950 },
        {ItemRarity.Uncommon, 45 },
        {ItemRarity.Rare, 4 },
        {ItemRarity.Epic, 1 },
    };

    private static readonly Dictionary<Material, int> _materialTable = new Dictionary<Material, int>()
    {
        {Material.Iron, 1000 },
    };

    private static readonly ItemBlueprint _weaponBlueprint =
        new MaterialItemBlueprint(typeof(LongSword), 60, 100, 40, 80, _enchantmentTable, _materialTable);

    private static readonly ItemBlueprint _armorBlueprint =
        new MaterialItemBlueprint(typeof(Platemail), 50, 100, 20, 40, _enchantmentTable, _materialTable);

    private static readonly ItemBlueprint _helmetBlueprint =
        new MaterialItemBlueprint(typeof(Helmet), 50, 100, 20, 40, _enchantmentTable, _materialTable);

    private static readonly ItemBlueprint _gauntletsBlueprint =
        new MaterialItemBlueprint(typeof(Gauntlets), 50, 100, 20, 40, _enchantmentTable, _materialTable);

    private static readonly ItemBlueprint _legguardsBlueprint =
        new MaterialItemBlueprint(typeof(Legguards), 50, 100, 20, 40, _enchantmentTable, _materialTable);

    private static readonly ItemBlueprint _greavesBlueprint =
        new MaterialItemBlueprint(typeof(Greaves), 50, 100, 20, 40, _enchantmentTable, _materialTable);

    private static readonly ItemBlueprint _foodBlueprint =
        new GenericItemBlueprint(typeof(Apple), 60, 100, 40, 80, null);

    private static readonly List<BlueprintExecutor> _startingItems = new List<BlueprintExecutor>
    {
        new BlueprintExecutor(_weaponBlueprint, 100),
        new BlueprintExecutor(_armorBlueprint, 100),
        new BlueprintExecutor(_helmetBlueprint, 50),
        new BlueprintExecutor(_gauntletsBlueprint, 25),
        new BlueprintExecutor(_legguardsBlueprint, 25),
        new BlueprintExecutor(_greavesBlueprint, 25),
        new BlueprintExecutor(_foodBlueprint, 100, 1, 3),
        new BlueprintExecutor(new GoldPouchBlueprint(10, 50), 100)
    };

    public GuardBlueprint() : this(typeof(Guard))
    {

    }

    protected GuardBlueprint(Type guardType) : base(guardType, _startingItems)
    {

    }
}
