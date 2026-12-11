using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Utils;

namespace ConsoleRoguelike.Application.Tests.Screens.Utils;

public class ItemSelectionUtilsTests
{
    [Fact]
    public void GetItemsFromSelection_NothingSelected_ReturnsNoItems()
    {
        Assert.Empty(ItemSelectionUtils.GetItemsFromSelection(new List<ItemStack>(), new List<Item>()));
    }

    [Fact]
    public void GetItemsFromSelection_ReturnsStackItemsFollowedBySelectedItems()
    {
        Item first = TestItems.Create();
        Item second = TestItems.Create();
        Item single = new OtherTestItem();
        ItemStack stack = new ItemStack(first);
        stack.AddItem(second);

        List<Item> result = ItemSelectionUtils.GetItemsFromSelection(new List<ItemStack> { stack }, new List<Item> { single });

        Assert.Equal(new[] { first, second, single }, result);
    }

    [Fact]
    public void GetItemsFromSelection_ItemSelectedTwice_IsReturnedOnce()
    {
        Item item = TestItems.Create();
        ItemStack stack = new ItemStack(item);

        List<Item> result = ItemSelectionUtils.GetItemsFromSelection(new List<ItemStack> { stack }, new List<Item> { item });

        Assert.Equal(new[] { item }, result);
    }
}
