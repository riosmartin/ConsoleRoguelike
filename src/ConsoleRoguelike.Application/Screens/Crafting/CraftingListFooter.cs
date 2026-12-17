using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;

namespace ConsoleRoguelike.Application.Screens.Crafting;

public class CraftingListFooter : ListFooter<RecipeCategoryWithRecipes>
{
    private int _knownCount;
    private int _craftableCount;

    /// <summary>
    /// Of every recipe, whatever is filtered.
    /// </summary>
    public void SetCounts(int knownCount, int craftableCount)
    {
        _knownCount = knownCount;
        _craftableCount = craftableCount;
    }

    public void Draw(ScreenSurface contents, List<RecipeCategoryWithRecipes> data)
    {
        ColoredString footerText = StringParsing.Parse(GameTexts.Instance.Get("ui-crafting-footer", ("known", _knownCount), ("craftable", _craftableCount)));
        contents.Print(contents.Width / 2 - footerText.Length / 2, contents.Height - 1, footerText);
    }
}
