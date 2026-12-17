using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class Yeast : BaseFoodIngredient
{
    public Yeast(Guid id,
                 ItemCondition condition,
                 ItemQuality quality) : base(id, condition, quality, 0.05f, 6, 1)
    {

    }
}
