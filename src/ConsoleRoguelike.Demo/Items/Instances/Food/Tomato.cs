using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class Tomato : BaseFoodIngredient, Vegetable
{
    public Tomato(Guid id,
                  ItemCondition condition,
                  ItemQuality quality) : base(id, condition, quality, 0.1f, 10, 3)
    {

    }
}
