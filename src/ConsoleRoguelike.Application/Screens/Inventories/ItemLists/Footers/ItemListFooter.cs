using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Footers;

public interface ItemListFooter
{
    public void Draw(ScreenSurface contents, List<Item> items);
}