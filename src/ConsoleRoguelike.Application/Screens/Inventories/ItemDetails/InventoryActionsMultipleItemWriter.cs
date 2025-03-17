using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class InventoryActionsMultipleItemWriter : MultipleItemDetailsWriter
{
    public void Write(List<ItemStack> itemStacks, ref int row, ControlHost controls)
    {
        int currentRow = 0;
        List<Label> actionLabels = new List<Label>();
        actionLabels.Add(ItemDetailsWriterUtils.CreateDefaultLabel("[Q] Drop All", new Point(1, currentRow++), Color.AnsiYellowBright, null));

        Panel panel = ItemDetailsWriterUtils.CreatePanel(actionLabels.Count(), new Point(0, row), controls);

        foreach (Label actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }
}