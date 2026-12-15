namespace ConsoleRoguelike.GameRules.Trades;

public static class TraderExtensions
{
    private const float MaxPriceBartering = 100f;

    /// <summary>
    /// The bartering that prices count. The stat has no limits, but beyond these buying to sell again would make a profit.
    /// </summary>
    public static float GetPriceBartering(this Trader trader)
    {
        return Math.Clamp(trader.Bartering, 0f, MaxPriceBartering);
    }
}
