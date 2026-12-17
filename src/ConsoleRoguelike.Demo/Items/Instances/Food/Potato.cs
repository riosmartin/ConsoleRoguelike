using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class Potato : BaseFoodIngredient, Vegetable
{
    public Potato(Guid id,
                  ItemCondition condition,
                  ItemQuality quality) : base(id, condition, quality, 0.15f, 10, 4)
    {

    }
}
