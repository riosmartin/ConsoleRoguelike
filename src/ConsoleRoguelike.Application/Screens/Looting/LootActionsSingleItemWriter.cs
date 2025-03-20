using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Looting;

public class LootActionsSingleItemWriter : SingleItemDetailsWriter
{
    public void Write(Item item, ref int row, ControlHost controls)
    {
        int currentRow = 0;
        List<Label> actionLabels = new List<Label>();
        actionLabels.Add(ItemDetailsWriterUtils.CreateDefaultLabel("[G] Pick Up", new Point(1, currentRow++), ColorExtensions.ItemDetailsActionColor, null));

        Panel panel = ItemDetailsWriterUtils.CreatePanel(actionLabels.Count(), new Point(0, row), controls);

        foreach (Label actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }
}