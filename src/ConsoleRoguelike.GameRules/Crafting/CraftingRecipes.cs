namespace ConsoleRoguelike.GameRules.Crafting;

/// <summary>
/// The registry of every recipe, by category and then from the least to the most skill to unlock it.
/// </summary>
public class CraftingRecipes
{
    private readonly List<Recipe> _recipes;

    public CraftingRecipes(IEnumerable<Recipe> recipes)
    {
        ArgumentNullException.ThrowIfNull(recipes);
        _recipes = recipes.OrderBy(x => x.Category)
                          .ThenBy(x => x.UnlockedBy.Sum(requirement => requirement.RequiredAmount))
                          .ThenBy(x => x.GetType().FullName, StringComparer.Ordinal)
                          .ToList();
    }

    public IEnumerable<Recipe> GetRecipesForSkill(Characters.Skills.CharacterSkill skill)
    {
        return _recipes.Where(x => x.UnlockedBy.Any(requirement => requirement.Skill == skill));
    }

    public IEnumerable<Recipe> GetAllRecipes()
    {
        return new List<Recipe>(_recipes);
    }
}
