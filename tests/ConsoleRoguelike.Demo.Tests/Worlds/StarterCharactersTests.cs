using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Instances.Ammunition;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Creation;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Tests.Worlds;

public class StarterCharactersTests
{
    [Fact]
    public void Shop_HasAmmunitionForBothWeaponTypes()
    {
        CharacterDraft draft = StarterCharacters.CreateDraft(new WorldGenerator().CreateWorldProperties(), 5, "Archer");
        Assert.Equal(20, draft.InStock.Count(x => x.Item is Arrow));
        Assert.Equal(20, draft.InStock.Count(x => x.Item is Bolt));
        Assert.Equal(40, draft.InStock.Where(x => x.Item.Category == ItemCategory.Ammunition).Select(x => x.Item.Id).Distinct().Count());
    }

    [Fact]
    public void Shop_HasAffordableToolsForAllGatheringActivities()
    {
        CharacterDraft draft = StarterCharacters.CreateDraft(new WorldGenerator().CreateWorldProperties(), 5, "Gatherer");
        StarterOffer pickaxe = draft.InStock.First(x => x.Item is Pickaxe { Material: Material.Iron });
        StarterOffer rod = draft.InStock.First(x => x.Item is FishingRod { Material: Material.Bronze });
        StarterOffer axe = draft.InStock.First(x => x.Item is ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes.HandAxe);
        Assert.True(draft.TryTrade(new[] { pickaxe.Id, rod.Id, axe.Id }, true));
    }

    [Fact]
    public void DraftsSharePricesButHaveIndependentInventory()
    {
        var properties = new WorldGenerator().CreateWorldProperties();
        CharacterDraft first = StarterCharacters.CreateDraft(properties, 53, "First");
        CharacterDraft second = StarterCharacters.CreateDraft(properties, 53, "Second");

        Assert.Equal(first.InStock.Select(x => (x.Item.GetType(), x.Item.Enchantment?.GetType(), x.Price)),
                     second.InStock.Select(x => (x.Item.GetType(), x.Item.Enchantment?.GetType(), x.Price)));
        Assert.Equal(10, first.InStock.Count(x => x.Item.Enchantment?.Rarity == ItemRarity.Uncommon));
        Assert.Equal(3, first.InStock.Count(x => x.Item.Enchantment?.Rarity == ItemRarity.Rare));
        Assert.All(first.InStock, x =>
        {
            Assert.Equal(100, x.Item.Condition.CurrentValue);
            Assert.Equal(50, x.Item.Quality.CurrentValue);
            Assert.Equal(x.Item.Value, x.Price);
            if (x.Item is MadeOfMaterial material)
                Assert.Equal(x.Item is Pickaxe ? Material.Iron : Material.Bronze, material.Material);
            if (x.Item is MadeOfFabric fabric)
                Assert.Equal(Fabric.Cloth, fabric.Fabric);
        });

        StarterOffer unit = first.InStock.First(x => x.Price < CharacterDraft.StartingGold);
        Assert.True(first.TryAlterSkill(CharacterSkill.Trading, 30));
        Assert.False(first.TryTrade(new[] { unit.Id, unit.Id }, true));
        Assert.True(first.TryTrade(new[] { unit.Id }, true));
        Assert.Equal(CharacterDraft.StartingGold - unit.Price, first.Hero.Gold);
        Assert.Same(unit.Item, Assert.Single(first.Hero.GetItems()));
        Assert.Empty(second.Hero.GetItems());
        Assert.True(first.TryTrade(new[] { unit.Id }, false));
        Assert.Equal(CharacterDraft.StartingGold, first.Hero.Gold);
    }

