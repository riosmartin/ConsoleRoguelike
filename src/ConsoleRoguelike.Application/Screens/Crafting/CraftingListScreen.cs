using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Application.Screens.Crafting;

/// <summary>
/// The recipes by category, all expanded at first. Filling it again keeps what was collapsed and selected, if it is still there.
/// </summary>
public class CraftingListScreen : ListScreen<RecipeCategoryWithRecipes, RecipeEntry>
{
    private const int NameColumnWidth = 96;

    private readonly HashSet<RecipeCategory> _collapsedCategories = new HashSet<RecipeCategory>();

    public bool IsEmpty => !_rows.Any();

    public CraftingListScreen(int width, int height, CraftingListFooter footer)
        : base(GameTexts.Instance.Get("ui-crafting-title"), width, height, CreateColumns(), new ListOptions(false), footer)
    {

    }

    private static List<ListColumn<RecipeCategoryWithRecipes, RecipeEntry>> CreateColumns()
    {
        return new List<ListColumn<RecipeCategoryWithRecipes, RecipeEntry>>()
        {
            new RecipeNameColumn(NameColumnWidth),
        };
    }

    public void SetRecipes(List<RecipeCategoryWithRecipes> categories, bool keepView = false)
    {
        Type selectedRecipe = null;
        RecipeCategory? selectedCategory = null;

        if (keepView)
        {
            UpdateCollapsedCategories();
            foreach (int index in GetSelectedRowIndexes())
            {
                if (_rows[index] is ChildRow<RecipeEntry> child)
                    selectedRecipe = child.GetElement().Recipe.GetType();
                else if (_rows[index] is ParentRow<RecipeCategoryWithRecipes, RecipeEntry> parent)
                    selectedCategory = parent.GetElement().Category;
            }
        }
        else
        {
            _collapsedCategories.Clear();
            foreach (RecipeCategoryWithRecipes category in categories.Where(x => x.Children.Count > 10))
                _collapsedCategories.Add(category.Category);
        }

        SetData(categories, x => !_collapsedCategories.Contains(x.Category), notifySelectionCleared: !keepView);

        //What left the list doesn't give its selection to another, so the next [F] can't craft something else.
        for (int index = 0; index < _rows.Count; index++)
        {
            bool wasSelected = _rows[index] switch
            {
                ChildRow<RecipeEntry> child => child.GetElement().Recipe.GetType() == selectedRecipe,
                ParentRow<RecipeCategoryWithRecipes, RecipeEntry> parent => parent.GetElement().Category == selectedCategory,
                _ => false,
            };
            if (wasSelected)
                SelectRow(index);
        }

        RefreshSelection();
    }

    //A category that isn't shown now stays as it was left.
    private void UpdateCollapsedCategories()
    {
        foreach (ParentRow<RecipeCategoryWithRecipes, RecipeEntry> parent in _rows.OfType<ParentRow<RecipeCategoryWithRecipes, RecipeEntry>>())
        {
            if (parent.IsExpanded)
                _collapsedCategories.Remove(parent.GetElement().Category);
            else
                _collapsedCategories.Add(parent.GetElement().Category);
        }
    }

    public void RedrawRecipes()
    {
        RedrawScreen();
    }
}
