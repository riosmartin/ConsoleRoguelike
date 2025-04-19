using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class RottenMatter : BaseUsableOnSelfItem
{
    public const int BaseFoodValue = 25;
    public RottenMatter(Guid id,
                        ItemCondition condition,
                        ItemQuality quality) : base(id, ItemCategory.Rotten, condition, quality, 0.25f, 5, 25, 0, 0)
    {

    }

    public override void AfterUsed(Humanoid user, World world, EventBag eventBag)
    {
        user.RemoveItem(this);
    }

    public int GetFoodValue()
    {
        return this.GetAdjustedValue(BaseFoodValue);
    }

    public override void Use(Humanoid user, World world, EventBag eventBag)
    {
        user.AlterResourceCurrentValue(CharacterResource.Food, GetFoodValue(), eventBag);
        //Add sickness
    }

    public override ActionResult ValidateUse(Humanoid user, World world)
    {
        return new SuccessfulActionResult();
    }
}