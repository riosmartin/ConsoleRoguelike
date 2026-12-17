namespace ConsoleRoguelike.GameRules.Crafting;

/// <summary>
/// A source, whoever gives it.
/// </summary>
public class SourceRequirement : CraftingRequirement
{
    public CraftingSource Source { get; }

    /// <summary>
    /// False when only what is around counts, as to fill a flask: not from another flask.
    /// </summary>
    public bool AllowsCarried { get; }

    public SourceRequirement(CraftingSource source, bool allowsCarried = true)
    {
        Source = source;
        AllowsCarried = allowsCarried;
    }
}
