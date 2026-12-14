using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Instances.Wands;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Creation;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Enchantments;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Worlds;

public static class StarterCharacters
{
    public static CharacterDraft CreateDraft(WorldProperties properties, int seed, string name)
    {
        return new CharacterDraft(new Hero(Guid.NewGuid(), name, 100, 100), CreateOffers(properties, new Random(seed)));
    }

    private static List<StarterOffer> CreateOffers(WorldProperties properties, Random random)
    {
        List<StarterOffer> offers = new();
        List<Type> equipment = new();
        foreach (Type type in properties.ItemTypes.Where(x => x.Assembly == typeof(StarterCharacters).Assembly)
                                                  .OrderBy(x => x.FullName, StringComparer.Ordinal))
        {
            int quantity = StockQuantity(type);
            if (quantity == 0)
                continue;
            if (quantity == 1)
                equipment.Add(type);
            for (int i = 0; i < quantity; i++)
                AddOffer(CreateItem(type));
        }

        AddEnchantedOffers(ItemRarity.Uncommon, 10);
        AddEnchantedOffers(ItemRarity.Rare, 3);
        return offers;

        void AddOffer(Item item)
        {
            offers.Add(new StarterOffer(offers.Count, item, item.Value));
        }

        void AddEnchantedOffers(ItemRarity rarity, int quantity)
        {
            List<ItemEnchantment> enchantments = properties.ItemEnchantments.Get(x => x.Rarity == rarity &&
                x.GetType().Assembly == typeof(StarterCharacters).Assembly)
                .OrderBy(x => x.GetType().FullName, StringComparer.Ordinal).ToList();
            var compatible = (from type in equipment
                              let sample = CreateItem(type)
                              from enchantment in enchantments
                              where enchantment.CanBeAppliedTo(sample)
                              select (Type: type, Enchantment: enchantment)).ToList();
            for (int i = 0; i < quantity; i++)
            {
                var choice = compatible[random.Next(compatible.Count)];
                Item item = CreateItem(choice.Type);
                item.SetEnchantment(choice.Enchantment);
                AddOffer(item);
            }
        }
    }

    private static int StockQuantity(Type type)
    {
        if (typeof(BaseLightArmor).IsAssignableFrom(type) || typeof(BaseHeavyArmor).IsAssignableFrom(type) ||
            typeof(BaseMeleeWeapon).IsAssignableFrom(type) || typeof(BaseRangedWeapon).IsAssignableFrom(type))
            return 1;
        if (typeof(BasePotion).IsAssignableFrom(type) || typeof(BaseMagicWand).IsAssignableFrom(type) || type == typeof(InertWand))
            return 3;
        return typeof(BaseFood).IsAssignableFrom(type) ? 5 : 0;
    }

    private static Item CreateItem(Type type)
    {
        List<object> arguments = new() { Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50) };
        if (typeof(MadeOfMaterial).IsAssignableFrom(type))
            arguments.Add(Material.Wood);
        else if (typeof(MadeOfFabric).IsAssignableFrom(type))
            arguments.Add(Fabric.Cloth);

        Item item = (Item)Activator.CreateInstance(type, arguments.ToArray());
        if (item is BaseMeleeWeapon or BaseRangedWeapon)
        {
            Material material = ((MadeOfMaterial)item).Material;
            item.AlterBaseValue((int)(item.BaseValue * (material.GetMaterialMultiplier() - 1f)));
        }
        return item;
    }
}
