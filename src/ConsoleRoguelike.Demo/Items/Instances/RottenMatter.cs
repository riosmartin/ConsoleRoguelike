using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class RottenMatter : BaseUsableOnSelfItem
{
    public const int BaseFoodValue = 25;
    public RottenMatter() : base(Guid.NewGuid(), ItemCategory.Rotten, new ItemCondition(100), new ItemQuality(100), 0.25f, 5, 2, 0, 0)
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