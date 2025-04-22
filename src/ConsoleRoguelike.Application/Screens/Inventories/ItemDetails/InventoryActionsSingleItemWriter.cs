using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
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

    public void Write(Item element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        int currentRow = 0;
        List<ControlBase> actionLabels = new List<ControlBase>();
        actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel("[G] Drop", new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));
        
        if (element is UsableOnSelfItem )
            actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel("[F] Use on self", new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));
        else if (element is UsableOnTileItem)
            actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel("[F] Use on tile", new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));
        else if (element is UsableOnItemItem)
            actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel("[F] Use on item", new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));

        if (element is Equipment equipment)
        {

            BodyPart? equippedBodyPart = _owner.LocateEquipment(equipment);
            if (equippedBodyPart is null)
                actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel("[E] Equip", new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));
            else
                actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel("[E] Unequip", new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));
        }

        Panel panel = ListDetailsWriterUtils.CreatePanel(actionLabels.Count, new Point(0, row), controls);

        foreach (ControlBase actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }
}