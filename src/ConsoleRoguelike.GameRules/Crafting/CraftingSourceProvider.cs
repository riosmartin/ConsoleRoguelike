using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Crafting;

/// <summary>
/// An item, inhabitant or ability that gives sources to craft.
/// </summary>
public interface CraftingSourceProvider
{
    public bool Provides(CraftingSource source);

    /// <summary>
    /// Whether using it wears or empties it. Those are used after the ones that aren't.
    /// </summary>
    public bool IsSpentByUse { get; }

    /// <summary>
    /// What using it costs to the crafter, besides what the recipe costs.
    /// </summary>
    public Dictionary<CharacterResource, int> CraftingCosts { get; }
    public void OnUsedForCrafting(Humanoid user, World world, EventBag eventBag);
}
