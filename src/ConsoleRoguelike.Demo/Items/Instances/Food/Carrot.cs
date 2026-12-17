using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class Carrot : BaseFoodIngredient, Vegetable
{
    public Carrot(Guid id,
                  ItemCondition condition,
                  ItemQuality quality) : base(id, condition, quality, 0.1f, 10, 4)
    {

    }
}