    [Fact]
    public void Draft_ReplaysTheFinalAllocation_AndFillsResources()
    {
        var properties = new WorldGenerator().CreateWorldProperties();
        CharacterDraft draft = StarterCharacters.CreateDraft(properties, 10, "Tester");
        Assert.True(draft.TryAlterAttribute(CharacterAttribute.Vitality, 10));
        Assert.False(draft.TryAlterAttribute(CharacterAttribute.Agility, 1));
        Assert.True(draft.TryAlterAttribute(CharacterAttribute.Vitality, -3));
        Assert.True(draft.TryAlterSkill(CharacterSkill.RedMagic, 15));
        Assert.True(draft.TryAlterSkill(CharacterSkill.RedMagic, -2));

        CharacterDraft replay = StarterCharacters.CreateDraft(properties, 10, "Different default");
        Assert.True(replay.TryApplyBuild(draft.CaptureBuild()));
        PlayerCharacter hero = replay.Finish();
        Assert.Equal(7, hero.GetAttribute(CharacterAttribute.Vitality));
        Assert.Equal(13, hero.GetSkill(CharacterSkill.RedMagic));
        Assert.Equal(107, hero.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(18, hero.GetResourceCurrentValue(CharacterResource.RedMana));
    }

    [Fact]
    public void Shop_Has2To4OfEachIngredientAndBasicFood_AndNoOtherFood()
    {
        WorldProperties properties = new WorldGenerator().CreateWorldProperties();
        List<Type> expected = DemoItems.ConcreteTypes().Where(x => x.IsAssignableTo(typeof(FoodIngredient)) || x.IsAssignableTo(typeof(BaseFoodBasic))).ToList();
        HashSet<int> quantities = new HashSet<int>();

        for (int seed = 0; seed < 30; seed++)
        {
            List<Item> stock = StarterCharacters.CreateDraft(properties, seed, "Trader").InStock.Select(x => x.Item).ToList();

            Assert.DoesNotContain(stock, x => x is RottenMatter or BaseDish or BaseDrink);
            foreach (Type type in expected)
            {
                int quantity = stock.Count(x => x.GetType() == type);
                Assert.InRange(quantity, 2, 4);
                quantities.Add(quantity);
            }
        }
        Assert.Equal(new[] { 2, 3, 4 }, quantities.OrderBy(x => x));
    }

    [Fact]
    public void Shop_HasABronzeRingAndNecklace_AlsoAmongTheEnchantedOffers()
    {
        WorldProperties properties = new WorldGenerator().CreateWorldProperties();
        List<StarterOffer> plain = StarterCharacters.CreateDraft(properties, 3, "Trader").InStock.Where(x => x.Item.Enchantment is null).ToList();

        Assert.Equal(262, Assert.Single(plain, x => x.Item is Ring).Price);
        Assert.Equal(393, Assert.Single(plain, x => x.Item is Necklace).Price);
        Assert.Contains(Enumerable.Range(0, 30).SelectMany(seed => StarterCharacters.CreateDraft(properties, seed, "Trader").InStock),
                        x => x.Item is BaseJewelry && x.Item.Enchantment is not null);
    }

    [Fact]
    public void Shop_TheSameSeed_HasTheSameQuantitiesAndJewelryResistances()
    {
        WorldProperties properties = new WorldGenerator().CreateWorldProperties();
        static List<(int, Type, int)> Describe(CharacterDraft draft)
        {
            return draft.InStock.Select(x => (x.Id, x.Item.GetType(), x.Item is BaseJewelry jewelry ? jewelry.GetResistance(Resistance.Magical) : 0)).ToList();
        }
        HashSet<bool> magical = new HashSet<bool>();

        for (int seed = 0; seed < 40; seed++)
        {
            CharacterDraft server = StarterCharacters.CreateDraft(properties, seed, "Server");
            CharacterDraft client = StarterCharacters.CreateDraft(properties, seed, "Client");

            Assert.Equal(Describe(server), Describe(client));
            magical.UnionWith(server.InStock.Select(x => x.Item).OfType<BaseJewelry>().Select(x => x.GetResistance(Resistance.Magical) > 0));
        }
        Assert.Equal(2, magical.Count);
    }
}
