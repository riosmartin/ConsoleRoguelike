using ConsoleRoguelike.Demo.Items;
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

    private static readonly List<BlueprintExecutor> _stock = new List<BlueprintExecutor>
    {
        new BlueprintExecutor(_weaponStockBlueprint, 100, 8, 12),
        new BlueprintExecutor(_armorStockBlueprint, 100, 8, 12),
        new BlueprintExecutor(_uncommonStockBlueprint, 100, 2, 4),
        new BlueprintExecutor(_rareStockBlueprint, 50)
    };

    public BlacksmithBlueprint() : base(typeof(Blacksmith), Gold, _stock)
    {

    }
}
