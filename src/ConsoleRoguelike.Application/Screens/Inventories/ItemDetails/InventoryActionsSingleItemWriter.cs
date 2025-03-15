using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class InventoryActionsSingleItemWriter : SingleItemDetailsWriter
{
    private readonly Humanoid _owner;

    public InventoryActionsSingleItemWriter(Humanoid owner)
    {
        _owner = owner;
    }

    public void Write(Item item, ref int row, ControlHost controls)
    {
        int currentRow = 0;
        List<Label> actionLabels = new List<Label>();
        actionLabels.Add(ItemDetailsWriterUtils.CreateLabel("[Q] Drop", new Point(1, currentRow++), Color.AnsiYellowBright, null));
        
        if (item is Equipment equipment)
        {

            BodyPart? equippedBodyPart = _owner.LocateEquipment(equipment);
            if (equippedBodyPart is null)
                actionLabels.Add(ItemDetailsWriterUtils.CreateLabel("[E] Equip", new Point(1, currentRow++), Color.AnsiYellowBright, null));
            else
                actionLabels.Add(ItemDetailsWriterUtils.CreateLabel("[E] Unequip", new Point(1, currentRow++), Color.AnsiYellowBright, null));
        }

        Panel panel = ItemDetailsWriterUtils.CreatePanel(actionLabels.Count(), new Point(0, row), controls);

        foreach (Label actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }
}