using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class ArmorItemDetailsWriter : ElementDetailsWriter<Item>
{
    public void Write(Item element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        if (element is not Armor armor)
            return;

        ListDetailsWriterUtils.CreateDefaultLabel("[Armor]", new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);
        row++;
        ListDetailsWriterUtils.CreateDefaultLabel($"Armor Value: {armor.ArmorValue}", new Point(1, row++), Color.AnsiWhite, controls);
        row++;
    }
}