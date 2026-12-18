using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class SmallFish : BaseFoodIngredient, Fish
{
    public SmallFish(Guid id, ItemCondition condition, ItemQuality quality)
        : base(id, condition, quality, 0.1f, 8, 5)
    {
    }
}
