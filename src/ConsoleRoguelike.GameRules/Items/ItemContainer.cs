namespace ConsoleRoguelike.GameRules.Items;

public class ItemContainer
{
    public List<Item> Items { get; }

    public ItemContainer()
    {
        Items = new List<Item>();
    }

    public ItemContainer(List<Item> items)
    {
        Items = new List<Item>(items ?? throw new ArgumentNullException(nameof(items)));
    }

    public int Count()
    {
        return Items.Count;
    }

    public List<Item> GetItems()
    {
        return Items;
    }

    public List<Item> GetItems(Func<Item, bool> predicate)
    {
        return Items.Where(predicate)
                    .ToList();
    }

    public bool Contains(Item item)
    {
        return Items.Contains(item);
    }

    public void RemoveItem(Item item)
    {
        Items.Remove(item);
    }

    public void AddItem(Item item)
    {
        //TODO : Implement Stacking
        Items.Add(item);
    }
}