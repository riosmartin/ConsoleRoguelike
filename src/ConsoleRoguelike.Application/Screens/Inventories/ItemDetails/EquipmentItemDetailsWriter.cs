using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class EquipmentItemDetailsWriter : ElementDetailsWriter<Item>
{

    public void Write(Item element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        if (element is not Equipment equipment)
            return;

        string equippableBodyParts = string.Join(", ", equipment.BodyParts.Select(x => GameIdentities.Instance.BodyPartIdentityProvider.Get(x).Name));
        string equippableText = equipment.IsTwoHanded ? GameTexts.Instance.Get("ui-item-two-handed") : GameTexts.Instance.Get("ui-item-equippable", ("bodyParts", equippableBodyParts));

        ListDetailsWriterUtils.CreateDefaultLabel(equippableText, new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);
        

        if (equipment.CharacterMutators.Count > 0)
        {
            row++;
            Panel panel = ListDetailsWriterUtils.CreatePanel(equipment.CharacterMutators.Count, new Point(1, row++), controls);
            
            for (int i = 0; i < equipment.CharacterMutators.Count; i++)
            {
                Color textColor = equipment.CharacterMutators[i].GetTextColor();
                panel.Add(ListDetailsWriterUtils.CreateDefaultLabel(equipment.CharacterMutators[i].GetString(), new Point(0, i), textColor, null));
                row++;
            }
        }

        row++;
    }
}