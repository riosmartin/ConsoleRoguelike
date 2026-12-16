namespace ConsoleRoguelike.Demo.Tests.Items;

public class FoodTiersTests
{
    private static List<Item> AllItems()
    {
        return DemoItems.ConcreteTypes().Select(x => DemoItems.Create(x, 0, 0)).ToList();
    }

    [Theory]
    [InlineData(typeof(Bread), ItemCategory.ConsumableFoodBasic, 0.2f, 20, 8)]
    [InlineData(typeof(Cheese), ItemCategory.ConsumableFoodBasic, 0.2f, 20, 8)]
    [InlineData(typeof(CookedMeat), ItemCategory.ConsumableFoodBasic, 0.15f, 30, 15)]
    [InlineData(typeof(Beer), ItemCategory.ConsumableDrink, 0.3f, 20, 5)]
    [InlineData(typeof(MeatStew), ItemCategory.ConsumableDish, 0.5f, 60, 40)]
    [InlineData(typeof(Apple), ItemCategory.ConsumableFoodIngredient, 0.15f, 15, 5)]
    [InlineData(typeof(RawMeat), ItemCategory.ConsumableFoodIngredient, 0.1f, 15, 5)]
    [InlineData(typeof(Carrot), ItemCategory.ConsumableFoodIngredient, 0.1f, 10, 4)]
    [InlineData(typeof(Potato), ItemCategory.ConsumableFoodIngredient, 0.15f, 10, 4)]
    [InlineData(typeof(Cabbage), ItemCategory.ConsumableFoodIngredient, 0.5f, 12, 5)]
    [InlineData(typeof(Tomato), ItemCategory.ConsumableFoodIngredient, 0.1f, 10, 3)]
    [InlineData(typeof(Onion), ItemCategory.ConsumableFoodIngredient, 0.1f, 8, 2)]
    [InlineData(typeof(Garlic), ItemCategory.ConsumableFoodIngredient, 0.05f, 8, 1)]
    [InlineData(typeof(RottenMatter), ItemCategory.Rotten, 0.25f, 5, 3)]
    public void Food_HasItsTierWeightValueAndFood(Type type, ItemCategory category, float weight, int value, int food)
    {
        BaseFood item = (BaseFood)DemoItems.Create(type, 0, 0);

        Assert.Equal(category, item.Category);
        Assert.Equal(weight, item.Weight);
        Assert.Equal(value, item.BaseValue);
        Assert.Equal(food, item.BaseFoodValue);
        Assert.Empty(item.UseCost);
        Assert.True(item.ConsumesTurn);
    }

    [Fact]
    public void Categories_AgreeWithTheClassesAndInterfaces()
    {
        Assert.All(AllItems(), x =>
        {
            Assert.Equal(x.Category == ItemCategory.ConsumableFoodIngredient, x is FoodIngredient);
            Assert.Equal(x.Category == ItemCategory.ConsumableFoodBasic, x is BaseFoodBasic);
            Assert.Equal(x.Category == ItemCategory.ConsumableDish, x is BaseDish);
            Assert.Equal(x.Category == ItemCategory.ConsumableDrink, x is BaseDrink);
        });
    }

    [Fact]
    public void Berries_IncludeThePurpleOne()
    {
        Type[] expected = { typeof(BlackBerry), typeof(BlueBerry), typeof(GreenBerry), typeof(PurpleBerry), typeof(RedBerry) };

        Assert.Equal(expected, AllItems().Where(x => x is Berry).Select(x => x.GetType()).OrderBy(x => x.Name));
    }

    [Fact]
    public void Prices_GrowWithTheTiers()
    {
        List<Item> items = AllItems();
        int dearestIngredient = items.Where(x => x is FoodIngredient).Max(x => x.Value);
        int dearestBasic = items.Where(x => x is BaseFoodBasic).Max(x => x.Value);

        Assert.All(items.Where(x => x is BaseFoodBasic or BaseDrink), x => Assert.True(x.Value > dearestIngredient, x.GetType().Name));
        Assert.All(items.Where(x => x is BaseDish), x => Assert.True(x.Value > dearestBasic, x.GetType().Name));
    }

    [Fact]
    public void Dishes_RestoreTheMostFood()
    {
        List<BaseFood> food = AllItems().OfType<BaseFood>().ToList();
        int mostOfTheOthers = food.Where(x => x is not BaseDish).Max(x => x.BaseFoodValue);

        Assert.All(food.OfType<BaseDish>(), x => Assert.True(x.BaseFoodValue > mostOfTheOthers, x.GetType().Name));
    }

    [Fact]
    public void BlankScroll_IsAScrollThatDoesNothing()
    {
        BlankScroll scroll = new BlankScroll(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0));

        Assert.IsAssignableFrom<BaseScroll>(scroll);
        Assert.Equal(ItemCategory.ScrollBlank, scroll.Category);
        Assert.Equal(0.05f, scroll.Weight);
        Assert.Equal(20, scroll.BaseValue);
        Assert.False(scroll is UsableOnSelfItem or UsableOnTileItem or UsableOnItemItem);
    }
}
