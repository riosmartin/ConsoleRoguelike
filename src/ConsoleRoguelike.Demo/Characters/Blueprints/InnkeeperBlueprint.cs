using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Blueprints;
using ConsoleRoguelike.GameRules.Items.Blueprints;

namespace ConsoleRoguelike.Demo.Characters.Blueprints;

public class InnkeeperBlueprint : BaseTraderBlueprint
{
    private const int Gold = 500;

    private static readonly ItemBlueprint _drinkStockBlueprint =
        CreateStockBlueprint(ItemPool.Drinks);

    private static readonly ItemBlueprint _dishStockBlueprint =
        CreateStockBlueprint(ItemPool.Dishes);

    private static readonly ItemBlueprint _basicFoodStockBlueprint =
        CreateStockBlueprint(ItemPool.BasicFood);

    private static readonly PoolItemBlueprint _recipeStockBlueprint =
        CreateStockBlueprint(ItemPool.CookingRecipes);

    private static readonly List<BlueprintExecutor> _stock = new List<BlueprintExecutor>
    {
        new BlueprintExecutor(_drinkStockBlueprint, 100, 10, 15),
        new BlueprintExecutor(_dishStockBlueprint, 100, 5, 10),
        new BlueprintExecutor(_basicFoodStockBlueprint, 100, 10, 15),
        new CopyForEachPlayerExecutor(_recipeStockBlueprint)
    };

    public InnkeeperBlueprint() : base(typeof(Innkeeper), Gold, _stock)
    {

    }
}
