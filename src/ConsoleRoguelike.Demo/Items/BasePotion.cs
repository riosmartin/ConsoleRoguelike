using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BasePotion : BaseUsableOnSelfItem
{
    public BasePotion(int currentCondition, int quality, int baseValue) : base(Guid.NewGuid(), ItemCategory.ConsumablePotion, new ResourceI(currentCondition, 100), quality, 0.2f, baseValue, 1, 0, 0)
    {

    }

    public override void AfterUsed(Humanoid user, World world, EventBag eventBag)
    {
        user.RemoveItem(this);
        user.RemoveItem(new EmptyFlask());
    }
}