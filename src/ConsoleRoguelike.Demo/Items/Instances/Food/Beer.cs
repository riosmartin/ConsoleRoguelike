using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Food;

public class Beer : BaseDrink
{
    public Beer(Guid id,
                ItemCondition condition,
                ItemQuality quality) : base(id, condition, quality, 0.3f, 20, 25, 5)
    {

    }
}
