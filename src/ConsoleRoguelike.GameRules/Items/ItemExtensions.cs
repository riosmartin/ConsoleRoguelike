namespace ConsoleRoguelike.GameRules.Items;

public static class ItemExtensions
{
    public static int GetAdjustedValue(this Item item, int baseValue)
    {
        return baseValue * (int)(item.Condition.CurrentValue / 200f + item.Quality / 200f);
    }
}