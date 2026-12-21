using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.Demo.Items.Recipes;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class CommonItemPropertiesWriter : ElementDetailsWriter<Item>
{
    public void Write(Item element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        ItemCategoryIdentity categoryIdentity = GameIdentities.Instance.ItemCategoryIdentityProvider.Get(element.Category);
        ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(element);

        string itemName = itemIdentity.GetFullName(element);

        //The longest names leave no room for the second symbol.
        ColoredString title = StringParsing.Parse($"{categoryIdentity.GetSymbolString()} {itemName} {categoryIdentity.GetSymbolString()}");
        if (title.Length > ListDetailsWriterUtils.DefaultLabelWidth)
            title = StringParsing.Parse($"{categoryIdentity.GetSymbolString()} {itemName}");
        foreach (ColoredString line in title.SplitElegantly(ListDetailsWriterUtils.DefaultLabelWidth))
            ListDetailsWriterUtils.CreateDefaultColoredLabel(line, new Point(1, row++), HorizontalAlignment.Center, controls);
        ListDetailsWriterUtils.CreateDefaultColoredLabel(StringParsing.Parse(StringParsing.SetColor(Color.AnsiWhite, $"[{categoryIdentity.Name}]")), new Point(1, row++), HorizontalAlignment.Center, controls);
        row++;

        List<string> descriptionRows = StringSplit.SplitElegantly(itemIdentity.Description, 40);
        foreach (string descriptionRow in descriptionRows)
        {
            ListDetailsWriterUtils.CreateDefaultLabel($"{descriptionRow}", new Point(1, row++), Color.AnsiWhite, controls);
        }
        row++;

        ListDetailsWriterUtils.CreateCompoundLabel(GameTexts.Instance.Get("ui-item-weight"), Color.AnsiWhite, $" {GameTexts.Instance.FormatDecimal(element.Weight, "0.##")}kg", Color.AnsiWhite, new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel(GameTexts.Instance.Get("ui-item-condition"), Color.AnsiWhite, $" {element.Condition.CurrentValue}/{element.Condition.MaxValue}", ItemPresentationUtils.ColorFromCondition(element.Condition.CurrentValue), new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel(GameTexts.Instance.Get("ui-item-quality"), Color.AnsiWhite, $" {element.Quality.CurrentValue}", ItemPresentationUtils.ColorFromQuality(element.Quality.CurrentValue), new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel(GameTexts.Instance.Get("ui-item-value"), Color.AnsiWhite, $" ${element.Value}", Color.AnsiYellowBright, new Point(1, row++), controls);

        if (element.CrafterName is not null)
            ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-crafted-by", ("crafter", element.CrafterName), ("gender", itemIdentity.Gender)), new Point(1, row++), Color.AnsiWhite, controls);

        if (element is BaseRecipeItem recipeItem && context.Hero.KnowsRecipe(recipeItem.Recipe))
            ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-recipe-known"), new Point(1, row++), Color.AnsiYellowBright, controls);

        row++;
    }
}