namespace ConsoleRoguelike.GameRules.Tests.Items;

public class ItemContainerTests
{
    private readonly ItemContainer _container = new ItemContainer();

    [Fact]
    public void NewContainer_IsEmpty()
    {
        Assert.Equal(0, _container.Count());
        Assert.Empty(_container.GetItems());
    }

    [Fact]
    public void AddItem_StoresItemsInOrder()
    {
        Item first = TestItems.Create();
        Item second = TestItems.Create();

        _container.AddItem(first);
        _container.AddItem(second);

        Assert.Equal(2, _container.Count());
        Assert.Equal(new[] { first, second }, _container.GetItems());
        Assert.True(_container.Contains(first));
    }

    [Fact]
    public void AddItem_SameItemTwice_DoesNotStack()
    {
        Item item = TestItems.Create();

        _container.AddItem(item);
        _container.AddItem(item);

        Assert.Equal(2, _container.Count());
    }

    [Fact]
    public void RemoveItem_RemovesOnlyThatItem()
    {
        Item first = TestItems.Create();
        Item second = TestItems.Create();
        _container.AddItem(first);
        _container.AddItem(second);

        _container.RemoveItem(first);

        Assert.False(_container.Contains(first));
        Assert.Equal(new[] { second }, _container.Items);
    }

    [Fact]
    public void RemoveItem_MissingItem_DoesNothing()
    {
        _container.AddItem(TestItems.Create());

        _container.RemoveItem(TestItems.Create());

        Assert.Equal(1, _container.Count());
    }

    [Fact]
    public void GetItems_ReturnsTheUnderlyingList()
    {
        Assert.Same(_container.Items, _container.GetItems());
    }

    [Fact]
    public void GetItemsWithPredicate_ReturnsMatchingItems()
    {
        Item cheap = TestItems.Create(baseValue: 5);
        Item expensive = TestItems.Create(baseValue: 500);
        _container.AddItem(cheap);
        _container.AddItem(expensive);

        List<Item> result = _container.GetItems(x => x.Value > 100);

        Assert.Equal(new[] { expensive }, result);
    }
}
