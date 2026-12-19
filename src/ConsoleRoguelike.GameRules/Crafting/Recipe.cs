using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Crafting;

/// <summary>
/// What is needed to craft something and what is made. Recipes have no state and a parameterless constructor, so they are found by
/// scanning, travel as value objects like abilities, and two of the same type are the same recipe.
/// </summary>
public interface Recipe
{
    public RecipeCategory Category { get; }
    public bool IsKnownFromStart { get; }
    public bool CanLearnFromItem => true;

    /// <summary>
    /// The base skills that unlock it, all of them. Without any, skills don't unlock it.
    /// </summary>
    public IReadOnlyList<SkillRequirement> UnlockedBy { get; }
    public IReadOnlyList<CraftingRequirement> Requirements { get; }
    public Dictionary<CharacterResource, int> Costs { get; }
    public CharacterSkill? QualitySkill { get; }
    public CharacterAttribute QualityAttribute { get; }

    /// <summary>
    /// What it makes, to show it before it can be created.
    /// </summary>
    public Type ProductType { get; }
    public List<Item> CreateProducts(Humanoid crafter, IReadOnlyList<Item> ingredients);
}
