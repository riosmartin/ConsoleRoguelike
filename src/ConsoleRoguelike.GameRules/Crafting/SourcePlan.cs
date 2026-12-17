namespace ConsoleRoguelike.GameRules.Crafting;

/// <summary>
/// A source of a plan and what would give it, null if nothing does.
/// </summary>
public class SourcePlan
{
    public SourceRequirement Requirement { get; }
    public CraftingSourceMatch Match { get; }
    public bool IsMet => Match is not null;

    public SourcePlan(SourceRequirement requirement, CraftingSourceMatch match)
    {
        Requirement = requirement ?? throw new ArgumentNullException(nameof(requirement));
        Match = match;
    }
}
