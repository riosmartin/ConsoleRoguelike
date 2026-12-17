using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class Hop : BaseFoodIngredient
{
    public Hop(Guid id,
               ItemCondition condition,
               ItemQuality quality) : base(id, condition, quality, 0.05f, 8, 1)
    {

    }
}
