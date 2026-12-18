using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class BigFish : BaseFoodIngredient, Fish
{
    public BigFish(Guid id, ItemCondition condition, ItemQuality quality)
        : base(id, condition, quality, 0.4f, 15, 12)
    {
    }
}
