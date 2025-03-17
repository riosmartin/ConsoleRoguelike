using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Rows;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class WeightColumn : ItemListColumn
{
    private readonly IParser _parser;
    public int Width { get; }

    public WeightColumn(int width)
    {
        Width = width;
        _parser = new Default();
    }

    public ColoredString GetHeader()
    {
        return _parser.Parse(StringAlignment.Center("Weight", Width));
    }

    public ColoredString GetItemContent(Item item, bool shortVersion)
    {
        return _parser.Parse($"{StringAlignment.Center(item.Weight + "kg", Width)}");
    }

    public ColoredString GetStackContent(ItemStack itemStack)
    {
        return _parser.Parse($"{StringAlignment.Center(itemStack.Weight + "kg", Width)}");
    }
}