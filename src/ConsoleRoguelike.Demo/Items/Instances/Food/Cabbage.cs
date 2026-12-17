using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class Cabbage : BaseFoodIngredient, Vegetable
{
    public Cabbage(Guid id,
                   ItemCondition condition,
                   ItemQuality quality) : base(id, condition, quality, 0.5f, 12, 5)
    {

    }
}
