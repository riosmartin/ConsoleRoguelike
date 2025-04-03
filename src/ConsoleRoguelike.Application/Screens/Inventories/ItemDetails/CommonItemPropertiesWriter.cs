using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class CommonItemPropertiesWriter : ElementDetailsWriter<Item>
{
    public void Write(Item item, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        ListDetailsWriterUtils.CreateDefaultLabel(item.GetType().Name, new Point(1, row++), Color.AnsiWhiteBright, controls);
        row++;
        ListDetailsWriterUtils.CreateCompoundLabel($"Weight :", Color.AnsiWhite, $" {item.Weight}kg", Color.AnsiWhite, new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel($"Condition :", Color.AnsiWhite, $" {item.Condition.CurrentValue}/{item.Condition.MaxValue}", ItemPresentationUtils.ColorFromCondition(item.Condition.CurrentValue), new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel($"Quality :", Color.AnsiWhite, $" {item.Quality}", ItemPresentationUtils.ColorFromQuality(item.Quality), new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel($"Value :", Color.AnsiWhite, $" ${item.Value}", Color.AnsiYellowBright, new Point(1, row++), controls);
        row++;
    }
}