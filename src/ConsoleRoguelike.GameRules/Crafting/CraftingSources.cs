using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Crafting;

/// <summary>
/// The search for what gives the sources of a recipe. Nearby is the crafter's tile and the 8 around it.
/// </summary>
public static class CraftingSources
{
    /// <summary>
    /// Every source the recipe needs, with what would be used for it.
    /// </summary>
    /// <param name="ingredients">The items used up, which can't also be sources.</param>
    /// <param name="unpaidCosts">What has to be paid besides the providers: the recipe's costs, until the engine charges them.</param>
    public static List<SourcePlan> FindAll(Humanoid crafter,
                                           Recipe recipe,
                                           World world,
                                           IReadOnlyCollection<Item> ingredients,
                                           Dictionary<CharacterResource, int> unpaidCosts)
    {
        Dictionary<CharacterResource, int> costs = new Dictionary<CharacterResource, int>(unpaidCosts);
        List<SourcePlan> sources = new List<SourcePlan>();

        foreach (SourceRequirement requirement in recipe.Requirements.OfType<SourceRequirement>())
        {
            CraftingSourceMatch match = Find(crafter, requirement, world, ingredients, costs);
            if (match?.Provider is not null)
                costs.AddCosts(match.Provider.CraftingCosts);

            sources.Add(new SourcePlan(requirement, match));
        }

        return sources;
    }

    //A tile, something on the map, a carried item that isn't spent, one that is, and last an ability, as mana is for fighting.
    private static CraftingSourceMatch Find(Humanoid crafter,
                                            SourceRequirement requirement,
                                            World world,
                                            IReadOnlyCollection<Item> ingredients,
                                            Dictionary<CharacterResource, int> costs)
    {
        TileMap map = world.CurrentMap;
        if (!map.InhabitantExists(crafter))
            return null;

        CraftingSource source = requirement.Source;
        List<Point> nearbyPositions = GetNearbyPositions(map, map.GetInhabitantPosition(crafter));

        foreach (Point position in nearbyPositions)
        {
            Tile tile = map.GetTile(position);
            if (tile.Provides(source))
                return new CraftingSourceMatch(tile);
        }

        foreach (Point position in nearbyPositions)
        {
            if (map.GetInhabitantAt(position) is CraftingSourceProvider provider && CanUse(crafter, provider, source, costs))
                return new CraftingSourceMatch(provider);
        }

        if (!requirement.AllowsCarried)
            return null;

        Item item = crafter.GetItems()
                           .Where(x => x is CraftingSourceProvider provider && CanUse(crafter, provider, source, costs) && !ingredients.Contains(x))
                           .OrderBy(x => ((CraftingSourceProvider)x).IsSpentByUse)
                           .ThenBy(x => x.Value)
                           .ThenBy(x => x.Id)
                           .FirstOrDefault();
        if (item is not null)
            return new CraftingSourceMatch((CraftingSourceProvider)item);

        CraftingSourceProvider ability = world.Properties.CharacterAbilities.GetAllAbilities()
                                              .Where(x => x is CraftingSourceProvider provider && crafter.HasEnoughSkill(x) && crafter.GetAbilityCooldown(x, world.CurrentRound) == 0 && CanUse(crafter, provider, source, costs))
                                              .OrderBy(x => x.GetType().FullName, StringComparer.Ordinal)
                                              .Cast<CraftingSourceProvider>()
                                              .FirstOrDefault();

        return ability is null ? null : new CraftingSourceMatch(ability);
    }

    private static List<Point> GetNearbyPositions(TileMap map, Point position)
    {
        return PointExtensions.NeighborDirections.Select(x => position + x)
                                                 .Prepend(position)
                                                 .Where(x => !map.IsOutOfBounds(x))
                                                 .ToList();
    }

    //Whether the recipe itself can be paid is checked apart: only the resources that the provider costs matter here.
    private static bool CanUse(Humanoid crafter, CraftingSourceProvider provider, CraftingSource source, Dictionary<CharacterResource, int> costs)
    {
        if (!provider.Provides(source))
            return false;

        return provider.CraftingCosts.All(x => crafter.GetResourceCurrentValue(x.Key) >= costs.GetValueOrDefault(x.Key) + x.Value);
    }
}
