using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Application.Presentation.Identities.Character.Skills;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.StringParser;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class CommonItemPropertiesWriter : ElementDetailsWriter<Item>
{
    private readonly IParser _parser;

    public CommonItemPropertiesWriter()
    {
        _parser = new Default();
    }

    public void Write(Item item, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        ItemCategoryIdentity categoryIdentity = GameIdentities.Instance.ItemCategoryIdentityProvider.Get(item.Category);
        ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(item);
        
        ListDetailsWriterUtils.CreateDefaultLabel($"{categoryIdentity.Symbol} {itemIdentity.Name} {categoryIdentity.Symbol}", new Point(1, row++), Color.AnsiWhiteBright, controls);
        row++;

        List<string> descriptionRows = StringSplit.SplitElegantly(itemIdentity.Description, 40);
        foreach (string descriptionRow in descriptionRows)
        {
            ListDetailsWriterUtils.CreateDefaultLabel($"{descriptionRow}", new Point(1, row++), Color.AnsiWhite, controls);
        }
        row++;

        ListDetailsWriterUtils.CreateCompoundLabel($"Weight :", Color.AnsiWhite, $" {item.Weight}kg", Color.AnsiWhite, new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel($"Condition :", Color.AnsiWhite, $" {item.Condition.CurrentValue}/{item.Condition.MaxValue}", ItemPresentationUtils.ColorFromCondition(item.Condition.CurrentValue), new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel($"Quality :", Color.AnsiWhite, $" {item.Quality}", ItemPresentationUtils.ColorFromQuality(item.Quality), new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel($"Value :", Color.AnsiWhite, $" ${item.Value}", Color.AnsiYellowBright, new Point(1, row++), controls);
        row++;
    }
}