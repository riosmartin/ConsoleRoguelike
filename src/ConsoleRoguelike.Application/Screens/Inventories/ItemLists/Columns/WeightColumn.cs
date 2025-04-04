using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class WeightColumn : ListColumn<ItemStack, Item>
{
    public int Width { get; }

    public WeightColumn(int width)
    {
        Width = width;
    }

    public ColoredString GetHeader()
    {
        return StringParsing.Parse(StringAlignment.Center("Weight", Width));
    }

    public ColoredString GetParentContent(ItemStack parent)
    {
        return StringParsing.Parse($"{StringAlignment.Center(parent.Weight + "kg", Width)}");
    }

    public ColoredString GetChildContent(Item child)
    {
        return StringParsing.Parse($"{StringAlignment.Center(child.Weight + "kg", Width)}");
    }
}