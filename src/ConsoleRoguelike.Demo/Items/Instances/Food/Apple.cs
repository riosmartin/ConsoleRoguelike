using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class Apple : BaseFoodIngredient
{
    public Apple(Guid id,
                 ItemCondition condition,
                 ItemQuality quality) : base(id, condition, quality, 0.15f, 15, 25, 5)
    {

    }
}