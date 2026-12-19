using ConsoleRoguelike.Demo.Crafting.Recipes;
using ConsoleRoguelike.Demo.Items.Instances.Ingots;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Tests.Crafting;

/// <summary>
/// What is particular to some of the recipes.
/// </summary>
public class DemoRecipesTests
{
    private readonly Hero _hero = TestCharacters.CreateHero();

    private static T Create<T>(int condition = 70, int quality = 50) where T : Item
    {
        return (T)Activator.CreateInstance(typeof(T), Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality));
    }

    [Fact]
    public void HempRopeIsAStarterRecipeAndSteelRequiresBaseSmithing25()
    {
        Hero hero = new Hero(Guid.NewGuid(), "New", 100);
        Recipe rope = new HempRopeRecipe();
        Recipe steel = new SteelIngotRecipe();
        IngredientRequirement hemp = Assert.Single(rope.Requirements.OfType<IngredientRequirement>());
        Assert.Equal(typeof(Hemp), hemp.ItemType);
        Assert.Equal(2, hemp.Amount);
        Assert.True(hero.KnowsRecipe(rope));
        Assert.False(hero.KnowsRecipe(steel));
        EventBag events = new();
        hero.AlterBaseSkill(CharacterSkill.Smithing, 24, events);
        hero.AlterBonusSkill(CharacterSkill.Smithing, 1, events);
        Assert.False(hero.KnowsRecipe(steel));
        hero.LearnRecipe(steel, events);
        Assert.False(hero.KnowsRecipe(steel));
        hero.AlterBaseSkill(CharacterSkill.Smithing, 1, events);
        Assert.True(hero.KnowsRecipe(steel));
    }
    [Fact]
    public void CookedMeatAndSurvival_AreKnownFromTheStart()
    {
        Hero newHero = new Hero(Guid.NewGuid(), "New", 100);
        Recipe[] known = { new CookedMeatRecipe(), new WaterFlaskRecipe(), new CampfireKitRecipe(), new TorchRecipe(), new BluePotionRecipe(), new ShortSwordRecipe() };
        Recipe[] unknown = { new MeatStewRecipe(), new BeerRecipe(), new SparkWandRecipe() };

        Assert.All(known, x => Assert.True(newHero.KnowsRecipe(x)));
        Assert.All(unknown, x => Assert.False(newHero.KnowsRecipe(x)));
    }

    [Fact]
    public void MeatStew_NeedsMeatVegetablesFireAndWater()
    {
        Recipe recipe = new MeatStewRecipe();

        Assert.Equal(new[] { (typeof(RawMeat), 1), (typeof(Vegetable), 4) }, recipe.Requirements.OfType<IngredientRequirement>().Select(x => (x.ItemType, x.Amount)));
        Assert.Equal(new[] { CraftingSource.Fire, CraftingSource.Water }, recipe.Requirements.OfType<SourceRequirement>().Select(x => x.Source));
    }

    [Fact]
    public void Vegetables_AreTheSixOfThem()
    {
        IEnumerable<string> vegetables = DemoItems.ConcreteTypes().Where(x => x.IsAssignableTo(typeof(Vegetable))).Select(x => x.Name).OrderBy(x => x);

        Assert.Equal(new[] { "Cabbage", "Carrot", "Garlic", "Onion", "Potato", "Tomato" }, vegetables);
    }

    [Fact]
    public void Sword_IsOfTheMetalOfItsIngots()
    {
        List<Item> steel = new List<Item> { Create<SteelIngot>(), Create<SteelIngot>() };
        List<Item> iron = new List<Item> { Create<IronIngot>(), Create<IronIngot>() };
        List<Item> bronze = new List<Item> { Create<BronzeIngot>(), Create<BronzeIngot>() };

        Assert.Equal(Material.Steel, ((ShortSword)new ShortSwordRecipe().CreateProducts(_hero, steel).Single()).Material);
        Assert.Equal(Material.Iron, ((ShortSword)new ShortSwordRecipe().CreateProducts(_hero, iron).Single()).Material);
        Assert.Equal(Material.Bronze, ((ShortSword)new ShortSwordRecipe().CreateProducts(_hero, bronze).Single()).Material);
    }

    [Fact]
    public void MineralRecipes_UseTheSpecifiedIngredients()
    {
        Assert.Equal(new[] { (typeof(CopperOre), 1), (typeof(TinOre), 1) }, new BronzeIngotRecipe().Requirements.OfType<IngredientRequirement>().Select(x => (x.ItemType, x.Amount)));
        Assert.Equal(new[] { (typeof(IronOre), 2) }, new IronIngotRecipe().Requirements.OfType<IngredientRequirement>().Select(x => (x.ItemType, x.Amount)));
        Assert.Equal(new[] { (typeof(IronIngot), 2), (typeof(Coal), 2) }, new SteelIngotRecipe().Requirements.OfType<IngredientRequirement>().Select(x => (x.ItemType, x.Amount)));
    }

    [Fact]
    public void CookedFish_AcceptsBothRawFishSizes()
    {
        CookedFishRecipe recipe = new CookedFishRecipe();
        IngredientRequirement requirement = Assert.Single(recipe.Requirements.OfType<IngredientRequirement>());
        foreach (Item fish in new Item[] { Create<SmallFish>(), Create<BigFish>() })
        {
            Assert.True(requirement.Accepts(fish));
            Assert.IsType<CookedFish>(Assert.Single(recipe.CreateProducts(_hero, new List<Item> { fish })));
        }
    }

    [Fact]
    public void SparkWand_CostsARedMana_AndIsMadeFullyCharged()
    {
        Recipe recipe = new SparkWandRecipe();

        Assert.Equal(1, Assert.Single(recipe.Costs).Value);
        Assert.Equal(100, recipe.CreateProducts(_hero, new List<Item> { Create<InertWand>(condition: 40) }).Single().Condition.CurrentValue);
    }

    [Fact]
    public void BluePotion_TheFlaskDoesntImproveIt()
    {
        Hero newHero = new Hero(Guid.NewGuid(), "New", 100);
        List<Item> ingredients = new List<Item>
        {
            Create<BlueBerry>(60, 40), Create<BlueBerry>(60, 40), Create<BlueBerry>(60, 40), Create<EmptyFlask>(100, 100),
        };

        Item potion = new BluePotionRecipe().CreateProducts(newHero, ingredients).Single();

        Assert.Equal((60, 40), (potion.Condition.CurrentValue, potion.Quality.CurrentValue));
    }
}
