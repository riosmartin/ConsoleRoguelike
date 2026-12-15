using ConsoleRoguelike.Demo.Items.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class PurpleBerry : BaseUsableOnSelfItem, Berry
{
    public PurpleBerry(Guid id,
                       ItemCondition condition,
                       ItemQuality quality) : base(id, ItemCategory.ConsumableFoodIngredient, condition, quality, 0.05f, 5, 25, 0, 0)
    {

    }

    public override void AfterUsed(Humanoid user, World world, EventBag eventBag)
    {
        user.RemoveItem(this);
    }

    public override void Use(Humanoid user, World world, EventBag eventBag)
    {
        //TODO : Cure poison.
        eventBag.AddEvent(new FoodConsumedEvent(user, this, 0));
    }

    public override ActionResult ValidateUse(Humanoid user, World world)
    {
        return new SuccessfulActionResult();
    }
}