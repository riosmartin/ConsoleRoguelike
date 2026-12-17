using ConsoleRoguelike.Application.Shared;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Application.Screens.Crafting;

/// <summary>
/// A category with the recipes shown in it, and how many it has in all, whatever is filtered.
/// </summary>
public class RecipeCategoryWithRecipes : Parent<RecipeEntry>
{
    public RecipeCategory Category { get; }
    public List<RecipeEntry> Children { get; private set; }
    public int TotalCount { get; }
    public int KnownCount { get; }
    public int CraftableCount { get; }

    public RecipeCategoryWithRecipes(RecipeCategory category, List<RecipeEntry> allRecipes, List<RecipeEntry> shownRecipes)
    {
        ArgumentNullException.ThrowIfNull(allRecipes);
        Category = category;
        Children = shownRecipes ?? throw new ArgumentNullException(nameof(shownRecipes));
        TotalCount = allRecipes.Count;
        KnownCount = allRecipes.Count(x => x.IsKnown);
        CraftableCount = allRecipes.Count(x => x.CanCraft);
    }
}
