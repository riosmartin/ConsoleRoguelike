using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.GameRules.Items;

public class ItemCondition : ResourceI
{
    public ItemCondition(int currentValue) : base(currentValue, 100, false)
    {

    }
}