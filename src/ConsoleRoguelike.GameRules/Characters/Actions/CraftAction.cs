using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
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
            if (source.Match.Provider is CharacterAbility ability)
                crafter.StartAbilityCooldown(ability, world.CurrentRound);
        }

        foreach (Item product in products)
        {
            product.SetCrafterName(crafter.Name);
            crafter.AddItem(product);
        }

        eventBag.AddEvent(new CharacterCraftedItemsEvent(performer, Recipe, Ingredients, products));

        CharacterSkill? profession = Recipe.GetProfessionSkill();
        if (profession is { } professionSkill)
            SkillExperience.Award(performer, professionSkill, SkillExperience.DirectXp, eventBag);
        HashSet<CharacterSkill> relatedSkills = new HashSet<CharacterSkill>();
        foreach (Item product in products)
        {
            if (profession != CharacterSkill.Smithing && GetProductSkill(product) is { } skill)
                relatedSkills.Add(skill);
        }
        if (Recipe.QualitySkill is CharacterSkill.RedMagic or CharacterSkill.BlueMagic or CharacterSkill.GreenMagic or CharacterSkill.BlackMagic)
            relatedSkills.Add(Recipe.QualitySkill.Value);
        foreach (CharacterAbility ability in sources.Select(x => x.Match?.Provider).OfType<CharacterAbility>())
            relatedSkills.Add(ability.ParentSkill);

        if (profession.HasValue) relatedSkills.Remove(profession.Value);
        foreach (CharacterSkill skill in relatedSkills.OrderBy(x => x))
            SkillExperience.Award(performer, skill, SkillExperience.IndirectXp, eventBag);
    }

    private static CharacterSkill? GetProductSkill(Item product)
    {
        if (product is MeleeWeapon meleeWeapon)
            return meleeWeapon.CombatSkill;
        if (product is RangedWeapon rangedWeapon)
            return rangedWeapon.CombatSkill;

        return product.Category switch
        {
            ItemCategory.ArmorLight => CharacterSkill.LightArmor,
            ItemCategory.ArmorHeavy => CharacterSkill.HeavyArmor,
            ItemCategory.ArmorMedium => CharacterSkill.MediumArmor,
            ItemCategory.ArmorRobe => CharacterSkill.Robes,
            ItemCategory.WeaponStaff => CharacterSkill.BluntWeapons,
            ItemCategory.ScrollRed => CharacterSkill.RedMagic,
            ItemCategory.ScrollBlue => CharacterSkill.BlueMagic,
            ItemCategory.ScrollGreen => CharacterSkill.GreenMagic,
            ItemCategory.ScrollBlack => CharacterSkill.BlackMagic,
            _ => null
        };
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not PlayerCharacter crafter)
            return new InvalidPerformerResult(performer);
        if (!crafter.KnowsRecipe(Recipe))
            return new NotEnoughSkillResult();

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
