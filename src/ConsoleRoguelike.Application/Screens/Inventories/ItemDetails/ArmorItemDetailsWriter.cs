using ConsoleRoguelike.Application.Presentation.Identities.Combat;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class ArmorItemDetailsWriter : ElementDetailsWriter<Item>
{

    public void Write(Item element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        if (element is not Armor armor)
            return;

        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-defense"), new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);

        if (armor is Shield shield)
        {
            ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-shield-block", ("chance", GameTexts.Instance.FormatDecimal(Math.Clamp(shield.BlockChance, 0, 60), "0.##")), ("absorption", GameTexts.Instance.FormatDecimal(Math.Clamp(shield.Absorption, 0, 100), "0.##"))), new Point(1, row++), Color.AnsiWhite, controls);
            if (shield.RangedBlockBonus != 0)
                ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-shield-ranged", ("value", GameTexts.Instance.FormatDecimal(shield.RangedBlockBonus, "+0.##;-0.##;0"))), new Point(1, row++), Color.AnsiWhite, controls);
        }
        row++;

        foreach (Resistance resistance in Enum.GetValues(typeof(Resistance)))
        {
            int resistanceValue = armor.GetResistance(resistance);
            if (resistanceValue != 0)
            {
                ResistanceIdentity resistanceIdentity = GameIdentities.Instance.ResistanceIdentityProvider.Get(resistance);
                ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-resistance", ("resistance", resistanceIdentity.FullName), ("value", resistanceValue)), new Point(1, row++), Color.AnsiWhite, controls);
            }
        }

        row++;
    }
}