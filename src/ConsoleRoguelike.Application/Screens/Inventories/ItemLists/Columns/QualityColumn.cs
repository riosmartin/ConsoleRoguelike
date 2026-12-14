using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class QualityColumn : ListColumn<ItemStack, Item>
{
    public int Width { get; }

    public QualityColumn(int width)
    {
        Width = width;
    }

    public ColoredString GetHeader()
    {
        return StringParsing.Parse(StringAlignment.Center(GameTexts.Instance.Get("ui-column-quality"), Width));
    }

    public ColoredString GetParentContent(ItemStack parent)
    {
        if (parent.AverageQuality == 0)
        {
            return StringParsing.Parse($"{StringAlignment.Center(GameTexts.Instance.Get("ui-not-applicable"), Width)}");
        }


        string qualityValue = $"{(parent.AverageQuality < 10 ? $" {StringAlignment.Center(parent.AverageQuality.ToString(), Width - 1)}" : StringAlignment.Center(parent.AverageQuality.ToString(), Width))}";
        return StringParsing.Parse($"[c:r f:{ItemPresentationUtils.ColorFromQuality(parent.AverageQuality).GetColorString()}]{qualityValue}[c:u]");
    }

    public ColoredString GetChildContent(Item child)
    {
        if (child.Condition.MaxValue == 0)
        {
            return StringParsing.Parse($"{StringAlignment.Center(GameTexts.Instance.Get("ui-not-applicable"), Width)}");
        }

        string qualityValue = $"{(child.Quality.CurrentValue < 10 ? $" {StringAlignment.Center(child.Quality.CurrentValue.ToString(), Width - 1)}" : StringAlignment.Center(child.Quality.CurrentValue.ToString(), Width))}";
        return StringParsing.Parse($"[c:r f:{ItemPresentationUtils.ColorFromQuality(child.Quality.CurrentValue).GetColorString()}]{qualityValue}[c:u]");
    }
}