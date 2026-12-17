using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Items.Blueprints;

namespace ConsoleRoguelike.Demo.Characters.Blueprints;

public class FoodVendorBlueprint : BaseTraderBlueprint
{
    private const int Gold = 300;

    private static readonly ItemBlueprint _ingredientStockBlueprint =
        CreateStockBlueprint(ItemPool.FoodIngredients);

    private static readonly List<BlueprintExecutor> _stock = new List<BlueprintExecutor>
    {
        new BlueprintExecutor(_ingredientStockBlueprint, 100, 90, 135)
    };

    public FoodVendorBlueprint() : base(typeof(FoodVendor), Gold, _stock)
    {

    }
}
