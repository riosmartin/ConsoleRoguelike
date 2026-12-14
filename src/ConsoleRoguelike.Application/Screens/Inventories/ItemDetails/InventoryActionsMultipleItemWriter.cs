using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class InventoryActionsMultipleItemWriter : MultiSelectionDetailsWriter<ItemStack, Item>
{
    public void Write(List<ItemStack> parents, List<Item> children, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        int currentRow = 0;

        List<ControlBase> actionLabels = new List<ControlBase>();
        actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-drop-all"), new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));

        Panel panel = ListDetailsWriterUtils.CreatePanel(actionLabels.Count(), new Point(0, row), controls);

        foreach (ControlBase actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }
}