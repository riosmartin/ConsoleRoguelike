using System.Globalization;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Wands;

namespace ConsoleRoguelike.Application.Tests.Screens.Inventories.ItemLists;

public class ItemColumnsTests
{
    private readonly Hero _hero = new Hero(Guid.NewGuid(), "Hero", 100, 100);

    private static ItemStack CreateStack(Type itemType, int count)
    {
        ItemStack stack = new ItemStack(DemoItemFactory.Create(itemType));
        for (int i = 1; i < count; i++)
        {
            stack.AddItem(DemoItemFactory.Create(itemType));
        }
        return stack;
    }

    [Theory]
    [InlineData(typeof(Apple), "5 Apples")]
    [InlineData(typeof(RawMeat), "5 Raw Meat")]
    [InlineData(typeof(SparkWand), "5 Wands of Sparks")]
    [InlineData(typeof(Gloves), "5 Gloves")]
    public void NameColumn_OfSeveralItems_UsesTheirPlural(Type itemType, string expectedName)
    {
        InventoryItemNameColumn column = new InventoryItemNameColumn(53, _hero);

        Assert.EndsWith($" {expectedName}", column.GetParentContent(CreateStack(itemType, 5)).String.TrimEnd());
    }

    [Fact]
    public void NameColumn_OfOneItem_IsItsFullName()
    {
        InventoryItemNameColumn column = new InventoryItemNameColumn(53, _hero);

        Assert.EndsWith(" Apple", column.GetParentContent(CreateStack(typeof(Apple), 1)).String.TrimEnd());
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("es-AR")]
    public void WeightColumn_WritesDecimalsAsTheLanguageOfTheGame_NotAsTheSystem(string systemCulture)
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(systemCulture);
        try
        {
            ItemStack stack = CreateStack(typeof(Apple), 1);
            string expected = stack.Weight.ToString("0.00", CultureInfo.InvariantCulture) + "kg";

            Assert.Equal(expected, new WeightColumn(10).GetParentContent(stack).String.Trim());
            Assert.Equal(expected, new WeightColumn(10).GetChildContent(stack.First()).String.Trim());
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }
}
