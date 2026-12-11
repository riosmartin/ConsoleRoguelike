using ConsoleRoguelike.Demo.Items.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BaseBerry : BaseUsableOnSelfItem
{
    public CharacterResource ManaType { get; }
    public const int BaseManaRestoration = 3;
    public const int BaseFoodRestoration = 1;
    public BaseBerry(Guid id,
                     ItemCondition condition,
                     ItemQuality quality,
                     CharacterResource manaType) : base(id, ItemCategory.ConsumableFood, condition, quality, 0.05f, 5, 25, 0, 0)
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