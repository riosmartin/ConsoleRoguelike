using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Crafting;

/// <summary>
/// How a character would craft a recipe now (<see cref="CraftingPlanner"/>).
/// </summary>
public class CraftingPlan
{
    public Recipe Recipe { get; }
    public List<IngredientPlan> Ingredients { get; }
    public List<SourcePlan> Sources { get; }

    /// <summary>
    /// What it costs, with the providers that would be used.
    /// </summary>
    public Dictionary<CharacterResource, int> Costs { get; }
    public bool HasEnoughResources { get; }
    public List<Item> Items => Ingredients.SelectMany(x => x.Items).ToList();
    public bool HasIngredients => Ingredients.All(x => x.IsMet);
    public bool CanCraft => HasIngredients && HasEnoughResources && Sources.All(x => x.IsMet);

    public CraftingPlan(Recipe recipe,
                        List<IngredientPlan> ingredients,
                        List<SourcePlan> sources,
                        Dictionary<CharacterResource, int> costs,
                        bool hasEnoughResources)
    {
        Recipe = recipe ?? throw new ArgumentNullException(nameof(recipe));
        Ingredients = ingredients ?? throw new ArgumentNullException(nameof(ingredients));
        Sources = sources ?? throw new ArgumentNullException(nameof(sources));
        Costs = costs ?? throw new ArgumentNullException(nameof(costs));
        HasEnoughResources = hasEnoughResources;
    }
}
