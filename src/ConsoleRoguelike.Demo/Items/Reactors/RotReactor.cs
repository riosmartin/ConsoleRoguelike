using ConsoleRoguelike.Demo.Items.Uses;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items.Reactors;

public class RotReactor : WorldRoundItemReactor
{
    public int RotFrequency { get; }

    public RotReactor(int rotFrequency)
    {
        RotFrequency = rotFrequency;
    }

    public void OnWorldRoundStarted(World world, int currentRound, Item item, EventBag eventBag)
    {
        if (currentRound % RotFrequency == 0)
        {
            item.AlterCondition(-1, eventBag);
            if (item.Condition.CurrentValue == 0)
            {
                item.SetCategory(ItemCategory.Rotten);
                item.SetUseOnSelf(new RottenFoodUse());
                item.SetUseOnTile(null);
                item.SetEquipment(null);
                item.SetMeleeAttack(null);
                item.SetRangedAttack(null);
            }
        }
    }
}