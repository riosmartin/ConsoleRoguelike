using ConsoleRoguelike.Application.Presentation.Identities.Crafting;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Crafting.Details;

public class RecipeDetailsWriter : ElementDetailsWriter<RecipeEntry>
{
    public void Write(RecipeEntry element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        RecipeIdentity recipeIdentity = GameIdentities.Instance.RecipeIdentityProvider.Get(element.Recipe);
        RecipeCategoryIdentity categoryIdentity = GameIdentities.Instance.RecipeCategoryIdentityProvider.Get(element.Recipe.Category);

        ListDetailsWriterUtils.CreateDefaultLabel($"{categoryIdentity.Symbol} {recipeIdentity.Name} {categoryIdentity.Symbol}", new Point(1, row++), categoryIdentity.Color, controls);
        row++;

        foreach (string descriptionRow in StringSplit.SplitElegantly(recipeIdentity.Description, 40))
        {
            ListDetailsWriterUtils.CreateDefaultLabel(descriptionRow, new Point(1, row++), Color.AnsiWhite, controls);
        }
        row++;
    }
}
