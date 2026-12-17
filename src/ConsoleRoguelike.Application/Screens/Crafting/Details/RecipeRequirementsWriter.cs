using ConsoleRoguelike.Application.Presentation.Identities.Crafting;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Crafting.Details;

/// <summary>
/// Each requirement with what the hero has and what would be used, and then what crafting costs.
/// </summary>
public class RecipeRequirementsWriter : ElementDetailsWriter<RecipeEntry>
{
    private const char MetMark = (char)251;
    private const char MissingMark = 'x';
    private const int MaxUsedItemsRows = 2;
    private const int Indentation = 4;

    public void Write(RecipeEntry element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-crafting-requires"), new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);

        foreach (IngredientPlan ingredient in element.Plan.Ingredients)
        {
            WriteIngredient(ingredient, ref row, controls);
        }

        foreach (SourcePlan source in element.Plan.Sources)
        {
            WriteSource(source, ref row, controls);
        }

        row++;
        ColoredString costMessage = ListDetailsWriterUtils.CreateResourceCostString(element.Plan.Costs, true);
        ListDetailsWriterUtils.CreateDefaultColoredLabel(costMessage, new Point(1, row++), HorizontalAlignment.Center, controls);
        row++;
    }

    private static void WriteIngredient(IngredientPlan ingredient, ref int row, ControlHost controls)
    {
        string name = CraftingPresentationUtils.GetIngredientName(ingredient.Requirement);
        string requirement = StringParsing.SetColor(GetColor(ingredient.IsMet), $"{GetMark(ingredient.IsMet)} {name}");
        string amount = StringParsing.SetColor(GetColor(ingredient.IsMet), $"{ingredient.Available} / {ingredient.Requirement.Amount}");
        WriteLine(requirement, amount, ref row, controls);

        if (!ingredient.IsMet)
            return;

        string usedItems = string.Join(", ", ingredient.Items.GroupBy(x => x.GetType()).Select(GetUsedItemsName));
        List<ColoredString> usedRows = StringParsing.Parse(StringParsing.SetColor(Color.Gray, GameTexts.Instance.Get("ui-crafting-uses", ("items", usedItems))))
                                                    .SplitElegantly(ListDetailsWriterUtils.DefaultLabelWidth - Indentation - 1);
        foreach (ColoredString usedRow in usedRows.Take(MaxUsedItemsRows))
        {
            ListDetailsWriterUtils.CreateDefaultColoredLabel(new ColoredString(new string(' ', Indentation)) + usedRow, new Point(1, row++), HorizontalAlignment.Left, controls);
        }
    }

    private static string GetUsedItemsName(IGrouping<Type, Item> items)
    {
        int count = items.Count();
        string name = GameIdentities.Instance.ItemIdentityProvider.Get(items.Key).GetName(count);

        return count == 1 ? name : GameTexts.Instance.Get("ui-item-stack", ("count", count), ("item", name));
    }

    private static void WriteSource(SourcePlan source, ref int row, ControlHost controls)
    {
        CraftingSourceIdentity identity = GameIdentities.Instance.CraftingSourceIdentityProvider.Get(source.Requirement.Source);
        Color color = GetColor(source.IsMet);
        string requirement = StringParsing.SetColor(color, $"{GetMark(source.IsMet)} ") + identity.GetColoredSymbolString() + StringParsing.SetColor(color, $" {identity.Name}");

        if (source.IsMet)
        {
            WriteLine(requirement, GetProviderText(source.Match), ref row, controls);
            return;
        }

        //Without what can be carried, only what is around gives it.
        string providers = source.Requirement.AllowsCarried
            ? GameTexts.Instance.Get("ui-crafting-needs", ("providers", identity.Providers))
            : GameTexts.Instance.Get("ui-crafting-needs-nearby");
        WriteLine(requirement, StringParsing.SetColor(Color.Gray, providers), ref row, controls);
    }

    private static string GetProviderText(CraftingSourceMatch match)
    {
        if (match.Tile is Tile tile)
            return GameTexts.Instance.Get("ui-crafting-nearby", ("provider", GameIdentities.Instance.TileIdentityProvider.Get(tile).Name));

        switch (match.Provider)
        {
            case Item item:
                string itemName = GameIdentities.Instance.ItemIdentityProvider.Get(item).Name;
                string use = GameIdentities.Instance.ItemIdentityProvider.Get(item).CraftingUse;
                return use is null ? itemName : GameTexts.Instance.Get("ui-crafting-spent", ("provider", itemName), ("use", use));
            case Ability ability:
                string abilityName = GameIdentities.Instance.AbilityIdentityProvider.Get(ability).Name;
                return GameTexts.Instance.Get("ui-crafting-spent", ("provider", abilityName), ("use", GetCosts(match.Provider.CraftingCosts)));
            case TileInhabitant inhabitant:
                return GameTexts.Instance.Get("ui-crafting-nearby", ("provider", GameIdentities.Instance.TileInhabitantIdentityProvider.Get(inhabitant).Name));
            default:
                throw new ArgumentException($"The provider {match.Provider.GetType().Name} can't be shown");
        }
    }

    private static string GetCosts(Dictionary<CharacterResource, int> costs)
    {
        return string.Join(", ", costs.Select(x => $"{x.Value}{GameIdentities.Instance.CharacterResourceIdentityProvider.Get(x.Key).GetColoredSymbolString()}"));
    }

    //The value at the right, on the next row if both don't fit in one.
    private static void WriteLine(string leftText, string rightText, ref int row, ControlHost controls)
    {
        int width = ListDetailsWriterUtils.DefaultLabelWidth - 1;
        ColoredString left = StringParsing.Parse(leftText).Fit(width);
        ColoredString right = StringParsing.Parse(rightText).Fit(width);

        if (left.Length + 1 + right.Length <= width)
        {
            ColoredString line = left + new ColoredString(new string(' ', width - left.Length - right.Length)) + right;
            ListDetailsWriterUtils.CreateDefaultColoredLabel(line, new Point(1, row++), HorizontalAlignment.Left, controls);
            return;
        }

        ListDetailsWriterUtils.CreateDefaultColoredLabel(left, new Point(1, row++), HorizontalAlignment.Left, controls);
        ListDetailsWriterUtils.CreateDefaultColoredLabel(new ColoredString(new string(' ', width - right.Length)) + right, new Point(1, row++), HorizontalAlignment.Left, controls);
    }

    private static char GetMark(bool isMet)
    {
        return isMet ? MetMark : MissingMark;
    }

    private static Color GetColor(bool isMet)
    {
        return isMet ? Color.AnsiGreenBright : Color.AnsiRedBright;
    }
}
