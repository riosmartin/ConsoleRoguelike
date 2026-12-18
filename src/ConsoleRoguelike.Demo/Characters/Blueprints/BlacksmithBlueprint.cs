using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Blueprints;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Ingots;
using ConsoleRoguelike.Demo.Items.Instances.Ammunition;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Blueprints;

namespace ConsoleRoguelike.Demo.Characters.Blueprints;

public class BlacksmithBlueprint : BaseTraderBlueprint
{
    private const int Gold = 1500;

    private static readonly ItemBlueprint _weaponStockBlueprint =
        CreateStockBlueprint(ItemPool.Weapons);

    private static readonly ItemBlueprint _armorStockBlueprint =
        CreateStockBlueprint(ItemPool.Armors);

    private static readonly ItemBlueprint _uncommonStockBlueprint =
        CreateStockBlueprint(ItemPool.WeaponsAndArmors, new Dictionary<ItemRarity, int>() { {ItemRarity.Uncommon, 1 } });

    private static readonly ItemBlueprint _rareStockBlueprint =
        CreateStockBlueprint(ItemPool.WeaponsAndArmors, new Dictionary<ItemRarity, int>() { {ItemRarity.Rare, 1 } });

    private static readonly ItemBlueprint _logStockBlueprint =
        CreateStockBlueprint(typeof(WoodLog));

    private static readonly ItemBlueprint _arrowStockBlueprint =
        CreateStockBlueprint(typeof(Arrow));

    private static readonly ItemBlueprint _boltStockBlueprint =
        CreateStockBlueprint(typeof(Bolt));

    private static readonly ItemBlueprint _torchStockBlueprint =
        CreateStockBlueprint(typeof(Torch));

    private static readonly ItemBlueprint _ironStockBlueprint =
        CreateStockBlueprint(typeof(IronIngot));

    private static readonly ItemBlueprint _steelStockBlueprint =
        CreateStockBlueprint(typeof(SteelIngot));

    private static readonly PoolItemBlueprint _recipeStockBlueprint =
        CreateStockBlueprint(ItemPool.SmithingRecipes);

    private static readonly List<BlueprintExecutor> _stock = new List<BlueprintExecutor>
    {
        new BlueprintExecutor(_weaponStockBlueprint, 100, 8, 12),
        new BlueprintExecutor(_armorStockBlueprint, 100, 8, 12),
        new BlueprintExecutor(_uncommonStockBlueprint, 100, 2, 4),
        new BlueprintExecutor(_rareStockBlueprint, 50),
        new BlueprintExecutor(_arrowStockBlueprint, 100, 40, 40),
        new BlueprintExecutor(_boltStockBlueprint, 100, 40, 40),
        new BlueprintExecutor(_logStockBlueprint, 100, 10, 10),
        new BlueprintExecutor(_torchStockBlueprint, 100, 3, 3),
        new BlueprintExecutor(_ironStockBlueprint, 100, 10, 10),
        new BlueprintExecutor(_steelStockBlueprint, 100, 3, 3),
        new CopyForEachPlayerExecutor(_recipeStockBlueprint)
    };

    public BlacksmithBlueprint() : base(typeof(Blacksmith), Gold, _stock)
    {

    }
}
