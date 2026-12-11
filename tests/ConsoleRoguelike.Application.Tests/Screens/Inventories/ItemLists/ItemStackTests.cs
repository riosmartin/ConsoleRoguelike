using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;

namespace ConsoleRoguelike.Application.Tests.Screens.Inventories.ItemLists;

public class ItemStackTests
{
    [Fact]
    public void Constructor_StartsTheStackWithTheItem()
    {
        Item item = TestItems.Create();

        ItemStack stack = new ItemStack(item);

        Assert.Equal(typeof(BaseItem), stack.BaseItemType);
        Assert.Equal(nameof(BaseItem), stack.Name);
        Assert.Equal(1, stack.Count());
        Assert.Same(item, stack.First());
    }

    [Fact]
    public void AddItem_And_RemoveItem_UpdateChildren()
    {
        Item first = TestItems.Create();
        Item second = TestItems.Create();
        ItemStack stack = new ItemStack(first);

        stack.AddItem(second);
        Assert.Equal(new[] { first, second }, stack.Children);

        stack.RemoveItem(first);
        Assert.Equal(new[] { second }, stack.Children);
    }

    [Fact]
    public void AggregatedValues_AreComputedFromTheChildren()
    {
        ItemStack stack = new ItemStack(TestItems.Create(baseValue: 100, condition: 20, quality: 40, weight: 1.5f, category: ItemCategory.Tool));
        stack.AddItem(TestItems.Create(baseValue: 100, condition: 60, quality: 40, weight: 0.5f, category: ItemCategory.Misc));

        Assert.Equal(2f, stack.Weight);
        Assert.Equal(130 + 150, stack.Value);
        Assert.Equal(40, stack.AverageCurrentCondition);
        Assert.Equal(100, stack.AverageMaxCondition);
        Assert.Equal(40, stack.AverageQuality);
        Assert.Equal(ItemCategory.Tool, stack.ItemCategory);
    }

    [Fact]
    public void Averages_AreTruncated()
    {
        ItemStack stack = new ItemStack(TestItems.Create(condition: 10, quality: 10));
        stack.AddItem(TestItems.Create(condition: 11, quality: 11));

        Assert.Equal(10, stack.AverageCurrentCondition);
        Assert.Equal(10, stack.AverageQuality);
    }
}
