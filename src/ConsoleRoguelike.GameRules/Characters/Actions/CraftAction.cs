using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

/// <summary>
/// Crafts a recipe with the items that the player was shown. The sources are searched again when it is performed.
/// </summary>
public class CraftAction : CharacterAction
{
    public Recipe Recipe { get; }
    public List<Item> Ingredients { get; }

    public CraftAction(Recipe recipe, List<Item> ingredients)
    {
        Recipe = recipe ?? throw new ArgumentNullException(nameof(recipe));
        Ingredients = ingredients ?? throw new ArgumentNullException(nameof(ingredients));
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Humanoid crafter = (Humanoid)performer;
        //The engine already charged what the recipe costs.
        List<SourcePlan> sources = CraftingSources.FindAll(crafter, Recipe, world, Ingredients, new Dictionary<CharacterResource, int>());
        List<Item> products = Recipe.CreateProducts(crafter, Ingredients);

        foreach (Item ingredient in Ingredients)
        {
            //It can have been equipped after it was chosen.
            crafter.UnequipIfEquipped(ingredient, eventBag);
            crafter.RemoveItem(ingredient);
        }

        foreach (SourcePlan source in sources.Where(x => x.Match?.Provider is not null))
        {
            foreach (KeyValuePair<CharacterResource, int> cost in source.Match.Provider.CraftingCosts)
            {
                crafter.AlterResourceCurrentValue(cost.Key, -cost.Value, eventBag);
            }
            source.Match.Provider.OnUsedForCrafting(crafter, world, eventBag);
        }

        foreach (Item product in products)
        {
            product.SetCrafterName(crafter.Name);
            crafter.AddItem(product);
        }

        eventBag.AddEvent(new CharacterCraftedItemsEvent(performer, Recipe, Ingredients, products));
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not PlayerCharacter crafter)
            return new InvalidPerformerResult(performer);

        foreach (Item ingredient in Ingredients)
        {
            //An ally can have stolen it after it was chosen.
            if (!crafter.HasItem(ingredient))
                return new ItemNotFoundResult(ingredient);
        }

        SourcePlan missingSource = CraftingSources.FindAll(crafter, Recipe, world, Ingredients, Recipe.Costs).FirstOrDefault(x => !x.IsMet);
        if (missingSource is not null)
            return new CraftingSourceNotFoundResult(missingSource.Requirement.Source);

        return new SuccessfulActionResult();
    }

    public bool ConsumesTurn => true;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>(Recipe.Costs);
    }
}
