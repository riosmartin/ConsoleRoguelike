using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemTarget.Abilities.ItemDetails;

public class InventoryAbilityTargetItemWriter : ElementDetailsWriter<Item>
{
    public void Write(Item element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        int currentRow = 0;
        List<ControlBase> actionLabels = new List<ControlBase>();
        actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-cast-on-item"), new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));

        Panel panel = ListDetailsWriterUtils.CreatePanel(actionLabels.Count, new Point(0, row), controls);

        foreach (ControlBase actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }
}