using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Application.Screens.Crafting;

/// <summary>
/// A recipe in the list of the crafting screen, as it is for the hero now.
/// </summary>
public class RecipeEntry
{
    public Recipe Recipe { get; }
    public CraftingPlan Plan { get; }
    public bool IsKnown { get; }
    public bool IsNew { get; set; }
    public bool CanCraft => IsKnown && Plan.CanCraft;

    public RecipeEntry(Recipe recipe, CraftingPlan plan, bool isKnown, bool isNew)
    {
        Recipe = recipe ?? throw new ArgumentNullException(nameof(recipe));
        Plan = plan ?? throw new ArgumentNullException(nameof(plan));
        IsKnown = isKnown;
        IsNew = isNew;
    }
}
