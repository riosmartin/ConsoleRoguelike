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

    public void Write(Item element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        ItemCategoryIdentity categoryIdentity = GameIdentities.Instance.ItemCategoryIdentityProvider.Get(element.Category);
        ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(element);
        
        ListDetailsWriterUtils.CreateDefaultColoredLabel(_parser.Parse($"{categoryIdentity.GetSymbolString()} {itemIdentity.Name} {categoryIdentity.GetSymbolString()}"), new Point(1, row++), HorizontalAlignment.Center, controls);
        row++;

        List<string> descriptionRows = StringSplit.SplitElegantly(itemIdentity.Description, 40);
        foreach (string descriptionRow in descriptionRows)
        {
            ListDetailsWriterUtils.CreateDefaultLabel($"{descriptionRow}", new Point(1, row++), Color.AnsiWhite, controls);
        }
        row++;

        ListDetailsWriterUtils.CreateCompoundLabel($"Weight :", Color.AnsiWhite, $" {element.Weight}kg", Color.AnsiWhite, new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel($"Condition :", Color.AnsiWhite, $" {element.Condition.CurrentValue}/{element.Condition.MaxValue}", ItemPresentationUtils.ColorFromCondition(element.Condition.CurrentValue), new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel($"Quality :", Color.AnsiWhite, $" {element.Quality}", ItemPresentationUtils.ColorFromQuality(element.Quality), new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel($"Value :", Color.AnsiWhite, $" ${element.Value}", Color.AnsiYellowBright, new Point(1, row++), controls);
        row++;
    }
}