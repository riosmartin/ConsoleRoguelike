using ConsoleRoguelike.Application.Presentation.Identities.Crafting;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;

namespace ConsoleRoguelike.Application.Screens.Crafting;

public class RecipeNameColumn : ListColumn<RecipeCategoryWithRecipes, RecipeEntry>
{
    //Glyphs, so the state of a recipe doesn't depend only on its color.
    private const char CraftableMark = (char)251;
    private const char NotCraftableMark = 'x';
    private const char UnknownMark = '?';
    private const int CountWidth = 8;

    public int Width { get; }

    public RecipeNameColumn(int width)
    {
        Width = width;
    }

    public ColoredString GetHeader()
    {
        return StringParsing.Parse(StringAlignment.Center(GameTexts.Instance.Get("ui-column-recipes"), Width));
    }

    public ColoredString GetParentContent(RecipeCategoryWithRecipes parent)
    {
        RecipeCategoryIdentity identity = GameIdentities.Instance.RecipeCategoryIdentityProvider.Get(parent.Category);
        string name = StringAlignment.Left(identity.Name, Width - CountWidth - 3);
        string count = StringAlignment.Right($"{parent.KnownCount}/{parent.TotalCount} ", CountWidth);

        return StringParsing.Parse($" {identity.GetColoredSymbolString()} {name}{count}");
    }

    //The row of a recipe starts two cells later, so its cell has two less.
    public ColoredString GetChildContent(RecipeEntry child)
    {
        char mark = !child.IsKnown ? UnknownMark : child.CanCraft ? CraftableMark : NotCraftableMark;
        //AnsiBlackBright, as DarkGray is lighter than Gray.
        Color color = !child.IsKnown ? Color.AnsiBlackBright : child.CanCraft ? Color.White : Color.Gray;
        string newMark = child.IsNew ? $"{GameTexts.Instance.Get("ui-crafting-new")} " : "";
        string name = StringAlignment.Left($" {mark} {GameIdentities.Instance.RecipeIdentityProvider.Get(child.Recipe).Name}", Width - 2 - newMark.Length);

        return StringParsing.Parse(StringParsing.SetColor(color, name) + StringParsing.SetColor(Color.AnsiYellowBright, newMark));
    }
}
