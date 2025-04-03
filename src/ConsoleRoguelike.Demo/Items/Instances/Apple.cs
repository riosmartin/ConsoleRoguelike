using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class Apple : BaseUsableOnSelfItem
{
    public const int BaseFoodValue = 100;
    public Apple(int currentCondition, int quality) : base(Guid.NewGuid(), ItemCategory.ConsumableFood, new ResourceI(currentCondition, 100), quality, 0.15f, 20, 2, 0, 0)
    {

    }

    public override void AfterUsed(Humanoid user, World world, EventBag eventBag)
    {
        user.RemoveItem(this);
    }

    public override void Use(Humanoid user, World world, EventBag eventBag)
    {
        user.AlterResourceCurrentValue(CharacterResource.Food, this.GetAdjustedValue(BaseFoodValue), eventBag);
    }

    public override ActionResult ValidateUse(Humanoid user, World world)
    {
        if (user.GetResourceCurrentValue(CharacterResource.Food) == user.GetResourceMaxValue(CharacterResource.Food))
            return new ResourceAlreadyFullResult(user, CharacterResource.Food);

        return new SuccessfulActionResult();
    }
}