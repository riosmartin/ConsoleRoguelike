using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Crafting;

/// <summary>
/// An ingredient of a plan: how many there are and the ones that would be used.
/// </summary>
public class IngredientPlan
{
    public IngredientRequirement Requirement { get; }
    public int Available { get; }
    public List<Item> Items { get; }
    public bool IsMet => Items.Count == Requirement.Amount;

    public IngredientPlan(IngredientRequirement requirement, int available, List<Item> items)
    {
        Requirement = requirement ?? throw new ArgumentNullException(nameof(requirement));
        Available = available;
        Items = items ?? throw new ArgumentNullException(nameof(items));
    }
}
