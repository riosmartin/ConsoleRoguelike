using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Blueprints;
using ConsoleRoguelike.Demo.Items.Instances.Wands;
using ConsoleRoguelike.GameRules.Items.Blueprints;

namespace ConsoleRoguelike.Demo.Characters.Blueprints;

public class MagicMerchantBlueprint : BaseTraderBlueprint
{
    private const int Gold = 1000;

    private static readonly ItemBlueprint _wandStockBlueprint =
        CreateStockBlueprint(ItemPool.Wands);

    private static readonly ItemBlueprint _inertWandStockBlueprint =
        new GenericItemBlueprint(typeof(InertWand), MinStockCondition, MaxStockCondition, MinStockQuality, MaxStockQuality, null);

    private static readonly ItemBlueprint _scrollStockBlueprint =
        CreateStockBlueprint(ItemPool.Scrolls);

    private static readonly PoolItemBlueprint _recipeStockBlueprint =
        CreateStockBlueprint(ItemPool.MagicRecipes);

    private static readonly List<BlueprintExecutor> _stock = new List<BlueprintExecutor>
    {
        new BlueprintExecutor(_wandStockBlueprint, 100, 5, 5),
        new BlueprintExecutor(_inertWandStockBlueprint, 100, 1, 2),
        new BlueprintExecutor(_scrollStockBlueprint, 100, 5, 5),
        new CopyForEachPlayerExecutor(_recipeStockBlueprint)
    };

    public MagicMerchantBlueprint() : base(typeof(MagicMerchant), Gold, _stock)
    {

    }
}
