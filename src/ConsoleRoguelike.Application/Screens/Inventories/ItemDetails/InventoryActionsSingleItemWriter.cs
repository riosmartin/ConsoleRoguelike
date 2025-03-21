using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class InventoryActionsSingleItemWriter : ElementDetailsWriter<Item>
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
        actionLabels.Add(ItemDetailsWriterUtils.CreateDefaultLabel("[Q] Drop", new Point(1, currentRow++), ColorExtensions.ItemDetailsActionColor, null));
        
        if (item is Equipment equipment)
        {

            BodyPart? equippedBodyPart = _owner.LocateEquipment(equipment);
            if (equippedBodyPart is null)
                actionLabels.Add(ItemDetailsWriterUtils.CreateDefaultLabel("[E] Equip", new Point(1, currentRow++), ColorExtensions.ItemDetailsActionColor, null));
            else
                actionLabels.Add(ItemDetailsWriterUtils.CreateDefaultLabel("[E] Unequip", new Point(1, currentRow++), ColorExtensions.ItemDetailsActionColor, null));
        }

        Panel panel = ItemDetailsWriterUtils.CreatePanel(actionLabels.Count(), new Point(0, row), controls);

        foreach (Label actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }
}