using ConsoleRoguelike.Demo.Items.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BaseBerry : BaseUsableOnSelfItem, Berry
{
    public CharacterResource ManaType { get; }
    public const int BaseManaRestoration = 3;
    public const int BaseFoodRestoration = 1;
    public BaseBerry(Guid id,
                     ItemCondition condition,
                     ItemQuality quality,
                     CharacterResource manaType) : base(id, ItemCategory.ConsumableFoodIngredient, condition, quality, 0.05f, 5, 25, 0, 0)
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
        int previousMana = user.GetResourceCurrentValue(ManaType);
        int previousFood = user.GetResourceCurrentValue(CharacterResource.Food);
        user.AlterResourceCurrentValue(ManaType, GetManaRestoration(), eventBag);
        user.AlterResourceCurrentValue(CharacterResource.Food, GetFoodRestoration(), eventBag);
        int manaRestored = user.GetResourceCurrentValue(ManaType) - previousMana;
        int foodRestored = user.GetResourceCurrentValue(CharacterResource.Food) - previousFood;
        eventBag.AddEvent(new BerryConsumedEvent(user, this, manaRestored, foodRestored, ManaType));
    }

    public override ActionResult ValidateUse(Humanoid user, World world)
    {
        return new SuccessfulActionResult();
    }
}