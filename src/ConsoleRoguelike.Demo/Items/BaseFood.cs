using ConsoleRoguelike.Demo.Items.Events;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BaseFood : BaseUsableOnSelfItem
{
    public readonly int BaseFoodValue;
    public BaseFood(Guid id,
                    ItemCategory category,
                    ItemCondition condition,
                    ItemQuality quality,
                    float weight,
                    int baseValue,
                    int spCost,
                    int baseFoodValue) : base(id, category, condition, quality, weight, baseValue, spCost, 0, 0)
    {
        BaseFoodValue = baseFoodValue;
    }

    public int GetAdjustedFoodValue(Humanoid user)
    {
        return this.GetAdjustedValue(BaseFoodValue);
    }

    public override void AfterUsed(Humanoid user, World world, EventBag eventBag)
    {
        user.RemoveItem(this);
    }

    public override void Use(Humanoid user, World world, EventBag eventBag)
    {
        int previousFood = user.GetResourceCurrentValue(CharacterResource.Food);
        user.AlterResourceCurrentValue(CharacterResource.Food, GetAdjustedFoodValue(user), eventBag);
        eventBag.AddEvent(new FoodConsumedEvent(user, this, user.GetResourceCurrentValue(CharacterResource.Food) - previousFood));
    }

    public override ActionResult ValidateUse(Humanoid user, World world)
    {
        if (user.GetResourceCurrentValue(CharacterResource.Food) == user.GetResourceMaxValue(CharacterResource.Food))
            return new ResourceAlreadyFullResult(user, CharacterResource.Food);

        return new SuccessfulActionResult();
    }
}