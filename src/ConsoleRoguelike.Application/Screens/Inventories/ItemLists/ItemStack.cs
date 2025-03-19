using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists;

public class ItemStack
{
    public Type BaseItemType { get; }
    public List<Item> Items { get; }
    public string Name => BaseItemType.Name;
    public float Weight => Items.Sum(x => x.Weight);
    public int Value => Items.Sum(x => x.Value);
    public int AverageCurrentCondition => (int)(Items.Average(x => x.Condition.CurrentValue));
    public int AverageMaxCondition => (int)Items.Average(x => x.Condition.MaxValue);

    public ItemStack(Item item)
    {
        Items = new List<Item>();
        BaseItemType = item.GetType();
        Items.Add(item);
    }

    public void AddItem(Item item)
    {
        Items.Add(item);
    }

    public void RemoveItem(Item item)
    {
        Items.Remove(item);
    }

    public Item First()
    {
        return Items.First();
    }
    public int Count()
    {
        return Items.Count;
    }
}