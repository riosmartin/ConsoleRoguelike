using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.GameRules.Characters.Actions.Results;

public record CraftingSourceNotFoundResult : ActionResult
{
    public CraftingSource Source { get; }

    public CraftingSourceNotFoundResult(CraftingSource source)
    {
        Source = source;
    }
}
