using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class Onion : BaseFoodIngredient
{
    public Onion(Guid id,
                 ItemCondition condition,
                 ItemQuality quality) : base(id, condition, quality, 0.1f, 8, 25, 2)
    {

    }
}
