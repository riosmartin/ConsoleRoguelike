using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class WeightColumn : ListColumn<ItemStack, Item>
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

    public ColoredString GetParentContent(ItemStack parent)
    {
        return _parser.Parse($"{StringAlignment.Center(parent.Weight + "kg", Width)}");
    }

    public ColoredString GetChildContent(Item child, bool shortVersion)
    {
        return _parser.Parse($"{StringAlignment.Center(child.Weight + "kg", Width)}");
    }
}