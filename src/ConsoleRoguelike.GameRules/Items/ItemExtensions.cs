namespace ConsoleRoguelike.GameRules.Items;

public static class ItemExtensions
{
    public static int GetAdjustedValue(this Item item, int baseValue)
    {
        return (int) (baseValue * (1f + item.Condition.CurrentValue / 200f + item.Quality.CurrentValue / 200f));
    }
}