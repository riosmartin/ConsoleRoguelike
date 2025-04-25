using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class RawMeat : BaseFood
{
    public RawMeat(Guid id,
                   ItemCondition itemCondition,
                   ItemQuality itemQuality) : base(id, itemCondition, itemQuality, 0.1f, 15, 25, 50)
    {

    }

    public override void AfterUsed(Humanoid user, World world, EventBag eventBag)
    {
        base.AfterUsed(user, world, eventBag);
        //TODO : Apply Disease (10%)
    }
}