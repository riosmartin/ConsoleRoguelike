using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Crafting;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Crafting.Details;

/// <summary>
/// The keys that change what the screen shows, under whatever is selected.
/// </summary>
public class CraftingOptionsWriter : ElementDetailsWriter<RecipeEntry>, ElementDetailsWriter<RecipeCategoryWithRecipes>
{
    private readonly CraftingOptions _options;

    public CraftingOptionsWriter(CraftingOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public void Write(RecipeEntry element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        Write(ref row, controls);
    }

    public void Write(RecipeCategoryWithRecipes element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        Write(ref row, controls);
    }

    public void Write(ref int row, ControlHost controls)
    {
        string preferenceText = _options.Preference is CraftingPreference.Cheapest
            ? GameTexts.Instance.Get("ui-crafting-cheapest")
            : GameTexts.Instance.Get("ui-crafting-most-valuable");
        string unknownText = _options.ShowsUnknown ? GameTexts.Instance.Get("ui-crafting-hide-unknown") : GameTexts.Instance.Get("ui-crafting-show-unknown");
        string craftableText = _options.ShowsOnlyCraftable ? GameTexts.Instance.Get("ui-crafting-only-craftable-on") : GameTexts.Instance.Get("ui-crafting-only-craftable-off");

        ListDetailsWriterUtils.CreateDefaultLabel(preferenceText, new Point(1, row++), ColorExtensions.DetailsActionColor, controls);
        ListDetailsWriterUtils.CreateDefaultLabel(unknownText, new Point(1, row++), ColorExtensions.DetailsActionColor, controls);
        ListDetailsWriterUtils.CreateDefaultLabel(craftableText, new Point(1, row++), ColorExtensions.DetailsActionColor, controls);
    }
}
