using ConsoleRoguelike.Application.Shared;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists;

public class ItemStack : Parent<Item>
{
    public Type BaseItemType { get; }
    public List<Item> Children { get; }
    public string Name => BaseItemType.Name;
    public float Weight => Children.Sum(x => x.Weight);
    public int Value => Children.Sum(x => x.Value);
    public int AverageCurrentCondition => (int)(Children.Average(x => x.Condition.CurrentValue));
    public int AverageMaxCondition => (int)Children.Average(x => x.Condition.MaxValue);
    public int AverageQuality => (int)Children.Average(x => x.Quality.CurrentValue);
    public ItemCategory ItemCategory => Children.First().Category;
    public ItemStack(Item item)
    {
        Children = new List<Item>();
        BaseItemType = item.GetType();
        Children.Add(item);
    }

    public void AddItem(Item item)
    {
        Children.Add(item);
    }

    public void RemoveItem(Item item)
    {
        Children.Remove(item);
    }

    public Item First()
    {
        return Children.First();
    }
    public int Count()
    {
        return Children.Count;
    }
}