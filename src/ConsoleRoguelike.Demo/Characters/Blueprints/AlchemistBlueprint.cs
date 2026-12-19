using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Blueprints;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.GameRules.Items.Blueprints;

namespace ConsoleRoguelike.Demo.Characters.Blueprints;

public class AlchemistBlueprint : BaseTraderBlueprint
{
    private const int Gold = 600;

    private static readonly ItemBlueprint _potionStockBlueprint =
        CreateStockBlueprint(ItemPool.Potions);

    private static readonly ItemBlueprint _berryStockBlueprint =
        CreateStockBlueprint(ItemPool.Berries);

    private static readonly ItemBlueprint _flaskStockBlueprint =
        CreateStockBlueprint(typeof(EmptyFlask));

    //Guaranteed, for the blue potion.
    private static readonly ItemBlueprint _blueBerryStockBlueprint =
        CreateStockBlueprint(typeof(BlueBerry));

    private static readonly PoolItemBlueprint _recipeStockBlueprint =
        CreateStockBlueprint(ItemPool.AlchemyRecipes);

    private static readonly List<BlueprintExecutor> _stock = new List<BlueprintExecutor>
    {
        new BlueprintExecutor(_potionStockBlueprint, 100, 15, 15),
        new BlueprintExecutor(_berryStockBlueprint, 100, 10, 10),
        new BlueprintExecutor(_flaskStockBlueprint, 100, 10, 10),
        new BlueprintExecutor(_blueBerryStockBlueprint, 100, 10, 10),
        new BlueprintExecutor(CreateStockBlueprint(typeof(RedBerry)), 100, 3, 3),
        new BlueprintExecutor(CreateStockBlueprint(typeof(GreenBerry)), 100, 3, 3),
        new BlueprintExecutor(CreateStockBlueprint(typeof(BlackBerry)), 100, 3, 3),
        new BlueprintExecutor(CreateStockBlueprint(typeof(AloeVera)), 100, 10, 10),
        new CopyForEachPlayerExecutor(_recipeStockBlueprint)
    };

    public AlchemistBlueprint() : base(typeof(Alchemist), Gold, _stock)
    {

    }
}
