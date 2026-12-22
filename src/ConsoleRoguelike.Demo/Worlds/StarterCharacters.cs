using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Instances.Ammunition;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Wands;
using ConsoleRoguelike.Demo.Items.Jewelries;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Creation;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Enchantments;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Worlds;

public static class StarterCharacters
{
    private const int MinFoodQuantity = 2;
    private const int MaxFoodQuantity = 4;

    public static CharacterDraft CreateDraft(WorldProperties properties, int seed, string name)
    {
        Hero hero = new Hero(Guid.NewGuid(), name, 100);
        hero.BindAbilities(properties.CharacterAbilities, new EventBag());
        return new CharacterDraft(hero, CreateOffers(properties, new Random(seed)));
    }

    private static List<StarterOffer> CreateOffers(WorldProperties properties, Random random)
    {
        List<StarterOffer> offers = new();
        List<Type> equipment = new();
        foreach (Type type in properties.ItemTypes.Where(x => x.Assembly == typeof(StarterCharacters).Assembly)
                                                  .OrderBy(x => x.FullName, StringComparer.Ordinal))
        {
            int quantity = StockQuantity(type, random);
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
            //Each player's shop is created again from its seed by the server, so it can't have anything from the global Rng.
            if (item is BaseJewelry jewelry)
                jewelry.SetResistance(random.Next(2) == 0 ? Resistance.Magical : Resistance.Phantasmal);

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

    private static int StockQuantity(Type type, Random random)
    {
        if (type == typeof(Pickaxe) || type == typeof(FishingRod))
            return 1;
        if (type == typeof(Arrow) || type == typeof(Bolt))
            return 20;
        if (typeof(BaseLightArmor).IsAssignableFrom(type) || typeof(BaseHeavyArmor).IsAssignableFrom(type) || typeof(BaseShield).IsAssignableFrom(type) || typeof(BaseJewelry).IsAssignableFrom(type) ||
            typeof(BaseMeleeWeapon).IsAssignableFrom(type) || typeof(BaseRangedWeapon).IsAssignableFrom(type))
            return 1;
        if (typeof(BasePotion).IsAssignableFrom(type) || typeof(BaseMagicWand).IsAssignableFrom(type) || type == typeof(InertWand))
            return 3;
        if (typeof(FoodIngredient).IsAssignableFrom(type) || typeof(BaseFoodBasic).IsAssignableFrom(type))
            return random.Next(MinFoodQuantity, MaxFoodQuantity + 1);
        return 0;
    }

    private static Item CreateItem(Type type)
    {
        List<object> arguments = new() { Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50) };
        if (typeof(MadeOfMaterial).IsAssignableFrom(type))
            arguments.Add(type == typeof(Pickaxe) ? Material.Iron : Material.Bronze);
        else if (typeof(MadeOfFabric).IsAssignableFrom(type))
            arguments.Add(Fabric.Cloth);

        return (Item)Activator.CreateInstance(type, arguments.ToArray());
    }
}
