using ConsoleRoguelike.Demo.Items.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items;

public class BaseBerry : BaseUsableOnSelfItem
{
    public CharacterResource ManaType { get; }
    public const int BaseManaRestoration = 5;
    public const int BaseFoodRestoration = 15;
    public BaseBerry(int currentCondition,
                     int quality,
                     CharacterResource manaType) : base(Guid.NewGuid(), ItemCategory.ConsumableFood, new ResourceI(currentCondition, 100), quality, 0.05f, 5, 1, 0, 0)
    {
        ManaType = manaType;
    }

    public int GetManaRestoration()
    {
        return this.GetAdjustedValue(BaseManaRestoration);
    }

    public int GetFoodRestoration()
    {
        return this.GetAdjustedValue(BaseFoodRestoration);
    }

    public override void AfterUsed(Humanoid user, World world, EventBag eventBag)
    {
        user.RemoveItem(this);
    }

    public override void Use(Humanoid user, World world, EventBag eventBag)
    {
        int manaRestored = GetManaRestoration();
        int foodRestored = GetFoodRestoration();
        user.AlterResourceCurrentValue(ManaType, manaRestored, eventBag);
        user.AlterResourceCurrentValue(CharacterResource.Food, foodRestored, eventBag);
        eventBag.AddEvent(new BerryConsumedEvent(user, this, manaRestored, foodRestored, ManaType));
    }

    public override ActionResult ValidateUse(Humanoid user, World world)
    {
        return new SuccessfulActionResult();
    }
}