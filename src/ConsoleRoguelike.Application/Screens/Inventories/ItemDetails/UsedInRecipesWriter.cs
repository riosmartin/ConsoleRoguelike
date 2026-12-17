using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

/// <summary>
/// The known recipes that take the item as an ingredient or that it gives a source to, for an item and for a stack.
/// </summary>
public class UsedInRecipesWriter : ElementDetailsWriter<Item>, ElementDetailsWriter<ItemStack>
{
    private const int MaxRows = 3;
    private const int RowWidth = 44;

    public void Write(Item element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        if (context.World is null)
            return;

        List<string> recipeNames = context.World.Properties.CraftingRecipes.GetAllRecipes()
                                                           .Where(x => IsUsedIn(element, x) && context.Hero.KnowsRecipe(x))
                                                           .Select(x => GameIdentities.Instance.RecipeIdentityProvider.Get(x).Name)
                                                           .ToList();
        if (!recipeNames.Any())
            return;

        foreach (string textRow in GetRows(recipeNames))
        {
            ListDetailsWriterUtils.CreateDefaultLabel(textRow, new Point(1, row++), Color.AnsiWhite, controls);
        }
        row++;
    }

    //A stack has items of one type.
    public void Write(ItemStack element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        Write(element.Children.First(), context, ref row, controls, screenSurface);
    }

    private static bool IsUsedIn(Item item, Recipe recipe)
    {
        if (recipe.Requirements.OfType<IngredientRequirement>().Any(x => x.Accepts(item)))
            return true;

        return item is CraftingSourceProvider provider
               && recipe.Requirements.OfType<SourceRequirement>().Any(x => x.AllowsCarried && provider.Provides(x.Source));
    }

    //As many names as fit, and then how many more there are.
    private static List<string> GetRows(List<string> recipeNames)
    {
        List<string> rows = StringSplit.SplitElegantly(GameTexts.Instance.Get("ui-item-used-in", ("recipes", string.Join(", ", recipeNames))), RowWidth);
        for (int shown = recipeNames.Count - 1; shown > 0 && rows.Count > MaxRows; shown--)
        {
            string text = GameTexts.Instance.Get("ui-item-used-in-more", ("recipes", string.Join(", ", recipeNames.Take(shown))), ("count", recipeNames.Count - shown));
            rows = StringSplit.SplitElegantly(text, RowWidth);
        }

        return rows;
    }
}
