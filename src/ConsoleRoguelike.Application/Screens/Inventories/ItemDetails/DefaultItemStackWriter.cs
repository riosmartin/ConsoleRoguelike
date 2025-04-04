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

        ListDetailsWriterUtils.CreateDefaultLabel($"{itemCount} Items selected", new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);
        row++;
        ListDetailsWriterUtils.CreateCompoundLabel($"Weight :", Color.AnsiWhite, $" {totalWeight}kg", Color.AnsiWhite, new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel($"Avg. Condition :", Color.AnsiWhite, $" {averageCondition}/{averageMaxCondition}", ItemPresentationUtils.ColorFromCondition(averageCondition), new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel($"Avg. Quality :", Color.AnsiWhite, $" {averageQuality}", ItemPresentationUtils.ColorFromQuality(averageQuality), new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel($"Value :", Color.AnsiWhite, $" ${totalValue}", Color.AnsiYellowBright, new Point(1, row++), controls);
        

        row++;
    }
}