namespace ConsoleRoguelike.GameRules.Items;

public class ItemContainer
{
    public List<Item> Items { get; }


    public List<Item> GetItems(Func<Item, bool> predicate)
    {
        return Items.Where(predicate)
                    .ToList();
    }

    public void AddItem(Item item)
    {
        //TODO : Implement Stacking
        Items.Add(item);
    }
}