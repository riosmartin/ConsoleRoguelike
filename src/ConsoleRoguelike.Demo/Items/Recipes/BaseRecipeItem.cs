using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items.Recipes;

/// <summary>
/// A recipe to read: it is used up and whoever read it learns it, whatever its skills are.
/// </summary>
public abstract class BaseRecipeItem : BaseUsableOnSelfItem
{
    public Recipe Recipe { get; }

    public BaseRecipeItem(Guid id,
                          ItemCondition condition,
                          ItemQuality quality,
                          int baseValue,
                          Recipe recipe) : base(id, ItemCategory.Recipe, condition, quality, 0.05f, baseValue, 0, 0)
    {
        Recipe = recipe ?? throw new ArgumentNullException(nameof(recipe));
    }

    public override void Use(Humanoid user, World world, EventBag eventBag)
    {
        ((PlayerCharacter)user).LearnRecipe(Recipe, eventBag);
    }

    public override ActionResult ValidateUse(Humanoid user, World world)
    {
        if (user is not PlayerCharacter player)
            return new InvalidPerformerResult(user);

        if (player.KnowsRecipe(Recipe))
            return new RecipeAlreadyKnownResult(Recipe);

        return new SuccessfulActionResult();
    }

    public override void AfterUsed(Humanoid user, World world, EventBag eventBag)
    {
        user.RemoveItem(this);
    }
}
