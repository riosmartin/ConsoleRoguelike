using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class DefaultItemStackWriter : ElementDetailsWriter<ItemStack>
{ 
    public void Write(ItemStack element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        int itemCount = element.Children.Count;
        float totalWeight = element.Weight;
        int totalValue = element.Value;
        int averageQuality = element.AverageQuality;
        int averageCondition = element.AverageCurrentCondition;
        int averageMaxCondition = element.AverageMaxCondition;

        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-items-selected", ("count", itemCount)), new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);
        row++;
        ListDetailsWriterUtils.CreateCompoundLabel(GameTexts.Instance.Get("ui-item-weight"), Color.AnsiWhite, $" {GameTexts.Instance.FormatDecimal(totalWeight, "0.##")}kg", Color.AnsiWhite, new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel(GameTexts.Instance.Get("ui-item-average-condition"), Color.AnsiWhite, $" {averageCondition}/{averageMaxCondition}", ItemPresentationUtils.ColorFromCondition(averageCondition), new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel(GameTexts.Instance.Get("ui-item-average-quality"), Color.AnsiWhite, $" {averageQuality}", ItemPresentationUtils.ColorFromQuality(averageQuality), new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel(GameTexts.Instance.Get("ui-item-value"), Color.AnsiWhite, $" ${totalValue}", Color.AnsiYellowBright, new Point(1, row++), controls);
        

        row++;
    }
}