using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Crafting;

public static class CraftingCostExtensions
{
    public static void AddCosts(this Dictionary<CharacterResource, int> costs, Dictionary<CharacterResource, int> addedCosts)
    {
        foreach (KeyValuePair<CharacterResource, int> cost in addedCosts)
        {
            costs[cost.Key] = costs.GetValueOrDefault(cost.Key) + cost.Value;
        }
    }
}
