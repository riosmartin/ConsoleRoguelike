using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class DefaultMultipleItemWriter : MultiSelectionDetailsWriter<ItemStack, Item>
{
    public void Write(List<ItemStack> parents, List<Item> children, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        List<Item> items = ItemSelectionUtils.GetItemsFromSelection(parents, children);

        int itemCount = items.Count;
        float totalWeight = items.Sum(x => x.Weight);
        int averageQuality = (int)items.Average(x => x.Quality.CurrentValue);
        int averageCondition = (int)items.Average(x => x.Condition.CurrentValue);
        int averageMaxCondition = (int)items.Average(x => x.Condition.MaxValue);
        int totalValue = items.Sum(x => x.Value);

        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-items-selected", ("count", itemCount)), new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);
        row++;
        ListDetailsWriterUtils.CreateCompoundLabel(GameTexts.Instance.Get("ui-item-weight"), Color.AnsiWhite, $" {GameTexts.Instance.FormatDecimal(totalWeight, "0.##")}kg", Color.AnsiWhite, new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel(GameTexts.Instance.Get("ui-item-average-condition"), Color.AnsiWhite, $" {averageCondition}/{averageMaxCondition}", ItemPresentationUtils.ColorFromCondition(averageCondition), new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel(GameTexts.Instance.Get("ui-item-average-quality"), Color.AnsiWhite, $" {averageQuality}", ItemPresentationUtils.ColorFromQuality(averageQuality), new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel(GameTexts.Instance.Get("ui-item-value"), Color.AnsiWhite, $" ${totalValue}", Color.AnsiYellowBright, new Point(1, row++), controls);

        row++;
    }
}