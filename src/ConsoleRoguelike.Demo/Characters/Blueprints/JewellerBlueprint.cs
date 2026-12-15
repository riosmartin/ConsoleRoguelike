using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Items.Blueprints;

namespace ConsoleRoguelike.Demo.Characters.Blueprints;

public class JewellerBlueprint : BaseTraderBlueprint
{
    private const int Gold = 1500;

    private static readonly ItemBlueprint _jewelryStockBlueprint =
        CreateStockBlueprint(ItemPool.Jewelry);

    private static readonly List<BlueprintExecutor> _stock = new List<BlueprintExecutor>
    {
        new BlueprintExecutor(_jewelryStockBlueprint, 100, 10, 10)
    };

    public JewellerBlueprint() : base(typeof(Jeweller), Gold, _stock)
    {

    }
}
