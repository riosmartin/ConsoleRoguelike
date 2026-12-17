using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Crafting;

/// <summary>
/// Chooses what would be used to craft a recipe, without changing anything. The screen shows it and sends its items, and the
/// action searches for the sources the same way (<see cref="CraftingSources"/>).
/// </summary>
public static class CraftingPlanner
{
    public static CraftingPlan CreatePlan(Humanoid crafter, Recipe recipe, World world, CraftingPreference preference)
    {
        //Equipped items are never used up.
        List<Item> usableItems = crafter.GetItems()
                                        .Where(x => x is not Equipment equipment || crafter.LocateEquipment(equipment) is null)
                                        .ToList();

        List<IngredientPlan> ingredients = recipe.Requirements.OfType<IngredientRequirement>()
                                                              .Select(x => PlanIngredient(x, usableItems, preference))
                                                              .ToList();
        //What can't be used up yet can still be a source, so a lacking ingredient doesn't hide one.
        List<Item> usedItems = ingredients.Where(x => x.IsMet).SelectMany(x => x.Items).ToList();
        List<SourcePlan> sources = CraftingSources.FindAll(crafter, recipe, world, usedItems, recipe.Costs);

        Dictionary<CharacterResource, int> costs = new Dictionary<CharacterResource, int>(recipe.Costs);
        foreach (SourcePlan source in sources.Where(x => x.Match?.Provider is not null))
        {
            costs.AddCosts(source.Match.Provider.CraftingCosts);
        }

        return new CraftingPlan(recipe, ingredients, sources, costs, crafter.HasEnoughResources(costs));
    }

    private static IngredientPlan PlanIngredient(IngredientRequirement requirement, List<Item> items, CraftingPreference preference)
    {
        //Each choice is a type when they all have to be the same, and otherwise there is only one.
        List<List<Item>> choices = items.Where(requirement.Accepts)
                                        .GroupBy(x => requirement.IsSameType ? x.GetType() : requirement.ItemType)
                                        .Select(x => Sort(x, preference))
                                        .ToList();
        if (!choices.Any())
            return new IngredientPlan(requirement, 0, new List<Item>());

        List<List<Item>> enough = choices.Where(x => x.Count >= requirement.Amount).ToList();
        if (!enough.Any())
        {
            List<Item> largest = choices.OrderByDescending(x => x.Count).First();
            return new IngredientPlan(requirement, largest.Count, largest);
        }

        int GetValue(List<Item> choice) => choice.Take(requirement.Amount).Sum(x => x.Value);

        List<Item> chosen = (preference is CraftingPreference.Cheapest ? enough.OrderBy(GetValue) : enough.OrderByDescending(GetValue))
                            .ThenBy(x => x[0].Id)
                            .First();

        return new IngredientPlan(requirement, chosen.Count, chosen.Take(requirement.Amount).ToList());
    }

    //By id too, so the choice is always the same.
    private static List<Item> Sort(IEnumerable<Item> items, CraftingPreference preference)
    {
        return (preference is CraftingPreference.Cheapest ? items.OrderBy(x => x.Value) : items.OrderByDescending(x => x.Value))
               .ThenBy(x => x.Id)
               .ToList();
    }
}
