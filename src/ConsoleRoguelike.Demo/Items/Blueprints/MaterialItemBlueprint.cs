using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Blueprints;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Items.Blueprints;

public class MaterialItemBlueprint : ItemBlueprint
{
    public Type ItemType { get; }
    public int MinCondition { get; }
    public int MaxCondition { get; }
    public int MinQuality { get; }
    public int MaxQuality { get; }
    public Dictionary<ItemRarity, int> EnchantmentTable { get; }
    public Dictionary<Material, int> MaterialTable { get; }
    public MaterialItemBlueprint(Type itemType, 
                                 int minCondition, 
                                 int maxCondition, 
                                 int minQuality, 
                                 int maxQuality, 
                                 Dictionary<ItemRarity, int> enchantmentTable,
                                 Dictionary<Material, int> materialTable)
    {
        ItemType = itemType ?? throw new ArgumentNullException(nameof(itemType));
        if (!itemType.IsAssignableTo(typeof(Item)) || !itemType.IsAssignableTo(typeof(MadeOfMaterial)))
            throw new ArgumentException($"Received blueprint type is not assignable to Item or MadeOfMaterial");
        MinCondition = minCondition;
        MaxCondition = maxCondition;
        MinQuality = minQuality;
        MaxQuality = maxQuality;
        EnchantmentTable = enchantmentTable;
        MaterialTable = materialTable;
    }

    public Item Build(World world)
    {
        Type itemType = ItemType.IsAbstract ?
                        world.Properties.ItemTypes.Where(x => x.IsAssignableTo(ItemType)).ToList().Random() :
                        ItemType;

        Material material = Rng.WeightedRandom(MaterialTable);

        Item item = (Item)Activator.CreateInstance(itemType,
                                                   Guid.NewGuid(),
                                                   new ItemCondition(Rng.Int(MinCondition, MaxCondition)),
                                                   new ItemQuality(Rng.Int(MinQuality, MaxQuality)),
                                                   material);

        if (EnchantmentTable is not null && EnchantmentTable.Count > 0)
        {
            ItemRarity enchantmentRarity = Rng.WeightedRandom(EnchantmentTable);

            if (enchantmentRarity != ItemRarity.Common)
            {
                item.SetEnchantment(world.Properties.ItemEnchantments.Get(x => x.Rarity == enchantmentRarity && x.CanBeAppliedTo(item)).Random());
            }
        }

        return item;
    }
}