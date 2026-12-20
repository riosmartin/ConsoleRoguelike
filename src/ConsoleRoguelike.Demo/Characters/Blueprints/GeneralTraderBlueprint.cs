using ConsoleRoguelike.Demo.Items.Blueprints;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Ingots;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items.Blueprints;

namespace ConsoleRoguelike.Demo.Characters.Blueprints;

public class GeneralTraderBlueprint : BaseTraderBlueprint
{
    private static readonly Dictionary<Material, int> _pickaxeMaterials = new Dictionary<Material, int>
    {
        { Material.Iron, 90 },
        { Material.Steel, 10 },
    };

    private static readonly Dictionary<Material, int> _rodMaterials = new Dictionary<Material, int>
    {
        { Material.Bronze, 75 },
        { Material.Iron, 20 },
        { Material.Steel, 5 },
    };

    private static MaterialItemBlueprint ToolStock(Type type, Dictionary<Material, int> materials)
    {
        return new MaterialItemBlueprint(type, MinStockCondition, MaxStockCondition, MinStockQuality, MaxStockQuality, null, materials);
    }

    private static readonly List<BlueprintExecutor> _stock = new List<BlueprintExecutor>
    {
        new BlueprintExecutor(CreateStockBlueprint(typeof(ClothRoll)), 100, 5, 5),
        new BlueprintExecutor(CreateStockBlueprint(typeof(Hemp)), 100, 10, 10),
        new BlueprintExecutor(CreateStockBlueprint(typeof(ConsoleRoguelike.Demo.Items.Instances.Recipes.TentRecipeItem)), 100, 1, 1),
        new BlueprintExecutor(ToolStock(typeof(Pickaxe), new Dictionary<Material, int> { { Material.Iron, 1 } }), 100),
        new BlueprintExecutor(ToolStock(typeof(Pickaxe), _pickaxeMaterials), 100, 3, 5),
        new BlueprintExecutor(ToolStock(typeof(FishingRod), new Dictionary<Material, int> { { Material.Bronze, 1 } }), 100),
        new BlueprintExecutor(ToolStock(typeof(FishingRod), _rodMaterials), 100, 3, 5),
        new BlueprintExecutor(ToolStock(typeof(HandAxe), new Dictionary<Material, int> { { Material.Bronze, 1 } }), 100),
        new BlueprintExecutor(ToolStock(typeof(BaseAxe), MaterialTable), 100, 3, 5),
        new BlueprintExecutor(CreateStockBlueprint(typeof(WoodLog)), 100, 15, 25),
        new BlueprintExecutor(CreateStockBlueprint(typeof(CopperOre)), 100, 8, 12),
        new BlueprintExecutor(CreateStockBlueprint(typeof(TinOre)), 100, 8, 12),
        new BlueprintExecutor(CreateStockBlueprint(typeof(Coal)), 100, 8, 12),
        new BlueprintExecutor(CreateStockBlueprint(typeof(IronOre)), 100, 8, 12),
        new BlueprintExecutor(CreateStockBlueprint(typeof(BronzeIngot)), 100, 4, 6),
        new BlueprintExecutor(CreateStockBlueprint(typeof(IronIngot)), 100, 4, 6),
        new BlueprintExecutor(CreateStockBlueprint(typeof(SteelIngot)), 100, 2, 4),
        new BlueprintExecutor(CreateStockBlueprint(typeof(Torch)), 100, 4, 6),
    };

    public GeneralTraderBlueprint() : base(typeof(GeneralTrader), 1000, _stock)
    {
    }
}
