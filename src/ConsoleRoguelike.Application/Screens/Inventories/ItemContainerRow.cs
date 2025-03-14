using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories;

public interface ItemContainerRow
{
    public List<Item> GetItems();
    public bool IsSelected { get; }
    public void Select();
    public void Unselect();
}