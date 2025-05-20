using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Blueprints;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Blueprints;

namespace ConsoleRoguelike.Demo.Characters.Blueprints;

public class BlacksmithBlueprint : HumanoidBlueprint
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
        {Material.Wood, 600 },
        {Material.Iron, 375 },
        {Material.Steel, 25 },
    };

    

    private static readonly ItemBlueprint _weaponBlueprint = 
        new MaterialItemBlueprint(typeof(BaseMeleeWeapon), 25, 100, 20, 40, _enchantmentTable, _materialTable);

    private static readonly ItemBlueprint _armorBlueprint =
        new GenericItemBlueprint(typeof(BaseChestPiece), 25, 75, 20, 40, _enchantmentTable);

    private static readonly ItemBlueprint _glovesBlueprint =
        new GenericItemBlueprint(typeof(BaseGloves), 25, 75, 20, 40, _enchantmentTable);

    private static readonly ItemBlueprint _bootsBlueprint =
        new GenericItemBlueprint(typeof(BaseGloves), 25, 75, 20, 40, _enchantmentTable);

    private static readonly ItemBlueprint _foodBlueprint =
        new GenericItemBlueprint(typeof(Apple), 60, 100, 40, 80, null);

    private static readonly List<BlueprintExecutor> _startingItems = new List<BlueprintExecutor>
    {
        new BlueprintExecutor(_weaponBlueprint, 100),
        new BlueprintExecutor(_armorBlueprint, 60),
        //new BlueprintExecutor(_glovesBlueprint, 10),
        //new BlueprintExecutor(_bootsBlueprint, 10),
        new BlueprintExecutor(_foodBlueprint, 100, 2, 6),
        new BlueprintExecutor(new GoldPouchBlueprint(25, 100), 100)
    };

    public BlacksmithBlueprint() : base(typeof(Blacksmith), _startingItems)
    {

    }
}

