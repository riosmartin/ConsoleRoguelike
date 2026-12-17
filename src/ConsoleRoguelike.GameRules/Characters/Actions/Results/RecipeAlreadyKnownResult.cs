using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.GameRules.Characters.Actions.Results;

public record RecipeAlreadyKnownResult : ActionResult
{
    public Recipe Recipe { get; }

    public RecipeAlreadyKnownResult(Recipe recipe)
    {
        Recipe = recipe ?? throw new ArgumentNullException(nameof(recipe));
    }
}
