using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Items.Blueprints;

namespace ConsoleRoguelike.Demo.Characters.Blueprints;

public class AlchemistBlueprint : BaseTraderBlueprint
{
    private const int Gold = 600;

    private static readonly ItemBlueprint _potionStockBlueprint =
        CreateStockBlueprint(ItemPool.Potions);

    private static readonly ItemBlueprint _berryStockBlueprint =
        CreateStockBlueprint(ItemPool.Berries);

    private static readonly List<BlueprintExecutor> _stock = new List<BlueprintExecutor>
    {
        new BlueprintExecutor(_potionStockBlueprint, 100, 15, 15),
        new BlueprintExecutor(_berryStockBlueprint, 100, 10, 10)
    };

    public AlchemistBlueprint() : base(typeof(Alchemist), Gold, _stock)
    {

    }
}
