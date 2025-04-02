using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class QualityColumn : ListColumn<ItemStack, Item>
{
    private readonly IParser _parser;
    public int Width { get; }

    public QualityColumn(int width)
    {
        Width = width;
        _parser = new Default();
    }

    public ColoredString GetHeader()
    {
        return _parser.Parse(StringAlignment.Center("Quality", Width));
    }

    public ColoredString GetParentContent(ItemStack parent)
    {
        if (parent.AverageQuality == 0)
        {
            return _parser.Parse($"{StringAlignment.Center("N/A", Width)}");
        }


        string qualityValue = $"{(parent.AverageQuality < 10 ? $" {StringAlignment.Center(parent.AverageQuality.ToString(), Width - 1)}" : StringAlignment.Center(parent.AverageQuality.ToString(), Width))}";
        return _parser.Parse($"[c:r f:{ItemPresentationUtils.ColorFromQuality(parent.AverageQuality).GetColorString()}]{qualityValue}[c:u]");
    }

    public ColoredString GetChildContent(Item child)
    {
        if (child.Condition.MaxValue == 0)
        {
            return _parser.Parse($"{StringAlignment.Center("N/A", Width)}");
        }

        string qualityValue = $"{(child.Quality < 10 ? $" {StringAlignment.Center(child.Quality.ToString(), Width - 1)}" : StringAlignment.Center(child.Quality.ToString(), Width))}";
        return _parser.Parse($"[c:r f:{ItemPresentationUtils.ColorFromQuality(child.Quality).GetColorString()}]{qualityValue}[c:u]");
    }
}