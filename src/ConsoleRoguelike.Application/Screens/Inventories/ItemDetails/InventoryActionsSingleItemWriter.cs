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
        actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-drop"), new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));
        
        if (element is UsableOnSelfItem )
            actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-use-on-self"), new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));
        else if (element is UsableOnTileItem)
            actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-use-on-tile"), new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));
        else if (element is UsableOnItemItem)
            actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-use-on-item"), new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));

        if (element is Equipment equipment)
        {
            foreach (string text in GetEquipTexts(equipment))
            {
                actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel(text, new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));
            }
        }

        Panel panel = ListDetailsWriterUtils.CreatePanel(actionLabels.Count, new Point(0, row), controls);

        foreach (ControlBase actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }

    private List<string> GetEquipTexts(Equipment equipment)
    {
        BodyPart? equipped = _owner.LocateEquipment(equipment);
        if (equipment.BodyParts.Length == 1)
        {
            if (equipped is not null)
                return new List<string> { GameTexts.Instance.Get("ui-unequip") };

            return new List<string> { equipment.IsTwoHanded ? GameTexts.Instance.Get("ui-equip-two-handed") : GameTexts.Instance.Get("ui-equip") };
        }

        BodyPart first = equipment.BodyParts[0];
        BodyPart second = equipment.BodyParts[1];
        (string, object) firstName = ("bodyPart", GameIdentities.Instance.BodyPartIdentityProvider.Get(first).Name);
        (string, object) secondName = ("bodyPart", GameIdentities.Instance.BodyPartIdentityProvider.Get(second).Name);

        if (equipped == first)
            return new List<string> { GameTexts.Instance.Get("ui-unequip"), GameTexts.Instance.Get("ui-move-to-second", secondName) };
        if (equipped == second)
            return new List<string> { GameTexts.Instance.Get("ui-move-to", firstName), GameTexts.Instance.Get("ui-unequip-second") };

        return new List<string> { GameTexts.Instance.Get("ui-equip-in", firstName), GameTexts.Instance.Get("ui-equip-in-second", secondName) };
    }
}