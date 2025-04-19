using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BasePotion : BaseUsableOnSelfItem
{
    public BasePotion(Guid id,
                      ItemCondition condition, 
                      ItemQuality quality, 
                      int baseValue) : base(Guid.NewGuid(), ItemCategory.ConsumablePotion, condition, quality, 0.2f, baseValue, 25, 0, 0)
    {

    }

    public override void AfterUsed(Humanoid user, World world, EventBag eventBag)
    {
        user.RemoveItem(this);
        user.RemoveItem(new EmptyFlask(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(100)));
    }
}