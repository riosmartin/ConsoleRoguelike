using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Blueprints;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Items.Blueprints;

/// <summary>
/// Builds an item of any type of a pool, each one as likely, with a material or a fabric if it is made of one.
/// </summary>
public class PoolItemBlueprint : ItemBlueprint
{
    public ItemPool Pool { get; }
    public int MinCondition { get; }
    public int MaxCondition { get; }
    public int MinQuality { get; }
    public int MaxQuality { get; }
    public Dictionary<ItemRarity, int> EnchantmentTable { get; }
    public Dictionary<Material, int> MaterialTable { get; }
    public Dictionary<Fabric, int> FabricTable { get; }
    public PoolItemBlueprint(ItemPool pool,
                             int minCondition,
                             int maxCondition,
                             int minQuality,
                             int maxQuality,
                             Dictionary<ItemRarity, int> enchantmentTable,
                             Dictionary<Material, int> materialTable = null,
                             Dictionary<Fabric, int> fabricTable = null)
    {
        Pool = pool ?? throw new ArgumentNullException(nameof(pool));
        MinCondition = minCondition;
        MaxCondition = maxCondition;
        MinQuality = minQuality;
        MaxQuality = maxQuality;
        EnchantmentTable = enchantmentTable;
        MaterialTable = materialTable;
        FabricTable = fabricTable;
    }

    public Item Build(World world)
    {
        List<Type> types = Pool.GetTypes(world.Properties.ItemTypes);
        ItemRarity rarity = EnchantmentTable is not null && EnchantmentTable.Count > 0 ? Rng.WeightedRandom(EnchantmentTable) : ItemRarity.Common;

        if (rarity == ItemRarity.Common)
            return CreateItem(types.Random());

        //GetRandomApplicableEnchantment falls back to lower rarities, so only the items that accept this one are drawn, if any does.
        List<Item> candidates = types.Select(CreateItem).ToList();
        List<Item> enchantable = candidates.Where(x => world.Properties.ItemEnchantments.Get(enchantment => enchantment.Rarity == rarity && enchantment.CanBeAppliedTo(x)).Any())
                                           .ToList();
        Item item = (enchantable.Any() ? enchantable : candidates).Random();
        item.SetEnchantment(world.Properties.ItemEnchantments.GetRandomApplicableEnchantment(item, rarity));
        return item;
    }

    private Item CreateItem(Type itemType)
    {
        List<object> arguments = new List<object> { Guid.NewGuid(), new ItemCondition(Rng.Int(MinCondition, MaxCondition)), new ItemQuality(Rng.Int(MinQuality, MaxQuality)) };
        if (itemType.IsAssignableTo(typeof(MadeOfMaterial)))
            arguments.Add(Rng.WeightedRandom(MaterialTable));
        else if (itemType.IsAssignableTo(typeof(MadeOfFabric)))
            arguments.Add(Rng.WeightedRandom(FabricTable));

        return (Item)Activator.CreateInstance(itemType, arguments.ToArray());
    }
}
