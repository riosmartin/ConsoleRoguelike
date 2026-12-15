using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Banking;

/// <summary>
/// The key that moves the selection, which is the same for an item, a stack and several of them.
/// </summary>
public class StashActionsWriter : ElementDetailsWriter<Item>, ElementDetailsWriter<ItemStack>, MultiSelectionDetailsWriter<ItemStack, Item>
{
    private readonly string _text;

    public StashActionsWriter(string text)
    {
        _text = text ?? throw new ArgumentNullException(nameof(text));
    }

    public void Write(Item element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        WriteAction(ref row, controls);
    }

    public void Write(ItemStack element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        WriteAction(ref row, controls);
    }

    public void Write(List<ItemStack> parents, List<Item> children, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        WriteAction(ref row, controls);
    }

    private void WriteAction(ref int row, ControlHost controls)
    {
        Panel panel = ListDetailsWriterUtils.CreatePanel(1, new Point(0, row), controls);
        panel.Add(ListDetailsWriterUtils.CreateDefaultLabel(_text, new Point(1, 0), ColorExtensions.DetailsActionColor, null));

        row++;
    }
}
