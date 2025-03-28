using ConsoleRoguelike.Application.Presentation.Identities.Character.Resources;
using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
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
        actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel("[Q] Drop", new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));
        
        if (item is UsableOnSelfItem || item is UsableOnTileItem)
            actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel("[F] Use on self", new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));

        if (item is Equipment equipment)
        {

            BodyPart? equippedBodyPart = _owner.LocateEquipment(equipment);
            if (equippedBodyPart is null)
                actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel("[E] Equip", new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));
            else
                actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel("[E] Unequip", new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));
        }

        Panel panel = ListDetailsWriterUtils.CreatePanel(actionLabels.Count, new Point(0, row), controls);

        foreach (Label actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }
}