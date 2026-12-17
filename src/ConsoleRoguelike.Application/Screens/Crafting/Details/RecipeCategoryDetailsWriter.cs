using ConsoleRoguelike.Application.Presentation.Identities.Crafting;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Crafting.Details;

public class RecipeCategoryDetailsWriter : ElementDetailsWriter<RecipeCategoryWithRecipes>
{
    public void Write(RecipeCategoryWithRecipes element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        RecipeCategoryIdentity identity = GameIdentities.Instance.RecipeCategoryIdentityProvider.Get(element.Category);
        ListDetailsWriterUtils.CreateDefaultLabel($"{identity.Symbol} {identity.Name} {identity.Symbol}", new Point(1, row++), identity.Color, controls);
        row++;

        foreach (string descriptionRow in StringSplit.SplitElegantly(identity.Description, 40))
        {
            ListDetailsWriterUtils.CreateDefaultLabel(descriptionRow, new Point(1, row++), Color.AnsiWhite, controls);
        }
        row++;

        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-crafting-category-known", ("known", element.KnownCount), ("total", element.TotalCount)), new Point(1, row++), Color.AnsiWhite, controls);
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-crafting-category-craftable", ("craftable", element.CraftableCount)), new Point(1, row++), Color.AnsiWhite, controls);
        row++;
    }
}
