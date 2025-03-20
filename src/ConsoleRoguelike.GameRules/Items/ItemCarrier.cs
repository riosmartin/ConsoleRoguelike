using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Items;

public interface ItemCarrier
{
    public void AlterGold(int delta, EventBag eventBag);
    public int Gold { get; }
    public bool HasItem(Item item);
    public void AddItem(Item item);
    public void RemoveItem(Item item);
    public List<Item> GetItems();
}