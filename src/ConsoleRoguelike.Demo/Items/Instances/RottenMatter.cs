using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class RottenMatter : BaseFood
{
    public RottenMatter(Guid id,
                        ItemCondition condition,
                        ItemQuality quality) : base(id, ItemCategory.Rotten, condition, quality, 0.25f, 5, 25, 3)
    {

    }

    public override void AfterUsed(Humanoid user, World world, EventBag eventBag)
    {
        base.AfterUsed(user, world, eventBag);
        //TODO : Add disease appliance (75%)
    }
}